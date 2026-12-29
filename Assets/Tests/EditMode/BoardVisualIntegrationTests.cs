using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BoardVisualIntegrationTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private BoardVisualLibrary library;
    private Sprite backplateSprite;
    private Sprite frameSprite;
    private Sprite tileSprite;
    private Sprite tileAltSprite;
    private GameObject rendererObject;
    private BoardVisualRenderer renderer;

    [SetUp]
    public void SetUp()
    {
        backplateSprite = CreateSprite("backplate", 1312, 1199);
        frameSprite = CreateSprite("frame", 1261, 1247);
        tileSprite = CreateSprite("tile", 1261, 1247);
        tileAltSprite = CreateSprite("tileAlt", 1265, 1243);

        library = ScriptableObject.CreateInstance<BoardVisualLibrary>();
        ownedObjects.Add(library);
        library.SetSprites(backplateSprite, frameSprite, tileSprite, tileAltSprite);
        library.SetContentFractions(
            1049f / 1312f,
            1004f / 1199f,
            1085f / 1261f,
            1070f / 1247f,
            1017f / 1261f,
            999f / 1247f,
            830f / 1261f,
            840f / 1247f,
            918f / 1265f,
            871f / 1243f);
        library.SetLayout(
            BoardVisualLibrary.DefaultTileFill,
            BoardVisualLibrary.DefaultBackplatePadding,
            BoardVisualLibrary.DefaultFrameClearance);

        rendererObject = new GameObject("BoardVisualRendererHost");
        ownedObjects.Add(rendererObject);
        renderer = rendererObject.AddComponent<BoardVisualRenderer>();
        renderer.BindLibrary(library);
    }

    [TearDown]
    public void TearDown()
    {
        for (int i = 0; i < ownedObjects.Count; i++)
        {
            if (ownedObjects[i] != null)
            {
                Object.DestroyImmediate(ownedObjects[i]);
            }
        }

        ownedObjects.Clear();
    }

    [Test]
    public void Layout_UsesActualBoardDimensionsAndCellSize()
    {
        Vector2 playable = BoardVisualLayout.GetPlayableSize(8, 8, 0.6f);
        Assert.AreEqual(4.8f, playable.x, 0.0001f);
        Assert.AreEqual(4.8f, playable.y, 0.0001f);

        Vector2 rectangular = BoardVisualLayout.GetPlayableSize(6, 7, 0.6f);
        Assert.AreEqual(3.6f, rectangular.x, 0.0001f);
        Assert.AreEqual(4.2f, rectangular.y, 0.0001f);

        Vector3 first = BoardVisualLayout.GetCellLocalPosition(0, 0, 8, 8, 0.6f);
        Vector3 last = BoardVisualLayout.GetCellLocalPosition(7, 7, 8, 8, 0.6f);
        Assert.AreEqual(-2.1f, first.x, 0.0001f);
        Assert.AreEqual(-2.1f, first.y, 0.0001f);
        Assert.AreEqual(2.1f, last.x, 0.0001f);
        Assert.AreEqual(2.1f, last.y, 0.0001f);
        Assert.AreEqual(Vector3.zero, BoardVisualLayout.GetBoardCenter(8, 8, 0.6f));
    }

    [Test]
    public void Layout_SelectsAlternatingCheckerboardTiles()
    {
        Assert.IsFalse(BoardVisualLayout.IsAlternateTile(0, 0));
        Assert.IsTrue(BoardVisualLayout.IsAlternateTile(1, 0));
        Assert.IsTrue(BoardVisualLayout.IsAlternateTile(0, 1));
        Assert.IsFalse(BoardVisualLayout.IsAlternateTile(1, 1));
        Assert.AreSame(tileSprite, library.GetTileSprite(0, 0));
        Assert.AreSame(tileAltSprite, library.GetTileSprite(1, 0));
        Assert.AreSame(tileAltSprite, library.GetTileSprite(0, 1));
        Assert.AreSame(tileSprite, library.GetTileSprite(1, 1));
        Assert.AreSame(tileSprite, library.GetTileSprite(6, 6));
        Assert.AreSame(tileAltSprite, library.GetTileSprite(5, 6));
    }

    [Test]
    public void Renderer_AlignsTilesBackplateAndFrameToBoard()
    {
        renderer.Rebuild(8, 8, 0.6f);

        Transform root = renderer.VisualRoot;
        Assert.IsNotNull(root);
        Assert.AreEqual(8, renderer.BuiltWidth);
        Assert.AreEqual(8, renderer.BuiltHeight);

        Transform tiles = root.Find(BoardVisualLayout.TilesName);
        Assert.AreEqual(64, tiles.childCount);

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Transform tile = tiles.Find(BoardVisualLayout.GetTileName(x, y));
                Assert.IsNotNull(tile);
                Vector3 expected = BoardVisualLayout.GetCellLocalPosition(x, y, 8, 8, 0.6f);
                Assert.AreEqual(expected.x, tile.localPosition.x, 0.0001f);
                Assert.AreEqual(expected.y, tile.localPosition.y, 0.0001f);
                Assert.AreEqual(tile.localScale.x, tile.localScale.y, 0.0001f);

                SpriteRenderer spriteRenderer = tile.GetComponent<SpriteRenderer>();
                Assert.AreSame(library.GetTileSprite(x, y), spriteRenderer.sprite);

                float visibleMax = Mathf.Max(
                    spriteRenderer.sprite.bounds.size.x * (BoardVisualLayout.IsAlternateTile(x, y) ? library.TileAltWidthFraction : library.TileWidthFraction),
                    spriteRenderer.sprite.bounds.size.y * (BoardVisualLayout.IsAlternateTile(x, y) ? library.TileAltHeightFraction : library.TileHeightFraction));
                Assert.AreEqual(0.6f * library.TileFill, visibleMax * tile.localScale.x, 0.001f);
            }
        }

        Transform backplate = root.Find(BoardVisualLayout.BackplateName);
        Transform frame = root.Find(BoardVisualLayout.FrameName);
        Assert.AreEqual(Vector3.zero, backplate.localPosition);
        Assert.AreEqual(Vector3.zero, frame.localPosition);
        Assert.AreEqual(backplate.localScale.x, backplate.localScale.y, 0.0001f);
        Assert.AreEqual(frame.localScale.x, frame.localScale.y, 0.0001f);

        Vector2 playable = BoardVisualLayout.GetPlayableSize(8, 8, 0.6f);
        Vector2 backplateSize = BoardVisualLayout.GetVisibleWorldSize(
            backplateSprite,
            library.BackplateWidthFraction,
            library.BackplateHeightFraction,
            backplate.localScale.x);
        Assert.GreaterOrEqual(backplateSize.x, playable.x);
        Assert.GreaterOrEqual(backplateSize.y, playable.y);

        Vector2 opening = BoardVisualLayout.GetVisibleWorldSize(
            frameSprite,
            library.FrameOpeningWidthFraction,
            library.FrameOpeningHeightFraction,
            frame.localScale.x);
        Assert.Greater(opening.x, playable.x);
        Assert.Greater(opening.y, playable.y);
    }

    [Test]
    public void Renderer_UsesRequiredSortingOrder()
    {
        renderer.Rebuild(8, 8, 0.6f);

        Transform root = renderer.VisualRoot;
        SpriteRenderer backplate = root.Find(BoardVisualLayout.BackplateName).GetComponent<SpriteRenderer>();
        SpriteRenderer tile = root.Find(BoardVisualLayout.TilesName).Find("VisualTile_0_0").GetComponent<SpriteRenderer>();
        SpriteRenderer frame = root.Find(BoardVisualLayout.FrameName).GetComponent<SpriteRenderer>();

        Assert.AreEqual(BoardVisualLayout.BackplateSortingOrder, backplate.sortingOrder);
        Assert.AreEqual(BoardVisualLayout.TileSortingOrder, tile.sortingOrder);
        Assert.AreEqual(BoardVisualLayout.FrameSortingOrder, frame.sortingOrder);
        Assert.Less(backplate.sortingOrder, tile.sortingOrder);
        Assert.Less(tile.sortingOrder, BoardVisualLayout.GemSortingOrder);
        Assert.Less(BoardVisualLayout.GemSortingOrder, frame.sortingOrder);
        Assert.Less(frame.sortingOrder, BoardVisualLayout.EffectsSortingOrder);
    }

    [Test]
    public void Renderer_DoesNotAddDecorativeColliders()
    {
        renderer.Rebuild(8, 8, 0.6f);
        Assert.AreEqual(0, renderer.CountDecorativeColliders());
        Assert.AreEqual(0, renderer.VisualRoot.GetComponentsInChildren<Collider2D>(true).Length);
        Assert.IsNull(renderer.VisualRoot.GetComponent<Collider2D>());
        Assert.IsNull(renderer.GetComponent<Collider2D>());
    }

    [Test]
    public void Renderer_RebuildIsIdempotent()
    {
        renderer.Rebuild(8, 8, 0.6f);
        Transform root = renderer.VisualRoot;
        int rootCount = CountNamedChildren(renderer.transform, BoardVisualLayout.RootName);
        int tileCount = root.Find(BoardVisualLayout.TilesName).childCount;
        int visualChildCount = root.childCount;

        renderer.Rebuild(8, 8, 0.6f);

        Assert.AreEqual(1, CountNamedChildren(renderer.transform, BoardVisualLayout.RootName));
        Assert.AreEqual(rootCount, CountNamedChildren(renderer.transform, BoardVisualLayout.RootName));
        Assert.AreSame(root, renderer.VisualRoot);
        Assert.AreEqual(visualChildCount, renderer.VisualRoot.childCount);
        Assert.AreEqual(tileCount, renderer.VisualRoot.Find(BoardVisualLayout.TilesName).childCount);
        Assert.AreEqual(64, tileCount);
        Assert.AreEqual(0, renderer.CountDecorativeColliders());
    }

    [Test]
    public void Renderer_AdaptsToDifferentBoardDimensions()
    {
        renderer.Rebuild(8, 8, 0.6f);
        Assert.AreEqual(64, renderer.VisualRoot.Find(BoardVisualLayout.TilesName).childCount);

        renderer.Rebuild(6, 7, 0.6f);
        Transform tiles = renderer.VisualRoot.Find(BoardVisualLayout.TilesName);
        Assert.AreEqual(6, renderer.BuiltWidth);
        Assert.AreEqual(7, renderer.BuiltHeight);
        Assert.AreEqual(42, tiles.childCount);
        Assert.IsNull(tiles.Find("VisualTile_7_7"));
        Assert.IsNotNull(tiles.Find("VisualTile_5_6"));

        Vector3 first = BoardVisualLayout.GetCellLocalPosition(0, 0, 6, 7, 0.6f);
        Vector3 last = BoardVisualLayout.GetCellLocalPosition(5, 6, 6, 7, 0.6f);
        Assert.AreEqual(first, tiles.Find("VisualTile_0_0").localPosition);
        Assert.AreEqual(last, tiles.Find("VisualTile_5_6").localPosition);

        Vector2 playable = BoardVisualLayout.GetPlayableSize(6, 7, 0.6f);
        Transform frame = renderer.VisualRoot.Find(BoardVisualLayout.FrameName);
        Vector2 opening = BoardVisualLayout.GetVisibleWorldSize(
            frameSprite,
            library.FrameOpeningWidthFraction,
            library.FrameOpeningHeightFraction,
            frame.localScale.x);
        Assert.Greater(opening.x, playable.x);
        Assert.Greater(opening.y, playable.y);

        Vector3 center = BoardVisualLayout.GetBoardCenter(6, 7, 0.6f);
        Assert.AreEqual(center, renderer.VisualRoot.Find(BoardVisualLayout.BackplateName).localPosition);
        Assert.AreEqual(center, frame.localPosition);
        Assert.AreEqual(1, CountNamedChildren(renderer.transform, BoardVisualLayout.RootName));
    }

    [Test]
    public void IncompleteLibrary_DoesNotBuildDecorativeObjects()
    {
        BoardVisualLibrary incomplete = ScriptableObject.CreateInstance<BoardVisualLibrary>();
        ownedObjects.Add(incomplete);
        incomplete.SetSprites(backplateSprite, frameSprite, tileSprite, null);

        GameObject host = new GameObject("IncompleteBoardVisuals");
        ownedObjects.Add(host);
        BoardVisualRenderer incompleteRenderer = host.AddComponent<BoardVisualRenderer>();
        incompleteRenderer.BindLibrary(incomplete);
        incompleteRenderer.Rebuild(8, 8, 0.6f);

        Assert.IsFalse(incomplete.HasCompleteMapping);
        Assert.IsNull(host.transform.Find(BoardVisualLayout.RootName));
    }

    private Sprite CreateSprite(string name, int width, int height)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = name + "_tex";
        Color32[] pixels = new Color32[width * height];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color32(255, 255, 255, 255);
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        ownedObjects.Add(texture);

        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        sprite.name = name;
        ownedObjects.Add(sprite);
        return sprite;
    }

    private static int CountNamedChildren(Transform parent, string childName)
    {
        int count = 0;
        for (int i = 0; i < parent.childCount; i++)
        {
            if (parent.GetChild(i).name == childName)
            {
                count++;
            }
        }

        return count;
    }
}

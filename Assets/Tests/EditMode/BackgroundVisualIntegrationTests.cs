using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BackgroundVisualIntegrationTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private Sprite backgroundSprite;
    private GameObject cameraObject;
    private Camera camera;
    private GameObject backgroundObject;
    private BackgroundRenderer renderer;

    [SetUp]
    public void SetUp()
    {
        backgroundSprite = CreateSprite("background", 1024, 1536);

        cameraObject = new GameObject("BackgroundTestCamera");
        ownedObjects.Add(cameraObject);
        camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.aspect = 9f / 16f;
        camera.transform.position = new Vector3(0f, 0f, -10f);

        backgroundObject = new GameObject(BackgroundLayout.ObjectName);
        ownedObjects.Add(backgroundObject);
        renderer = backgroundObject.AddComponent<BackgroundRenderer>();
        renderer.BindCamera(camera);
        renderer.BindSprite(backgroundSprite);
    }

    [TearDown]
    public void TearDown()
    {
        for (int i = ownedObjects.Count - 1; i >= 0; i--)
        {
            if (ownedObjects[i] != null)
            {
                Object.DestroyImmediate(ownedObjects[i]);
            }
        }

        ownedObjects.Clear();
    }

    [Test]
    public void CoverScale_UsesUniformScaleAndPreservesAspect()
    {
        Vector2 spriteSize = backgroundSprite.bounds.size;
        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(5f, 9f / 16f);
        float scale = BackgroundLayout.GetCoverScale(spriteSize, viewport);
        Vector2 scaled = spriteSize * scale;

        Assert.Greater(scale, 0f);
        Assert.AreEqual(spriteSize.x * scale, scaled.x, 0.0001f);
        Assert.AreEqual(spriteSize.y * scale, scaled.y, 0.0001f);
        Assert.IsTrue(BackgroundLayout.PreservesAspect(spriteSize, scaled));
        Assert.AreEqual(1024f / 1536f, scaled.x / scaled.y, 0.0001f);
    }

    [Test]
    public void CoverScale_FillsPortraitViewportsWithoutEmptyEdges()
    {
        AssertViewportCovered(9f / 16f);
        AssertViewportCovered(9f / 19.5f);
        AssertViewportCovered(9f / 20f);
    }

    [Test]
    public void Renderer_AppliesCoverScaleAndPreservesAspect()
    {
        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(camera.orthographicSize, camera.aspect);
        renderer.FitToViewport(viewport, camera.transform.position);

        Vector2 spriteSize = backgroundSprite.bounds.size;
        Vector2 scaled = new Vector2(
            spriteSize.x * renderer.transform.localScale.x,
            spriteSize.y * renderer.transform.localScale.y);

        Assert.AreEqual(renderer.transform.localScale.x, renderer.transform.localScale.y, 0.0001f);
        Assert.IsTrue(BackgroundLayout.PreservesAspect(spriteSize, scaled));
        Assert.IsTrue(BackgroundLayout.CoversViewport(scaled, viewport));
        Assert.AreEqual(camera.transform.position.x, renderer.transform.position.x, 0.0001f);
        Assert.AreEqual(camera.transform.position.y, renderer.transform.position.y, 0.0001f);
    }

    [Test]
    public void Renderer_UsesBackgroundSortingOrderBehindBoard()
    {
        renderer.Apply();
        SpriteRenderer spriteRenderer = renderer.GetComponent<SpriteRenderer>();

        Assert.IsNotNull(spriteRenderer);
        Assert.AreEqual(BackgroundLayout.SortingOrder, spriteRenderer.sortingOrder);
        Assert.AreEqual(-100, spriteRenderer.sortingOrder);
        Assert.Less(spriteRenderer.sortingOrder, BoardVisualLayout.BackplateSortingOrder);
        Assert.Less(spriteRenderer.sortingOrder, BoardVisualLayout.TileSortingOrder);
        Assert.Less(spriteRenderer.sortingOrder, BoardVisualLayout.GemSortingOrder);
        Assert.Less(spriteRenderer.sortingOrder, ObstacleVisualLayout.ObstacleSortingOrder);
        Assert.Less(spriteRenderer.sortingOrder, BoardVisualLayout.EffectsSortingOrder);
    }

    [Test]
    public void Renderer_HasNoColliders()
    {
        backgroundObject.AddComponent<BoxCollider2D>();
        backgroundObject.AddComponent<BoxCollider>();
        renderer.Apply();

        Assert.AreEqual(0, renderer.CountColliders());
        Assert.IsNull(backgroundObject.GetComponent<Collider2D>());
        Assert.IsNull(backgroundObject.GetComponent<Collider>());
    }

    [Test]
    public void Renderer_ApplyIsIdempotent()
    {
        renderer.Apply();
        Vector3 firstScale = renderer.transform.localScale;
        Vector3 firstPosition = renderer.transform.position;
        Sprite firstSprite = renderer.GetComponent<SpriteRenderer>().sprite;

        renderer.Apply();
        renderer.FitToViewport(BackgroundLayout.GetViewportWorldSize(5f, 9f / 19.5f), Vector3.zero);
        renderer.FitToViewport(BackgroundLayout.GetViewportWorldSize(5f, 9f / 16f), camera.transform.position);

        Assert.AreEqual(1, backgroundObject.GetComponents<BackgroundRenderer>().Length);
        Assert.AreEqual(1, backgroundObject.GetComponents<SpriteRenderer>().Length);
        Assert.AreEqual(firstScale, renderer.transform.localScale);
        Assert.AreEqual(firstPosition, renderer.transform.position);
        Assert.AreSame(firstSprite, renderer.GetComponent<SpriteRenderer>().sprite);
        Assert.AreEqual(0, renderer.CountColliders());
        Assert.AreEqual(BackgroundLayout.ObjectName, backgroundObject.name);
    }

    private void AssertViewportCovered(float aspect)
    {
        Vector2 spriteSize = backgroundSprite.bounds.size;
        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(5f, aspect);
        Vector2 scaled = BackgroundLayout.GetCoverSize(spriteSize, viewport);

        Assert.IsTrue(BackgroundLayout.PreservesAspect(spriteSize, scaled));
        Assert.IsTrue(BackgroundLayout.CoversViewport(scaled, viewport));
        Assert.GreaterOrEqual(scaled.x, viewport.x);
        Assert.GreaterOrEqual(scaled.y, viewport.y);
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
}

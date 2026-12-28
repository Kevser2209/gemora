using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GemVisualIntegrationTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private GemVisualLibrary library;
    private Sprite redSprite;
    private Sprite blueSprite;
    private Sprite greenSprite;
    private Sprite yellowSprite;
    private Sprite purpleSprite;
    private Sprite orangeSprite;
    private Sprite rocketHorizontalSprite;
    private Sprite rocketVerticalSprite;
    private Sprite bombSprite;
    private Sprite royalOrbSprite;

    [SetUp]
    public void SetUp()
    {
        redSprite = CreateSprite("red", 64, 64);
        blueSprite = CreateSprite("blue", 64, 64);
        greenSprite = CreateSprite("green", 64, 64);
        yellowSprite = CreateSprite("yellow", 64, 64);
        purpleSprite = CreateSprite("purple", 48, 64);
        orangeSprite = CreateSprite("orange", 64, 64);
        rocketHorizontalSprite = CreateSprite("rocketH", 96, 48);
        rocketVerticalSprite = CreateSprite("rocketV", 48, 96);
        bombSprite = CreateSprite("bomb", 64, 72);
        royalOrbSprite = CreateSprite("orb", 64, 64);

        library = ScriptableObject.CreateInstance<GemVisualLibrary>();
        ownedObjects.Add(library);
        library.SetTargetSizes(0.5f, 0.52f);
        library.SetNormalVisual(Gem.GemType.Red, Visual(redSprite, 0.8f, 0.75f));
        library.SetNormalVisual(Gem.GemType.Blue, Visual(blueSprite, 0.75f, 0.8f));
        library.SetNormalVisual(Gem.GemType.Green, Visual(greenSprite, 0.7f, 0.7f));
        library.SetNormalVisual(Gem.GemType.Yellow, Visual(yellowSprite, 0.87f, 0.83f));
        library.SetNormalVisual(Gem.GemType.Purple, Visual(purpleSprite, 0.7f, 0.81f));
        library.SetNormalVisual(Gem.GemType.Orange, Visual(orangeSprite, 0.73f, 0.74f));
        library.SetSpecialVisual(SpecialGemType.RocketHorizontal, Visual(rocketHorizontalSprite, 0.83f, 0.6f));
        library.SetSpecialVisual(SpecialGemType.RocketVertical, Visual(rocketVerticalSprite, 0.42f, 0.95f));
        library.SetSpecialVisual(SpecialGemType.Bomb, Visual(bombSprite, 0.76f, 0.9f));
        library.SetSpecialVisual(SpecialGemType.RoyalOrb, Visual(royalOrbSprite, 0.88f, 0.9f));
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
    public void Library_MapsAllNormalAndSpecialSprites()
    {
        Assert.IsTrue(library.HasCompleteMapping);
        Assert.AreSame(redSprite, library.GetSprite(Gem.GemType.Red, SpecialGemType.None));
        Assert.AreSame(blueSprite, library.GetSprite(Gem.GemType.Blue, SpecialGemType.None));
        Assert.AreSame(greenSprite, library.GetSprite(Gem.GemType.Green, SpecialGemType.None));
        Assert.AreSame(yellowSprite, library.GetSprite(Gem.GemType.Yellow, SpecialGemType.None));
        Assert.AreSame(purpleSprite, library.GetSprite(Gem.GemType.Purple, SpecialGemType.None));
        Assert.AreSame(orangeSprite, library.GetSprite(Gem.GemType.Orange, SpecialGemType.None));
        Assert.AreSame(rocketHorizontalSprite, library.GetSprite(Gem.GemType.Red, SpecialGemType.RocketHorizontal));
        Assert.AreSame(rocketVerticalSprite, library.GetSprite(Gem.GemType.Blue, SpecialGemType.RocketVertical));
        Assert.AreSame(bombSprite, library.GetSprite(Gem.GemType.Green, SpecialGemType.Bomb));
        Assert.AreSame(royalOrbSprite, library.GetSprite(Gem.GemType.Yellow, SpecialGemType.RoyalOrb));
        Assert.AreNotSame(yellowSprite, orangeSprite);
        Assert.AreNotSame(
            library.GetSprite(Gem.GemType.Red, SpecialGemType.RocketHorizontal),
            library.GetSprite(Gem.GemType.Red, SpecialGemType.RocketVertical));
    }

    [Test]
    public void Library_UniformScaleFitsContentAndPreservesAspect()
    {
        float redScale = library.GetUniformScale(Gem.GemType.Red, SpecialGemType.None, redSprite);
        float purpleScale = library.GetUniformScale(Gem.GemType.Purple, SpecialGemType.None, purpleSprite);
        float rocketScale = library.GetUniformScale(Gem.GemType.Red, SpecialGemType.RocketHorizontal, rocketHorizontalSprite);

        Vector2 redVisible = VisibleSize(redSprite, library.GetNormalVisual(Gem.GemType.Red), redScale);
        Vector2 purpleVisible = VisibleSize(purpleSprite, library.GetNormalVisual(Gem.GemType.Purple), purpleScale);
        Vector2 rocketVisible = VisibleSize(
            rocketHorizontalSprite,
            library.GetVisual(Gem.GemType.Red, SpecialGemType.RocketHorizontal),
            rocketScale);

        Assert.AreEqual(0.5f, Mathf.Max(redVisible.x, redVisible.y), 0.001f);
        Assert.AreEqual(0.5f, Mathf.Max(purpleVisible.x, purpleVisible.y), 0.001f);
        Assert.AreEqual(0.52f, Mathf.Max(rocketVisible.x, rocketVisible.y), 0.001f);
        AssertUniformSpriteAspect(redSprite, library.GetNormalVisual(Gem.GemType.Red), redVisible);
        AssertUniformSpriteAspect(
            rocketHorizontalSprite,
            library.GetVisual(Gem.GemType.Red, SpecialGemType.RocketHorizontal),
            rocketVisible);
    }

    [Test]
    public void Gem_AppliesArtworkWithoutTintStretchOrBombRotation()
    {
        Gem gem = CreateGem();
        gem.BindVisualLibrary(library);
        gem.Initialize(1, 2, Gem.GemType.Yellow, SpecialGemType.Bomb);

        Assert.AreSame(bombSprite, gem.DisplaySprite);
        Assert.AreEqual(Color.white, gem.DisplayColor);
        Assert.AreEqual(Quaternion.identity, gem.transform.localRotation);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.y, 0.001f);
        AssertArtworkVisualScale(gem, library.GetUniformScale(Gem.GemType.Yellow, SpecialGemType.Bomb, bombSprite));

        gem.SetSpecial(SpecialGemType.RocketHorizontal);
        Assert.AreSame(rocketHorizontalSprite, gem.DisplaySprite);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        AssertArtworkVisualScale(gem, library.GetUniformScale(Gem.GemType.Yellow, SpecialGemType.RocketHorizontal, rocketHorizontalSprite));

        gem.SetSpecial(SpecialGemType.RocketVertical);
        Assert.AreSame(rocketVerticalSprite, gem.DisplaySprite);
        Assert.AreEqual(Color.white, gem.DisplayColor);
    }

    [Test]
    public void PrepareForPool_ResetsArtworkSpriteScaleTintAndSpecialState()
    {
        Gem gem = CreateGem();
        gem.BindVisualLibrary(library);
        gem.Initialize(2, 3, Gem.GemType.Blue, SpecialGemType.RoyalOrb);
        gem.SetSelected(true);

        gem.PrepareForPool();

        Assert.AreEqual(SpecialGemType.None, gem.Special);
        Assert.AreSame(blueSprite, gem.DisplaySprite);
        Assert.AreEqual(Color.white, gem.DisplayColor);
        Assert.AreEqual(Quaternion.identity, gem.transform.localRotation);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.y, 0.001f);
        AssertArtworkVisualScale(gem, library.GetUniformScale(Gem.GemType.Blue, SpecialGemType.None, blueSprite));

        gem.Initialize(4, 5, Gem.GemType.Orange, SpecialGemType.None);
        Assert.AreSame(orangeSprite, gem.DisplaySprite);
        Assert.AreEqual(Color.white, gem.DisplayColor);
        Assert.AreEqual(Gem.GemType.Orange, gem.Type);
        Assert.AreEqual(SpecialGemType.None, gem.Special);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        AssertArtworkVisualScale(gem, library.GetUniformScale(Gem.GemType.Orange, SpecialGemType.None, orangeSprite));
    }

    [Test]
    public void ArtworkScale_KeepsColliderIndependentFromVisualFit()
    {
        Sprite largeGreenSprite = CreateSprite("largeGreen", 512, 512);
        library.SetNormalVisual(Gem.GemType.Green, Visual(largeGreenSprite, 0.7f, 0.7f));

        Gem gem = CreateGem();
        CircleCollider2D collider = gem.GetComponent<CircleCollider2D>();
        collider.radius = 0.5f;
        gem.transform.position = Vector3.zero;
        gem.BindVisualLibrary(library);
        gem.Initialize(3, 3, Gem.GemType.Green, SpecialGemType.None);

        float artworkScale = library.GetUniformScale(Gem.GemType.Green, SpecialGemType.None, largeGreenSprite);
        Assert.Less(artworkScale, Gem.RestScale);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        AssertArtworkVisualScale(gem, artworkScale);
        Assert.AreEqual(0.5f * Gem.RestScale, gem.ColliderWorldRadius, 0.001f);
        Assert.IsTrue(collider.enabled);

        Physics2D.SyncTransforms();
        Collider2D hit = Physics2D.OverlapPoint(gem.transform.position);
        Assert.IsNotNull(hit);
        Assert.AreSame(gem, hit.GetComponent<Gem>());

        Vector2 nearEdge = (Vector2)gem.transform.position + new Vector2(0.18f, 0f);
        Collider2D edgeHit = Physics2D.OverlapPoint(nearEdge);
        Assert.IsNotNull(edgeHit);
        Assert.AreSame(gem, edgeHit.GetComponent<Gem>());
    }

    [Test]
    public void IncompleteLibrary_KeepsPlaceholderPaletteBehavior()
    {
        GemVisualLibrary incomplete = ScriptableObject.CreateInstance<GemVisualLibrary>();
        ownedObjects.Add(incomplete);
        incomplete.SetNormalVisual(Gem.GemType.Blue, Visual(blueSprite, 1f, 1f));

        Gem gem = CreateGem();
        gem.BindVisualLibrary(incomplete);
        gem.Initialize(0, 0, Gem.GemType.Blue, SpecialGemType.Bomb);

        Assert.IsFalse(incomplete.HasCompleteMapping);
        Assert.AreNotEqual(Color.white, gem.DisplayColor);
        Assert.AreEqual(0.52f, gem.transform.localScale.x, 0.001f);
        Assert.AreEqual(0.52f, gem.transform.localScale.y, 0.001f);
        Assert.AreNotEqual(Quaternion.identity, gem.transform.localRotation);
    }

    private Gem CreateGem()
    {
        GameObject gemObject = new GameObject("VisualGem");
        ownedObjects.Add(gemObject);
        gemObject.AddComponent<SpriteRenderer>();
        gemObject.AddComponent<CircleCollider2D>();
        return gemObject.AddComponent<Gem>();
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

    private static GemVisualLibrary.GemVisual Visual(Sprite sprite, float widthFraction, float heightFraction)
    {
        return new GemVisualLibrary.GemVisual
        {
            sprite = sprite,
            contentWidthFraction = widthFraction,
            contentHeightFraction = heightFraction,
            scaleMultiplier = 1f
        };
    }

    private static void AssertArtworkVisualScale(Gem gem, float expectedWorldScale)
    {
        Transform visual = gem.transform.Find(Gem.VisualChildName);
        Assert.IsNotNull(visual);
        Assert.AreEqual(expectedWorldScale, visual.lossyScale.x, 0.001f);
        Assert.AreEqual(expectedWorldScale, visual.lossyScale.y, 0.001f);
        Assert.AreEqual(visual.localScale.x, visual.localScale.y, 0.0001f);
    }

    private static void AssertUniformSpriteAspect(
        Sprite sprite,
        GemVisualLibrary.GemVisual visual,
        Vector2 visibleSize)
    {
        float spriteAspect = sprite.bounds.size.x / sprite.bounds.size.y;
        float scaledSpriteAspect =
            (visibleSize.x / visual.ResolvedWidthFraction) /
            (visibleSize.y / visual.ResolvedHeightFraction);
        Assert.AreEqual(spriteAspect, scaledSpriteAspect, 0.001f);
        Assert.AreEqual(
            spriteAspect * visual.ResolvedWidthFraction / visual.ResolvedHeightFraction,
            visibleSize.x / visibleSize.y,
            0.001f);
    }

    private static Vector2 VisibleSize(Sprite sprite, GemVisualLibrary.GemVisual visual, float scale)
    {
        return new Vector2(
            sprite.bounds.size.x * visual.ResolvedWidthFraction * scale,
            sprite.bounds.size.y * visual.ResolvedHeightFraction * scale);
    }
}

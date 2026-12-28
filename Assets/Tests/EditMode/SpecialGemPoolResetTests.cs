using NUnit.Framework;
using UnityEngine;

public class SpecialGemPoolResetTests
{
    [Test]
    public void PrepareForPool_ResetsSpecialStateScaleAndColor()
    {
        GameObject gemObject = new GameObject("PoolGem");
        gemObject.AddComponent<SpriteRenderer>();
        gemObject.AddComponent<CircleCollider2D>();
        Gem gem = gemObject.AddComponent<Gem>();

        gem.Initialize(2, 3, Gem.GemType.Blue, SpecialGemType.Bomb);
        Assert.AreEqual(SpecialGemType.Bomb, gem.Special);

        gem.PrepareForPool();

        Assert.AreEqual(SpecialGemType.None, gem.Special);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.x, 0.001f);
        Assert.AreEqual(Gem.RestScale, gem.transform.localScale.y, 0.001f);
        Assert.AreEqual(Quaternion.identity, gem.transform.localRotation);
        Assert.AreEqual((Color)GemPalette.Blue, gem.DisplayColor);

        Object.DestroyImmediate(gemObject);
    }
}

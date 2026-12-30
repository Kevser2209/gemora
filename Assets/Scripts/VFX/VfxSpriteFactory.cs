using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static partial class VfxSpriteFactory
{
    [AutoStaticsCleanup]
    private static Sprite glowSprite;

    [AutoStaticsCleanup]
    private static Sprite ringSprite;

    [AutoStaticsCleanup]
    private static Sprite beamSprite;

    [AutoStaticsCleanup]
    private static Sprite sparkleSprite;

    public static Sprite GetGlowSprite()
    {
        if (IsUsable(glowSprite))
        {
            return glowSprite;
        }

        glowSprite = CreateSprite("GemoraVfxGlow", 64, GlowAlpha);
        return glowSprite;
    }

    public static Sprite GetRingSprite()
    {
        if (IsUsable(ringSprite))
        {
            return ringSprite;
        }

        ringSprite = CreateSprite("GemoraVfxRing", 64, RingAlpha);
        return ringSprite;
    }

    public static Sprite GetBeamSprite()
    {
        if (IsUsable(beamSprite))
        {
            return beamSprite;
        }

        beamSprite = CreateSprite("GemoraVfxBeam", 64, BeamAlpha);
        return beamSprite;
    }

    public static Sprite GetSparkleSprite()
    {
        if (IsUsable(sparkleSprite))
        {
            return sparkleSprite;
        }

        sparkleSprite = CreateSprite("GemoraVfxSparkle", 32, SparkleAlpha);
        return sparkleSprite;
    }

    private static bool IsUsable(Sprite sprite)
    {
        return sprite != null && sprite.texture != null;
    }

    private static Sprite CreateSprite(string name, int size, System.Func<int, int, int, float> alphaSampler)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = name,
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave
        };

        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = Mathf.Clamp01(alphaSampler(x, y, size));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            size);
        sprite.name = name;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }

    private static float GlowAlpha(int x, int y, int size)
    {
        float nx = ((x + 0.5f) / size) * 2f - 1f;
        float ny = ((y + 0.5f) / size) * 2f - 1f;
        float distance = Mathf.Sqrt(nx * nx + ny * ny);
        return Mathf.Clamp01(1f - distance);
    }

    private static float RingAlpha(int x, int y, int size)
    {
        float nx = ((x + 0.5f) / size) * 2f - 1f;
        float ny = ((y + 0.5f) / size) * 2f - 1f;
        float distance = Mathf.Sqrt(nx * nx + ny * ny);
        float ring = 1f - Mathf.Abs(distance - 0.72f) / 0.18f;
        return Mathf.Clamp01(ring);
    }

    private static float BeamAlpha(int x, int y, int size)
    {
        float nx = ((x + 0.5f) / size) * 2f - 1f;
        float ny = ((y + 0.5f) / size) * 2f - 1f;
        float along = Mathf.Clamp01(1f - Mathf.Abs(ny) * 1.15f);
        float across = Mathf.Clamp01(1f - Mathf.Abs(nx));
        return along * across * across;
    }

    private static float SparkleAlpha(int x, int y, int size)
    {
        float nx = ((x + 0.5f) / size) * 2f - 1f;
        float ny = ((y + 0.5f) / size) * 2f - 1f;
        float diamond = 1f - (Mathf.Abs(nx) + Mathf.Abs(ny));
        float core = 1f - Mathf.Sqrt(nx * nx + ny * ny) * 1.6f;
        return Mathf.Clamp01(Mathf.Max(diamond, core));
    }
}

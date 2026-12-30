using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static partial class SettingsArt
{
    [AutoStaticsCleanup] private static Sprite musicIcon;
    [AutoStaticsCleanup] private static Sprite sfxIcon;
    [AutoStaticsCleanup] private static Sprite muteIcon;
    [AutoStaticsCleanup] private static Sprite gemHandle;

    public static Sprite GetMusicIcon()
    {
        if (IsUsable(musicIcon))
        {
            return musicIcon;
        }

        musicIcon = CreateSprite("GemoraSettingsMusic", MusicAlpha);
        return musicIcon;
    }

    public static Sprite GetSfxIcon()
    {
        if (IsUsable(sfxIcon))
        {
            return sfxIcon;
        }

        sfxIcon = CreateSprite("GemoraSettingsSfx", SfxAlpha);
        return sfxIcon;
    }

    public static Sprite GetMuteIcon()
    {
        if (IsUsable(muteIcon))
        {
            return muteIcon;
        }

        muteIcon = CreateSprite("GemoraSettingsMute", MuteAlpha);
        return muteIcon;
    }

    public static Sprite GetGemHandle()
    {
        if (IsUsable(gemHandle))
        {
            return gemHandle;
        }

        gemHandle = CreateSprite("GemoraSettingsGemHandle", GemAlpha);
        return gemHandle;
    }

    private static bool IsUsable(Sprite sprite)
    {
        return sprite != null && sprite.texture != null;
    }

    private static Sprite CreateSprite(string name, System.Func<int, int, int, float> alphaAt)
    {
        const int size = 64;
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
                float alpha = Mathf.Clamp01(alphaAt(x, y, size));
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        sprite.name = name;
        return sprite;
    }

    private static float MusicAlpha(int x, int y, int size)
    {
        float nx = (x + 0.5f) / size;
        float ny = (y + 0.5f) / size;
        float head = Ellipse(nx, ny, 0.34f, 0.30f, 0.16f, 0.12f);
        float stem = Rect(nx, ny, 0.46f, 0.28f, 0.54f, 0.78f);
        float flag = Ellipse(nx, ny, 0.62f, 0.70f, 0.16f, 0.10f);
        return Mathf.Max(head, Mathf.Max(stem, flag));
    }

    private static float SfxAlpha(int x, int y, int size)
    {
        float nx = (x + 0.5f) / size;
        float ny = (y + 0.5f) / size;
        float body = Rect(nx, ny, 0.18f, 0.38f, 0.38f, 0.62f);
        float cone = Triangle(nx, ny, 0.36f, 0.50f, 0.58f, 0.28f, 0.58f, 0.72f);
        float wave = Ring(nx, ny, 0.62f, 0.50f, 0.16f, 0.05f) * (nx > 0.60f ? 1f : 0f);
        float wave2 = Ring(nx, ny, 0.62f, 0.50f, 0.26f, 0.045f) * (nx > 0.60f ? 1f : 0f);
        return Mathf.Max(body, Mathf.Max(cone, Mathf.Max(wave, wave2)));
    }

    private static float MuteAlpha(int x, int y, int size)
    {
        float speaker = SfxAlpha(x, y, size);
        float nx = (x + 0.5f) / size;
        float ny = (y + 0.5f) / size;
        float slash = Mathf.Abs((nx - 0.22f) - (ny - 0.18f)) < 0.045f && nx > 0.18f && nx < 0.86f ? 1f : 0f;
        return Mathf.Max(speaker * 0.55f, slash);
    }

    private static float GemAlpha(int x, int y, int size)
    {
        float nx = (x + 0.5f) / size;
        float ny = (y + 0.5f) / size;
        float dx = Mathf.Abs(nx - 0.5f);
        float dy = Mathf.Abs(ny - 0.5f);
        float diamond = dx / 0.38f + dy / 0.46f;
        if (diamond > 1f)
        {
            return 0f;
        }

        float edge = Mathf.Clamp01((1f - diamond) / 0.18f);
        return Mathf.Lerp(0.72f, 1f, edge);
    }

    private static float Ellipse(float x, float y, float cx, float cy, float rx, float ry)
    {
        float dx = (x - cx) / rx;
        float dy = (y - cy) / ry;
        return dx * dx + dy * dy <= 1f ? 1f : 0f;
    }

    private static float Rect(float x, float y, float x0, float y0, float x1, float y1)
    {
        return x >= x0 && x <= x1 && y >= y0 && y <= y1 ? 1f : 0f;
    }

    private static float Ring(float x, float y, float cx, float cy, float radius, float thickness)
    {
        float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
        return Mathf.Abs(d - radius) <= thickness ? 1f : 0f;
    }

    private static float Triangle(float x, float y, float ax, float ay, float bx, float by, float cx, float cy)
    {
        float d1 = Sign(x, y, ax, ay, bx, by);
        float d2 = Sign(x, y, bx, by, cx, cy);
        float d3 = Sign(x, y, cx, cy, ax, ay);
        bool hasNeg = d1 < 0f || d2 < 0f || d3 < 0f;
        bool hasPos = d1 > 0f || d2 > 0f || d3 > 0f;
        return !(hasNeg && hasPos) ? 1f : 0f;
    }

    private static float Sign(float px, float py, float ax, float ay, float bx, float by)
    {
        return (px - bx) * (ay - by) - (ax - bx) * (py - by);
    }
}

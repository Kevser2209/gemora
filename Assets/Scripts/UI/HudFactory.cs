using TMPro;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static partial class HudFactory
{
    private const string TurkishGlyphs = "çÇğĞıİöÖşŞüÜ";
    private const string UiCharacterSet =
        " !\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|}~·" +
        TurkishGlyphs;

    [AutoStaticsCleanup]
    private static Sprite roundedSprite;

    [AutoStaticsCleanup]
    private static Sprite starSprite;

    [AutoStaticsCleanup]
    private static Sprite checkSprite;

    [AutoStaticsCleanup]
    private static TMP_FontAsset uiFont;

    [AutoStaticsCleanup]
    private static Font uiFontSource;

    public static GameplayHud Ensure()
    {
        Canvas canvas = EnsureCanvas();
        EnsureEventSystem();
        RectTransform safeArea = EnsureSafeArea(canvas.transform);
        GameplayHud hud = EnsureHud(safeArea);
        hud.BuildIfNeeded();
        return hud;
    }

    public static int CountNamed(string objectName)
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        int count = 0;
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null && objects[i].name == objectName)
            {
                count++;
            }
        }

        return count;
    }

    public static TMP_FontAsset GetUiFont()
    {
        if (IsUsableFont(uiFont))
        {
            return uiFont;
        }

        uiFont = LoadPersistentUiFont();
        if (IsUsableFont(uiFont))
        {
            return uiFont;
        }

        uiFont = CreateRuntimeUiFont();
        if (IsUsableFont(uiFont))
        {
            EnsureTurkishGlyphs(uiFont);
        }

        return uiFont;
    }

    public static Sprite GetStarSprite()
    {
        if (starSprite != null && starSprite.texture != null)
        {
            return starSprite;
        }

        starSprite = CreateGeneratedSprite("GemoraHudStar", 64, StarAlpha);
        return starSprite;
    }

    public static Sprite GetCheckSprite()
    {
        if (checkSprite != null && checkSprite.texture != null)
        {
            return checkSprite;
        }

        checkSprite = CreateGeneratedSprite("GemoraHudCheck", 64, CheckAlpha);
        return checkSprite;
    }

    public static Sprite GetRoundedSprite()
    {
        if (roundedSprite != null && roundedSprite.texture != null)
        {
            return roundedSprite;
        }

        const int size = 64;
        const int radius = 16;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "GemoraHudRounded",
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear,
            hideFlags = HideFlags.HideAndDontSave
        };

        Color32[] pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = CornerAlpha(x, y, size, radius);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        roundedSprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect,
            new Vector4(radius, radius, radius, radius));
        roundedSprite.name = "GemoraHudRounded";
        return roundedSprite;
    }

    private static TMP_FontAsset LoadPersistentUiFont()
    {
        TMP_FontAsset liberationSans = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        if (IsUsableFont(liberationSans))
        {
            return liberationSans;
        }

        if (TMP_Settings.instance != null && IsUsableFont(TMP_Settings.defaultFontAsset))
        {
            return TMP_Settings.defaultFontAsset;
        }

        return Resources.Load<TMP_Settings>("TMP Settings") != null && TMP_Settings.instance != null
            ? TMP_Settings.defaultFontAsset
            : null;
    }

    private static TMP_FontAsset CreateRuntimeUiFont()
    {
        Font source = Font.CreateDynamicFontFromOSFont(
            new[] { "Arial", "Helvetica Neue", "Helvetica", "Noto Sans", "Liberation Sans", "Segoe UI" },
            72);
        if (source == null)
        {
            return null;
        }

        source.hideFlags = HideFlags.HideAndDontSave;
        try
        {
            TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(source);
            if (created == null)
            {
                return null;
            }

            created.hideFlags = HideFlags.HideAndDontSave;
            uiFontSource = source;
            return created;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    private static bool IsUsableFont(TMP_FontAsset font)
    {
        return font != null;
    }

    private static void EnsureTurkishGlyphs(TMP_FontAsset font)
    {
        if (!IsUsableFont(font) || font.atlasPopulationMode == AtlasPopulationMode.Static)
        {
            return;
        }

        font.TryAddCharacters(UiCharacterSet);
    }

    private static Sprite CreateGeneratedSprite(string name, int size, System.Func<int, int, int, float> alphaAt)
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
                float alpha = alphaAt(x, y, size);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(alpha) * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        Sprite sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0,
            SpriteMeshType.FullRect);
        sprite.name = name;
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return sprite;
    }

    private static float StarAlpha(int x, int y, int size)
    {
        float px = ((x + 0.5f) / size) * 2f - 1f;
        float py = ((y + 0.5f) / size) * 2f - 1f;
        return PointInStar(px, py) ? 1f : StarEdgeAlpha(px, py);
    }

    private static float StarEdgeAlpha(float px, float py)
    {
        const float sample = 0.035f;
        int hits = 0;
        if (PointInStar(px + sample, py)) hits++;
        if (PointInStar(px - sample, py)) hits++;
        if (PointInStar(px, py + sample)) hits++;
        if (PointInStar(px, py - sample)) hits++;
        return hits > 0 ? 0.55f : 0f;
    }

    private static bool PointInStar(float x, float y)
    {
        const int points = 5;
        const float outer = 0.92f;
        const float inner = 0.38f;
        bool inside = false;
        float previousX = 0f;
        float previousY = 0f;
        for (int i = 0; i <= points * 2; i++)
        {
            float angle = (-Mathf.PI * 0.5f) + i * (Mathf.PI / points);
            float radius = (i % 2 == 0) ? outer : inner;
            float currentX = Mathf.Cos(angle) * radius;
            float currentY = Mathf.Sin(angle) * radius;
            if (i > 0)
            {
                bool intersects = (currentY > y) != (previousY > y) &&
                    x < (previousX - currentX) * (y - currentY) / ((previousY - currentY) + 0.00001f) + currentX;
                if (intersects)
                {
                    inside = !inside;
                }
            }

            previousX = currentX;
            previousY = currentY;
        }

        return inside;
    }

    private static float CheckAlpha(int x, int y, int size)
    {
        float px = (x + 0.5f) / size;
        float py = (y + 0.5f) / size;
        float first = DistanceToSegment(px, py, 0.18f, 0.48f, 0.40f, 0.24f);
        float second = DistanceToSegment(px, py, 0.40f, 0.24f, 0.84f, 0.76f);
        float distance = Mathf.Min(first, second);
        return Mathf.Clamp01(1f - (distance - 0.07f) / 0.04f);
    }

    private static float DistanceToSegment(float px, float py, float ax, float ay, float bx, float by)
    {
        float abx = bx - ax;
        float aby = by - ay;
        float apx = px - ax;
        float apy = py - ay;
        float lengthSq = abx * abx + aby * aby;
        float t = lengthSq > 0f ? Mathf.Clamp01((apx * abx + apy * aby) / lengthSq) : 0f;
        float dx = px - (ax + abx * t);
        float dy = py - (ay + aby * t);
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    private static Canvas EnsureCanvas()
    {
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        Canvas keeper = null;
        for (int i = 0; i < canvases.Length; i++)
        {
            if (canvases[i] == null || canvases[i].name != HudLayout.CanvasName)
            {
                continue;
            }

            if (keeper == null)
            {
                keeper = canvases[i];
            }
            else
            {
                DestroyObject(canvases[i].gameObject);
            }
        }

        if (keeper == null)
        {
            GameObject canvasObject = new GameObject(HudLayout.CanvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            keeper = canvasObject.GetComponent<Canvas>();
        }

        keeper.renderMode = RenderMode.ScreenSpaceOverlay;
        keeper.sortingOrder = 100;
        CanvasScaler scaler = keeper.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = keeper.gameObject.AddComponent<CanvasScaler>();
        }

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = HudLayout.ReferenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f;
        if (keeper.GetComponent<GraphicRaycaster>() == null)
        {
            keeper.gameObject.AddComponent<GraphicRaycaster>();
        }

        return keeper;
    }

    private static void EnsureEventSystem()
    {
        EventSystem[] systems = Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include);
        EventSystem keeper = null;
        for (int i = 0; i < systems.Length; i++)
        {
            if (systems[i] == null)
            {
                continue;
            }

            if (keeper == null)
            {
                keeper = systems[i];
            }
            else
            {
                DestroyObject(systems[i].gameObject);
            }
        }

        if (keeper == null)
        {
            GameObject eventObject = new GameObject(HudLayout.EventSystemName);
            keeper = eventObject.AddComponent<EventSystem>();
        }

        keeper.gameObject.name = HudLayout.EventSystemName;

        if (keeper.GetComponent<InputSystemUIInputModule>() == null)
        {
            StandaloneInputModule legacy = keeper.GetComponent<StandaloneInputModule>();
            if (legacy != null)
            {
                DestroyObject(legacy);
            }

            keeper.gameObject.AddComponent<InputSystemUIInputModule>();
        }
    }

    private static RectTransform EnsureSafeArea(Transform canvas)
    {
        Transform existing = canvas.Find(HudLayout.SafeAreaName);
        GameObject safeObject = existing != null ? existing.gameObject : new GameObject(HudLayout.SafeAreaName, typeof(RectTransform));
        safeObject.transform.SetParent(canvas, false);
        RectTransform rect = safeObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        if (safeObject.GetComponent<HudSafeArea>() == null)
        {
            safeObject.AddComponent<HudSafeArea>();
        }

        return rect;
    }

    private static GameplayHud EnsureHud(Transform safeArea)
    {
        GameplayHud[] huds = Object.FindObjectsByType<GameplayHud>(FindObjectsInactive.Include);
        GameplayHud keeper = null;
        for (int i = 0; i < huds.Length; i++)
        {
            if (huds[i] == null)
            {
                continue;
            }

            if (keeper == null)
            {
                keeper = huds[i];
            }
            else
            {
                DestroyObject(huds[i].gameObject);
            }
        }

        if (keeper == null)
        {
            GameObject hudObject = new GameObject(HudLayout.HudRootName, typeof(RectTransform));
            keeper = hudObject.AddComponent<GameplayHud>();
        }

        keeper.gameObject.name = HudLayout.HudRootName;
        keeper.transform.SetParent(safeArea, false);
        RectTransform rect = keeper.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return keeper;
    }

    private static float CornerAlpha(int x, int y, int size, int radius)
    {
        int cx = x < radius ? radius : (x >= size - radius ? size - radius - 1 : x);
        int cy = y < radius ? radius : (y >= size - radius ? size - radius - 1 : y);
        if (cx == x && cy == y)
        {
            return 1f;
        }

        float dx = x - cx;
        float dy = y - cy;
        float distance = Mathf.Sqrt(dx * dx + dy * dy);
        return Mathf.Clamp01(radius - distance + 0.5f);
    }

    private static void DestroyObject(Object target)
    {
        if (target == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Object.Destroy(target);
        }
        else
        {
            Object.DestroyImmediate(target);
        }
    }
}

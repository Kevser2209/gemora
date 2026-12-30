using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class MenuUiFactory
{
    public static Canvas EnsureCanvas(string canvasName)
    {
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include);
        Canvas keeper = null;
        for (int i = 0; i < canvases.Length; i++)
        {
            if (canvases[i] == null || canvases[i].name != canvasName)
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
            GameObject canvasObject = new GameObject(canvasName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            keeper = canvasObject.GetComponent<Canvas>();
        }

        keeper.renderMode = RenderMode.ScreenSpaceOverlay;
        keeper.sortingOrder = 50;
        CanvasScaler scaler = keeper.GetComponent<CanvasScaler>();
        if (scaler == null)
        {
            scaler = keeper.gameObject.AddComponent<CanvasScaler>();
        }

        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = MenuLayout.ReferenceResolution;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        if (keeper.GetComponent<GraphicRaycaster>() == null)
        {
            keeper.gameObject.AddComponent<GraphicRaycaster>();
        }

        return keeper;
    }

    public static void EnsureEventSystem()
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
            GameObject eventObject = new GameObject(MenuLayout.EventSystemName);
            keeper = eventObject.AddComponent<EventSystem>();
        }

        keeper.gameObject.name = MenuLayout.EventSystemName;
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

    public static RectTransform EnsureSafeArea(Transform canvas)
    {
        Transform existing = canvas.Find(MenuLayout.SafeAreaName);
        GameObject safeObject = existing != null ? existing.gameObject : new GameObject(MenuLayout.SafeAreaName, typeof(RectTransform));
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

    public static RectTransform EnsureNamedRoot(Transform parent, string rootName)
    {
        Transform existing = parent.Find(rootName);
        GameObject rootObject = existing != null ? existing.gameObject : new GameObject(rootName, typeof(RectTransform));
        rootObject.transform.SetParent(parent, false);
        RectTransform rect = rootObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    public static Image CreateImage(Transform parent, string name, Sprite sprite, bool raycast)
    {
        Transform existing = parent.Find(name);
        GameObject imageObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        Image image = imageObject.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = raycast;
        image.color = Color.white;
        return image;
    }

    public static TextMeshProUGUI CreateText(Transform parent, string name, float size, FontStyles style, TextAlignmentOptions alignment)
    {
        Transform existing = parent.Find(name);
        GameObject textObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        TMP_FontAsset font = HudFactory.GetUiFont();
        if (font != null)
        {
            text.font = font;
        }

        text.fontSize = size;
        text.fontStyle = style;
        text.alignment = alignment;
        text.color = MenuLayout.TextPrimary;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
        return text;
    }

    public static Button CreateSpriteButton(Transform parent, string name, Sprite sprite)
    {
        Transform existing = parent.Find(name);
        GameObject buttonObject = existing != null
            ? existing.gameObject
            : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(MenuPressAnimator));
        buttonObject.transform.SetParent(parent, false);
        Image image = buttonObject.GetComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = true;
        image.color = Color.white;
        if (buttonObject.GetComponent<MenuPressAnimator>() == null)
        {
            buttonObject.AddComponent<MenuPressAnimator>();
        }

        Button button = buttonObject.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.targetGraphic = image;
        return button;
    }

    public static Camera EnsureCamera()
    {
        if (Object.FindAnyObjectByType<BoardManager>() != null)
        {
            return Camera.main;
        }

        Camera keeper = Camera.main;
        if (keeper == null)
        {
            keeper = Object.FindAnyObjectByType<Camera>();
        }

        if (keeper == null)
        {
            GameObject cameraObject = new GameObject("MenuCamera");
            keeper = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
        }

        if (keeper.GetComponent<AudioListener>() == null && Object.FindAnyObjectByType<AudioListener>() == null)
        {
            keeper.gameObject.AddComponent<AudioListener>();
        }

        keeper.clearFlags = CameraClearFlags.SolidColor;
        keeper.backgroundColor = MenuLayout.NavyDeep;
        keeper.orthographic = true;
        keeper.orthographicSize = 5f;
        return keeper;
    }

    public static void EnsureAudio()
    {
        AudioManager manager = AudioManager.Ensure();
        manager.PlayMusic();
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    public static void Place(RectTransform rect, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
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

    public static void DestroyObject(Object target)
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

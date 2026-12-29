using UnityEngine;

[DisallowMultipleComponent]
public sealed class HudSafeArea : MonoBehaviour
{
    private Rect lastSafeArea;
    private Vector2 lastScreenSize;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    private void LateUpdate()
    {
        Rect safeArea = Screen.safeArea;
        Vector2 screenSize = new Vector2(Screen.width, Screen.height);
        if (safeArea == lastSafeArea && screenSize == lastScreenSize)
        {
            return;
        }

        Apply();
    }

    public void Apply()
    {
        Apply(Screen.safeArea, new Vector2(Screen.width, Screen.height));
    }

    public void Apply(Rect safeArea, Vector2 screenSize)
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (rectTransform == null)
        {
            return;
        }

        HudLayout.GetSafeAreaAnchors(safeArea, screenSize, out Vector2 anchorMin, out Vector2 anchorMax);
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        lastSafeArea = safeArea;
        lastScreenSize = screenSize;
    }
}

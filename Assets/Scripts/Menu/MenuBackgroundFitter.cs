using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MenuBackgroundFitter : MonoBehaviour
{
    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Vector2 lastParentSize;
    private Vector2 spriteSize;

    public void Bind(Sprite sprite)
    {
        Image image = GetComponent<Image>();
        if (image != null)
        {
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.type = Image.Type.Simple;
        }

        spriteSize = sprite != null
            ? new Vector2(sprite.rect.width, sprite.rect.height)
            : MenuLayout.BackgroundPixelSize;
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    private void LateUpdate()
    {
        Apply();
    }

    public void Apply()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (rectTransform == null)
        {
            return;
        }

        parentRect = rectTransform.parent as RectTransform;
        Vector2 viewport = parentRect != null ? parentRect.rect.size : MenuLayout.ReferenceResolution;
        if (viewport.x <= 1f || viewport.y <= 1f)
        {
            viewport = MenuLayout.ReferenceResolution;
        }

        if (viewport == lastParentSize && rectTransform.sizeDelta.x > 0f)
        {
            return;
        }

        lastParentSize = viewport;
        Vector2 cover = MenuLayout.CoverSize(spriteSize.x > 0f ? spriteSize : MenuLayout.BackgroundPixelSize, viewport);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.sizeDelta = cover;
    }
}

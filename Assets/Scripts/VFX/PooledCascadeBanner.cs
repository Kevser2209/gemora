using TMPro;
using UnityEngine;

public sealed class PooledCascadeBanner : MonoBehaviour
{
    private TextMeshPro label;
    private float duration;
    private float elapsed;
    private Vector3 startPosition;
    private Color startColor;

    public string DisplayedText => label != null ? label.text : string.Empty;

    public void Cache()
    {
        if (label == null)
        {
            label = GetComponent<TextMeshPro>();
        }

        if (label == null)
        {
            label = gameObject.AddComponent<TextMeshPro>();
        }

        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 4.2f;
        label.fontStyle = FontStyles.Bold;
        label.raycastTarget = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.overflowMode = TextOverflowModes.Overflow;
        TMP_FontAsset font = HudFactory.GetUiFont();
        if (font != null)
        {
            label.font = font;
        }
    }

    public void Play(Vector3 worldPosition, string text, Color color, string sortingLayerName, int sortingOrder)
    {
        Cache();
        startPosition = worldPosition;
        transform.position = worldPosition;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        duration = VfxLayout.CascadeBannerDuration;
        elapsed = 0f;
        startColor = color;
        label.text = text ?? string.Empty;
        label.color = startColor;
        MeshRenderer renderer = label.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sortingLayerName = sortingLayerName;
            renderer.sortingOrder = sortingOrder;
        }

        enabled = true;
    }

    public bool Tick(float deltaTime)
    {
        if (duration <= 0f)
        {
            return true;
        }

        elapsed += Mathf.Max(0f, deltaTime);
        float t = Mathf.Clamp01(elapsed / duration);
        float rise = Mathf.Lerp(0f, 0.28f, t);
        transform.position = startPosition + new Vector3(0f, rise, 0f);
        float scale = t < 0.18f ? Mathf.Lerp(0.72f, 1.08f, t / 0.18f) : Mathf.Lerp(1.08f, 1f, (t - 0.18f) / 0.82f);
        transform.localScale = new Vector3(scale, scale, 1f);
        if (label != null)
        {
            Color color = startColor;
            color.a = t < 0.7f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.7f) / 0.3f);
            label.color = color;
        }

        return t >= 1f;
    }

    public void Stop()
    {
        elapsed = duration;
        if (label != null)
        {
            Color color = startColor;
            color.a = 0f;
            label.color = color;
            label.text = string.Empty;
        }
    }
}

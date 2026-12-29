using UnityEngine;

public sealed class IceShardBurst : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float duration;
    private float elapsed;
    private float startScale;
    private float endScale;
    private Color startColor;

    public void Cache()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }
    }

    public void Play(Vector3 worldPosition, Sprite sprite, bool destroyed, string sortingLayerName, int sortingOrder)
    {
        Cache();
        transform.position = worldPosition;
        transform.rotation = Quaternion.identity;
        duration = destroyed ? 0.38f : 0.22f;
        elapsed = 0f;
        startScale = destroyed ? 0.42f : 0.28f;
        endScale = destroyed ? 0.72f : 0.46f;
        startColor = destroyed
            ? new Color(0.86f, 0.96f, 1f, 0.95f)
            : new Color(0.78f, 0.92f, 1f, 0.72f);

        spriteRenderer.sprite = sprite;
        spriteRenderer.color = startColor;
        spriteRenderer.sortingLayerName = sortingLayerName;
        spriteRenderer.sortingOrder = sortingOrder;
        transform.localScale = new Vector3(startScale, startScale, 1f);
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
        float scale = Mathf.Lerp(startScale, endScale, t);
        transform.localScale = new Vector3(scale, scale, 1f);
        if (spriteRenderer != null)
        {
            Color color = startColor;
            color.a = Mathf.Lerp(startColor.a, 0f, t);
            spriteRenderer.color = color;
        }

        return t >= 1f;
    }

    public void Stop()
    {
        elapsed = duration;
        if (spriteRenderer != null)
        {
            Color color = startColor;
            color.a = 0f;
            spriteRenderer.color = color;
        }
    }
}

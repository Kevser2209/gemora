using UnityEngine;

public sealed class PooledSpriteBurst : MonoBehaviour
{
    public enum BurstKind
    {
        Shockwave,
        Beam,
        Sparkle,
        Trail
    }

    private SpriteRenderer spriteRenderer;
    private float duration;
    private float elapsed;
    private float startScaleX;
    private float startScaleY;
    private float endScaleX;
    private float endScaleY;
    private Color startColor;
    private Vector3 startPosition;
    private Vector3 endPosition;
    private bool moving;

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

    public void Play(
        Vector3 worldPosition,
        Sprite sprite,
        Color color,
        BurstKind kind,
        string sortingLayerName,
        int sortingOrder,
        Vector3? targetPosition = null,
        float rotationZ = 0f)
    {
        Cache();
        transform.position = worldPosition;
        transform.rotation = Quaternion.Euler(0f, 0f, rotationZ);
        elapsed = 0f;
        startColor = color;
        startPosition = worldPosition;
        endPosition = targetPosition ?? worldPosition;
        moving = targetPosition.HasValue;
        ConfigureKind(kind);

        spriteRenderer.sprite = sprite;
        spriteRenderer.color = startColor;
        spriteRenderer.sortingLayerName = sortingLayerName;
        spriteRenderer.sortingOrder = sortingOrder;
        transform.localScale = new Vector3(startScaleX, startScaleY, 1f);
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
        float scaleX = Mathf.Lerp(startScaleX, endScaleX, t);
        float scaleY = Mathf.Lerp(startScaleY, endScaleY, t);
        transform.localScale = new Vector3(scaleX, scaleY, 1f);
        if (moving)
        {
            transform.position = Vector3.Lerp(startPosition, endPosition, t);
        }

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
        moving = false;
        if (spriteRenderer != null)
        {
            Color color = startColor;
            color.a = 0f;
            spriteRenderer.color = color;
        }
    }

    private void ConfigureKind(BurstKind kind)
    {
        switch (kind)
        {
            case BurstKind.Beam:
                duration = VfxLayout.BeamDuration;
                startScaleX = 0.12f;
                startScaleY = 0.55f;
                endScaleX = 0.04f;
                endScaleY = 0.92f;
                break;
            case BurstKind.Sparkle:
                duration = 0.26f;
                startScaleX = 0.18f;
                startScaleY = 0.18f;
                endScaleX = 0.42f;
                endScaleY = 0.42f;
                break;
            case BurstKind.Trail:
                duration = VfxLayout.RocketTrailDuration;
                startScaleX = 0.16f;
                startScaleY = 0.42f;
                endScaleX = 0.08f;
                endScaleY = 1.15f;
                break;
            default:
                duration = VfxLayout.ShockwaveDuration;
                startScaleX = 0.28f;
                startScaleY = 0.28f;
                endScaleX = 1.35f;
                endScaleY = 1.35f;
                break;
        }
    }
}

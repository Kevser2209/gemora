using System.Collections;
using UnityEngine;

public class Gem : MonoBehaviour
{
    public enum GemType
    {
        Red,
        Blue,
        Green,
        Yellow,
        Purple,
        Orange
    }

    public const float RestScale = 0.45f;
    public const float SelectedScale = 0.52f;

    public GemType Type { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool IsSelected => isSelected;
    public Color DisplayColor => spriteRenderer != null ? spriteRenderer.color : GemPalette.GetColor(Type);

    private SpriteRenderer spriteRenderer;
    private Collider2D gemCollider;
    private bool isSelected;
    private int animationVersion;

    private void Awake()
    {
        CacheComponents();
    }

    public void Initialize(int x, int y, GemType type)
    {
        CacheComponents();
        StopActiveAnimation();

        X = x;
        Y = y;
        Type = type;
        isSelected = false;

        transform.localScale = Vector3.one * RestScale;
        transform.localRotation = Quaternion.identity;

        if (gemCollider != null)
        {
            gemCollider.enabled = true;
        }

        ApplyRestColor();
        gameObject.name = $"Gem_{x}_{y}";
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        float scale = selected ? SelectedScale : RestScale;
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void SetPosition(int x, int y)
    {
        X = x;
        Y = y;
        gameObject.name = $"Gem_{x}_{y}";
    }

    public void PrepareForPool()
    {
        StopActiveAnimation();
        isSelected = false;
        transform.localScale = Vector3.one * RestScale;
        transform.localRotation = Quaternion.identity;
        ApplyRestColor();

        if (gemCollider != null)
        {
            gemCollider.enabled = false;
        }
    }

    public IEnumerator MoveTo(Vector3 targetPosition, float duration)
    {
        int version = animationVersion;
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            if (version != animationVersion)
            {
                yield break;
            }

            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            t = Mathf.SmoothStep(0f, 1f, t);
            transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            yield return null;
        }

        if (version == animationVersion)
        {
            transform.position = targetPosition;
        }
    }

    public IEnumerator PopAnimation()
    {
        int version = animationVersion;
        CacheComponents();

        Vector3 originalScale = transform.localScale;
        Vector3 expandedScale = originalScale * 1.2f;
        Color originalColor = spriteRenderer != null ? spriteRenderer.color : GemPalette.GetColor(Type);

        float elapsedTime = 0f;
        float duration = 0.08f;

        while (elapsedTime < duration)
        {
            if (version != animationVersion)
            {
                yield break;
            }

            elapsedTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(
                originalScale,
                expandedScale,
                Mathf.Clamp01(elapsedTime / duration));
            yield return null;
        }

        elapsedTime = 0f;
        duration = 0.15f;

        while (elapsedTime < duration)
        {
            if (version != animationVersion)
            {
                yield break;
            }

            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            transform.localScale = Vector3.Lerp(expandedScale, Vector3.zero, t);

            if (spriteRenderer != null)
            {
                spriteRenderer.color = new Color(
                    originalColor.r,
                    originalColor.g,
                    originalColor.b,
                    1f - t);
            }

            yield return null;
        }

        if (version == animationVersion)
        {
            transform.localScale = Vector3.zero;
        }
    }

    private void CacheComponents()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (gemCollider == null)
        {
            gemCollider = GetComponent<Collider2D>();
        }
    }

    private void ApplyRestColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = GemPalette.GetColor(Type);
        }
    }

    private void StopActiveAnimation()
    {
        animationVersion++;
        StopAllCoroutines();
    }
}

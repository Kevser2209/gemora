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
    public SpecialGemType Special { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool IsSelected => isSelected;
    public bool IsSpecial => SpecialGemRules.IsSpecial(Special);
    public Color DisplayColor => spriteRenderer != null ? spriteRenderer.color : GemPalette.GetColor(Type);

    private SpriteRenderer spriteRenderer;
    private Collider2D gemCollider;
    private bool isSelected;
    private bool hintActive;
    private int animationVersion;

    private void Awake()
    {
        CacheComponents();
    }

    public void Initialize(int x, int y, GemType type)
    {
        Initialize(x, y, type, SpecialGemType.None);
    }

    public void Initialize(int x, int y, GemType type, SpecialGemType special)
    {
        CacheComponents();
        StopActiveAnimation();

        X = x;
        Y = y;
        Type = type;
        Special = special;
        isSelected = false;
        hintActive = false;

        transform.localRotation = Quaternion.identity;

        if (gemCollider != null)
        {
            gemCollider.enabled = true;
        }

        ApplyVisualState();
        gameObject.name = $"Gem_{x}_{y}";
    }

    public void SetSpecial(SpecialGemType special)
    {
        Special = special;
        ApplyVisualState();
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        ApplyScale();
    }

    public void SetHint(bool active)
    {
        hintActive = active;
        ApplyScale();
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
        hintActive = false;
        Special = SpecialGemType.None;
        transform.localRotation = Quaternion.identity;
        ApplyVisualState();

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

    private void ApplyVisualState()
    {
        ApplyScale();
        ApplyRestColor();
        ApplySpecialMarker();
    }

    private void ApplyScale()
    {
        Vector3 scale = GetRestScale();
        if (isSelected)
        {
            scale *= SelectedScale / RestScale;
        }
        else if (hintActive)
        {
            scale *= 1.12f;
        }

        transform.localScale = scale;
    }

    private Vector3 GetRestScale()
    {
        switch (Special)
        {
            case SpecialGemType.RocketHorizontal:
                return new Vector3(0.56f, 0.34f, 1f);
            case SpecialGemType.RocketVertical:
                return new Vector3(0.34f, 0.56f, 1f);
            case SpecialGemType.Bomb:
                return new Vector3(0.52f, 0.52f, 1f);
            case SpecialGemType.RoyalOrb:
                return new Vector3(0.5f, 0.5f, 1f);
            default:
                return new Vector3(RestScale, RestScale, 1f);
        }
    }

    private void ApplyRestColor()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (Special == SpecialGemType.RoyalOrb)
        {
            spriteRenderer.color = new Color(1f, 0.92f, 0.45f, 1f);
            return;
        }

        Color color = GemPalette.GetColor(Type);
        if (Special == SpecialGemType.Bomb)
        {
            color = Color.Lerp(color, Color.white, 0.28f);
        }
        else if (SpecialGemRules.IsRocket(Special))
        {
            color = Color.Lerp(color, Color.white, 0.18f);
        }

        spriteRenderer.color = color;
    }

    private void ApplySpecialMarker()
    {
        transform.localRotation = Special == SpecialGemType.Bomb
            ? Quaternion.Euler(0f, 0f, 45f)
            : Quaternion.identity;
    }

    private void StopActiveAnimation()
    {
        animationVersion++;
        StopAllCoroutines();
    }
}

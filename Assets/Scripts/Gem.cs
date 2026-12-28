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
    public const string VisualChildName = "Visual";

    public GemType Type { get; private set; }
    public SpecialGemType Special { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }
    public bool IsSelected => isSelected;
    public bool IsSpecial => SpecialGemRules.IsSpecial(Special);
    public Color DisplayColor => spriteRenderer != null ? spriteRenderer.color : GemPalette.GetColor(Type);
    public Sprite DisplaySprite => spriteRenderer != null ? spriteRenderer.sprite : null;
    public GemVisualLibrary VisualLibrary => visualLibrary;
    public float ColliderWorldRadius
    {
        get
        {
            CircleCollider2D circle = gemCollider as CircleCollider2D;
            if (circle == null)
            {
                circle = GetComponent<CircleCollider2D>();
            }

            return circle != null ? circle.radius * Mathf.Abs(transform.lossyScale.x) : 0f;
        }
    }

    [SerializeField] private GemVisualLibrary visualLibrary;

    private SpriteRenderer spriteRenderer;
    private Collider2D gemCollider;
    private Transform visualTransform;
    private Sprite fallbackSprite;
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
        if (originalScale.sqrMagnitude <= 0.0001f)
        {
            originalScale = new Vector3(RestScale, RestScale, 1f);
        }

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
        if (gemCollider == null)
        {
            gemCollider = GetComponent<Collider2D>();
        }

        if (visualTransform == null)
        {
            visualTransform = transform.Find(VisualChildName);
        }

        if (spriteRenderer == null)
        {
            if (visualTransform != null)
            {
                spriteRenderer = visualTransform.GetComponent<SpriteRenderer>();
            }

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        if (fallbackSprite == null && spriteRenderer != null)
        {
            fallbackSprite = spriteRenderer.sprite;
        }
    }

    private void EnsureArtworkVisual()
    {
        if (!UsesArtworkSprites)
        {
            return;
        }

        CacheComponents();
        if (visualTransform == null)
        {
            GameObject visualObject = new GameObject(VisualChildName);
            visualTransform = visualObject.transform;
            visualTransform.SetParent(transform, false);
            visualTransform.localPosition = Vector3.zero;
            visualTransform.localRotation = Quaternion.identity;
            visualTransform.localScale = Vector3.one;
        }

        SpriteRenderer childRenderer = visualTransform.GetComponent<SpriteRenderer>();
        if (childRenderer == null)
        {
            childRenderer = visualTransform.gameObject.AddComponent<SpriteRenderer>();
        }

        SpriteRenderer rootRenderer = GetComponent<SpriteRenderer>();
        if (rootRenderer != null && rootRenderer != childRenderer)
        {
            if (childRenderer.sprite == null)
            {
                childRenderer.sprite = rootRenderer.sprite;
            }

            childRenderer.color = rootRenderer.color;
            childRenderer.sortingLayerID = rootRenderer.sortingLayerID;
            childRenderer.sortingOrder = rootRenderer.sortingOrder;
            childRenderer.sharedMaterial = rootRenderer.sharedMaterial;
            childRenderer.maskInteraction = rootRenderer.maskInteraction;
            rootRenderer.enabled = false;
        }

        spriteRenderer = childRenderer;
        if (fallbackSprite == null && spriteRenderer != null)
        {
            fallbackSprite = spriteRenderer.sprite;
        }
    }

    public void BindVisualLibrary(GemVisualLibrary library)
    {
        visualLibrary = library;
        ApplyVisualState();
    }

    private bool UsesArtworkSprites => visualLibrary != null && visualLibrary.HasCompleteMapping;

    private void ApplyVisualState()
    {
        EnsureArtworkVisual();
        ApplySprite();
        ApplyScale();
        ApplyRestColor();
        ApplySpecialMarker();
    }

    private void ApplySprite()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (UsesArtworkSprites)
        {
            Sprite artwork = visualLibrary.GetSprite(Type, Special);
            if (artwork != null)
            {
                spriteRenderer.sprite = artwork;
                return;
            }
        }

        if (fallbackSprite != null)
        {
            spriteRenderer.sprite = fallbackSprite;
        }
    }

    private void ApplyScale()
    {
        Vector3 rootScale = GetRootRestScale();
        if (isSelected)
        {
            rootScale *= SelectedScale / RestScale;
        }
        else if (hintActive)
        {
            rootScale *= 1.12f;
        }

        transform.localScale = rootScale;
        ApplyArtworkVisualScale();
    }

    private Vector3 GetRootRestScale()
    {
        if (UsesArtworkSprites)
        {
            return new Vector3(RestScale, RestScale, 1f);
        }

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

    private void ApplyArtworkVisualScale()
    {
        if (!UsesArtworkSprites || visualTransform == null || spriteRenderer == null || spriteRenderer.sprite == null)
        {
            return;
        }

        float artworkScale = visualLibrary.GetUniformScale(Type, Special, spriteRenderer.sprite);
        float childScale = artworkScale / RestScale;
        visualTransform.localScale = new Vector3(childScale, childScale, 1f);
    }

    private void ApplyRestColor()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (UsesArtworkSprites)
        {
            spriteRenderer.color = Color.white;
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
        if (UsesArtworkSprites)
        {
            transform.localRotation = Quaternion.identity;
            return;
        }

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

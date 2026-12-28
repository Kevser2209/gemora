using UnityEngine;
using System.Collections;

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

    public GemType Type { get; private set; }
    public int X { get; private set; }
    public int Y { get; private set; }

    private SpriteRenderer spriteRenderer;

    public void Initialize(int x, int y, GemType type)
    {
        X = x;
        Y = y;
        Type = type;

        spriteRenderer = GetComponent<SpriteRenderer>();

        UpdateColor();
    }

    private void UpdateColor()
    {
        switch (Type)
        {
            case GemType.Red:
                spriteRenderer.color = new Color32(231, 76, 85, 255);
                break;

            case GemType.Blue:
                spriteRenderer.color = new Color32(56, 155, 235, 255);
                break;

            case GemType.Green:
                spriteRenderer.color = new Color32(67, 199, 121, 255);
                break;

            case GemType.Yellow:
                spriteRenderer.color = new Color32(243, 202, 67, 255);
                break;

            case GemType.Purple:
                spriteRenderer.color = new Color32(163, 106, 232, 255);
                break;

            case GemType.Orange:
                spriteRenderer.color = new Color32(243, 148, 66, 255);
                break;
        }
    }
  private bool isSelected = false;

private void OnMouseDown()
{
    BoardManager boardManager = GetComponentInParent<BoardManager>();

    if (boardManager != null)
    {
        boardManager.SelectGem(this);
    }

    Debug.Log($"Selected Gem: {Type} at ({X}, {Y})");
}

public void SetSelected(bool selected)

{
    isSelected = selected;

    transform.localScale = selected
        ? new Vector3(0.52f, 0.52f, 1f)
        : new Vector3(0.45f, 0.45f, 1f);
}
public void SetPosition(int x, int y)
{
    X = x;
    Y = y;
}
public IEnumerator MoveTo(Vector3 targetPosition, float duration)
{
    Vector3 startPosition = transform.position;
    float elapsedTime = 0f;

    while (elapsedTime < duration)
    {
        elapsedTime += Time.deltaTime;

        float t = Mathf.Clamp01(elapsedTime / duration);
        t = Mathf.SmoothStep(0f, 1f, t);

        transform.position = Vector3.Lerp(
            startPosition,
            targetPosition,
            t
        );

        yield return null;
    }

    transform.position = targetPosition;
}

public IEnumerator PopAnimation()
{
    Vector3 originalScale = transform.localScale;
    Vector3 expandedScale = originalScale * 1.2f;

    Color originalColor = spriteRenderer.color;

    float elapsedTime = 0f;
    float duration = 0.08f;

    // Grow
    while (elapsedTime < duration)
    {
        elapsedTime += Time.deltaTime;

        transform.localScale = Vector3.Lerp(
            originalScale,
            expandedScale,
            Mathf.Clamp01(elapsedTime / duration)
        );

        yield return null;
    }

    // Shrink and fade
    elapsedTime = 0f;
    duration = 0.15f;

    while (elapsedTime < duration)
    {
        elapsedTime += Time.deltaTime;

        float t = Mathf.Clamp01(elapsedTime / duration);

        transform.localScale = Vector3.Lerp(
            expandedScale,
            Vector3.zero,
            t
        );

        spriteRenderer.color = new Color(
            originalColor.r,
            originalColor.g,
            originalColor.b,
            1f - t
        );

        yield return null;
    }

    transform.localScale = Vector3.zero;
}

}
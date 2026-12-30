using UnityEngine;

[DisallowMultipleComponent]
public sealed class MenuLogoAnimator : MonoBehaviour
{
    [SerializeField] private float duration = 0.55f;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private float elapsed;
    private bool playing;

    private void OnEnable()
    {
        if (!playing)
        {
            ShowSettled();
        }
    }

    private void OnDisable()
    {
        ShowSettled();
    }

    public void Play()
    {
        Cache();
        if (!Application.isPlaying)
        {
            ShowSettled();
            return;
        }

        elapsed = 0f;
        playing = true;
        Apply(0f);
    }

    public void ShowSettled()
    {
        Cache();
        playing = false;
        Apply(1f);
    }

    private void Update()
    {
        if (!playing)
        {
            return;
        }

        elapsed += Time.unscaledDeltaTime;
        float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
        float eased = 1f - Mathf.Pow(1f - t, 3f);
        Apply(eased);
        if (t >= 1f)
        {
            ShowSettled();
        }
    }

    private void Cache()
    {
        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        canvasGroup.blocksRaycasts = false;
    }

    private void Apply(float t)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = t;
        }

        if (rectTransform != null)
        {
            float scale = Mathf.Lerp(0.92f, 1f, t);
            rectTransform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}

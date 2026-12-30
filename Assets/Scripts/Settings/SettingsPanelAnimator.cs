using UnityEngine;

[DisallowMultipleComponent]
public sealed class SettingsPanelAnimator : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private RectTransform card;
    private float elapsed;
    private float duration;
    private bool playing;
    private bool opening;
    private bool closing;

    public bool IsPlaying => playing;
    public bool IsOpenSettled => !playing && !closing && canvasGroup != null && canvasGroup.alpha >= 0.999f;
    public bool IsClosedSettled => !playing && (canvasGroup == null || canvasGroup.alpha <= 0.001f);

    public void Bind(CanvasGroup group, RectTransform cardRect)
    {
        canvasGroup = group;
        card = cardRect;
    }

    public void PlayOpen()
    {
        Cache();
        if (!Application.isPlaying)
        {
            ShowOpen();
            return;
        }

        opening = true;
        closing = false;
        playing = true;
        elapsed = 0f;
        duration = SettingsLayout.OpenDuration;
        Apply(0f);
    }

    public void PlayClose(System.Action onCompleted)
    {
        Cache();
        completed = onCompleted;
        if (!Application.isPlaying)
        {
            ShowClosed();
            completed?.Invoke();
            completed = null;
            return;
        }

        opening = false;
        closing = true;
        playing = true;
        elapsed = 0f;
        duration = SettingsLayout.CloseDuration;
    }

    public void ShowOpen()
    {
        Cache();
        playing = false;
        opening = false;
        closing = false;
        Apply(1f);
    }

    public void ShowClosed()
    {
        Cache();
        playing = false;
        opening = false;
        closing = false;
        Apply(0f);
    }

    private System.Action completed;

    private void Update()
    {
        if (!playing)
        {
            return;
        }

        elapsed += Time.unscaledDeltaTime;
        float t = duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);
        float eased = 1f - Mathf.Pow(1f - t, 3f);
        Apply(opening ? eased : 1f - eased);
        if (t < 1f)
        {
            return;
        }

        playing = false;
        if (closing)
        {
            ShowClosed();
            System.Action callback = completed;
            completed = null;
            callback?.Invoke();
        }
        else
        {
            ShowOpen();
        }
    }

    private void Cache()
    {
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
    }

    private void Apply(float t)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = t;
            canvasGroup.interactable = t > 0.99f;
            canvasGroup.blocksRaycasts = t > 0.01f;
        }

        if (card != null)
        {
            float scale = Mathf.Lerp(0.94f, 1f, t);
            card.localScale = new Vector3(scale, scale, 1f);
        }
    }
}

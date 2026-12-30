using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class MenuParticleField : MonoBehaviour
{
    private const int ParticleCount = 14;
    private readonly RectTransform[] particles = new RectTransform[ParticleCount];
    private readonly float[] speeds = new float[ParticleCount];
    private readonly float[] phases = new float[ParticleCount];
    private RectTransform root;
    private bool built;

    public void EnsureBuilt()
    {
        if (built && particles[0] != null)
        {
            return;
        }

        root = GetComponent<RectTransform>();
        Sprite sprite = HudFactory.GetRoundedSprite();
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            MenuUiFactory.DestroyObject(transform.GetChild(i).gameObject);
        }

        for (int i = 0; i < ParticleCount; i++)
        {
            GameObject particleObject = new GameObject("Mote" + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            RectTransform rect = particleObject.GetComponent<RectTransform>();
            rect.SetParent(transform, false);
            rect.sizeDelta = new Vector2(8f + (i % 4) * 3f, 8f + (i % 4) * 3f);
            Image image = particleObject.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.color = i % 2 == 0
                ? new Color(0.93f, 0.82f, 0.48f, 0.28f)
                : new Color(0.72f, 0.52f, 0.95f, 0.22f);
            particles[i] = rect;
            speeds[i] = 12f + (i * 3.7f) % 18f;
            phases[i] = i * 0.73f;
            Place(i, 0f);
        }

        built = true;
    }

    private void Update()
    {
        if (!built)
        {
            return;
        }

        float time = Time.unscaledTime;
        for (int i = 0; i < ParticleCount; i++)
        {
            Place(i, time);
        }
    }

    private void Place(int index, float time)
    {
        if (particles[index] == null || root == null)
        {
            return;
        }

        Vector2 size = root.rect.size;
        if (size.x < 1f || size.y < 1f)
        {
            size = MenuLayout.ReferenceResolution;
        }

        float x = Mathf.Repeat(phases[index] * 97f + time * speeds[index] * 0.35f, size.x) - size.x * 0.5f;
        float y = Mathf.Sin(time * 0.35f + phases[index]) * (size.y * 0.38f);
        particles[index].anchoredPosition = new Vector2(x, y);
    }
}

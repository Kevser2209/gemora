using UnityEngine;

[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class BackgroundRenderer : MonoBehaviour
{
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] private Sprite sprite;
    [SerializeField] private Camera targetCamera;

    private SpriteRenderer spriteRenderer;
    private Material unlitMaterial;
    private int lastScreenWidth;
    private int lastScreenHeight;
    private float lastOrthographicSize;
    private float lastAspect;
    private Vector3 lastCameraPosition;

    public Sprite Sprite => sprite;
    public SpriteRenderer SpriteRenderer => spriteRenderer;

    public void BindSprite(Sprite backgroundSprite)
    {
        sprite = backgroundSprite;
        Apply();
    }

    public void BindCamera(Camera camera)
    {
        targetCamera = camera;
        Apply();
    }

    private void Awake()
    {
        Apply();
    }

    private void OnEnable()
    {
        Apply();
    }

    private void LateUpdate()
    {
        Camera camera = ResolveCamera();
        if (camera == null)
        {
            return;
        }

        if (Screen.width == lastScreenWidth &&
            Screen.height == lastScreenHeight &&
            Mathf.Abs(camera.orthographicSize - lastOrthographicSize) <= 0.0001f &&
            Mathf.Abs(camera.aspect - lastAspect) <= 0.0001f &&
            (camera.transform.position - lastCameraPosition).sqrMagnitude <= 0.0000001f)
        {
            return;
        }

        Apply();
    }

    private void OnDestroy()
    {
        ReleaseUnlitMaterial();
    }

    private void OnDisable()
    {
        if (!Application.isPlaying)
        {
            ReleaseUnlitMaterial();
        }
    }

    public void Apply()
    {
        EnsureRenderer();
        StripColliders();

        Camera camera = ResolveCamera();
        if (spriteRenderer == null || sprite == null || camera == null)
        {
            return;
        }

        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(camera.orthographicSize, camera.aspect);
        FitToViewport(viewport, camera.transform.position);

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
        lastOrthographicSize = camera.orthographicSize;
        lastAspect = camera.aspect;
        lastCameraPosition = camera.transform.position;
    }

    public void FitToViewport(Vector2 viewportSize, Vector3 center)
    {
        EnsureRenderer();
        StripColliders();
        if (spriteRenderer == null || sprite == null)
        {
            return;
        }

        spriteRenderer.sprite = sprite;
        spriteRenderer.sortingOrder = BackgroundLayout.SortingOrder;
        spriteRenderer.drawMode = SpriteDrawMode.Simple;
        spriteRenderer.color = Color.white;
        ApplyUnlitMaterial();

        float scale = BackgroundLayout.GetCoverScale(sprite.bounds.size, viewportSize);
        transform.SetPositionAndRotation(new Vector3(center.x, center.y, 0f), Quaternion.identity);
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public int CountColliders()
    {
        return GetComponentsInChildren<Collider2D>(true).Length + GetComponentsInChildren<Collider>(true).Length;
    }

    private void EnsureRenderer()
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

    private void ApplyUnlitMaterial()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (!IsUsableMaterial(unlitMaterial))
        {
            unlitMaterial = CreateUnlitMaterial();
        }

        if (IsUsableMaterial(unlitMaterial))
        {
            spriteRenderer.sharedMaterial = unlitMaterial;
            return;
        }

        spriteRenderer.sharedMaterial = null;
    }

    private static Material CreateUnlitMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null || !shader.isSupported)
        {
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Lit-Default");
        }

        if (shader == null || !shader.isSupported)
        {
            shader = Shader.Find("Sprites/Default");
        }

        if (shader == null || !shader.isSupported)
        {
            return null;
        }

        Material material = new Material(shader)
        {
            name = "EnchantedKingdomBackgroundUnlit",
            hideFlags = HideFlags.HideAndDontSave
        };
        if (material.HasProperty(ColorId))
        {
            material.SetColor(ColorId, Color.white);
        }

        return material;
    }

    private static bool IsUsableMaterial(Material material)
    {
        return material != null && material.shader != null && material.shader.isSupported;
    }

    private void ReleaseUnlitMaterial()
    {
        if (spriteRenderer != null && spriteRenderer.sharedMaterial == unlitMaterial)
        {
            spriteRenderer.sharedMaterial = null;
        }

        if (unlitMaterial == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(unlitMaterial);
        }
        else
        {
            DestroyImmediate(unlitMaterial);
        }

        unlitMaterial = null;
    }

    private Camera ResolveCamera()
    {
        if (targetCamera != null)
        {
            return targetCamera;
        }

        targetCamera = Camera.main;
        return targetCamera;
    }

    private void StripColliders()
    {
        Collider2D[] colliders2D = GetComponentsInChildren<Collider2D>(true);
        for (int i = 0; i < colliders2D.Length; i++)
        {
            DestroyCollider(colliders2D[i]);
        }

        Collider[] colliders = GetComponentsInChildren<Collider>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            DestroyCollider(colliders[i]);
        }
    }

    private static void DestroyCollider(Component collider)
    {
        if (collider == null)
        {
            return;
        }

        if (Application.isPlaying)
        {
            Destroy(collider);
        }
        else
        {
            DestroyImmediate(collider);
        }
    }
}

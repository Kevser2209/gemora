using UnityEngine;

public sealed class VisualEffectsController : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private GameObject gemPopEffectPrefab;
    [SerializeField] private Sprite iceShardSprite;

    [Header("Rendering")]
    [SerializeField] private int sortingOrder = 20;
    [SerializeField] private string sortingLayerName = "Default";

    [Header("Variation")]
    [SerializeField] private float startSize = 0.08f;
    [SerializeField] private float sizeVariation = 0.025f;
    [SerializeField] private float startSpeed = 2f;
    [SerializeField] private float speedVariation = 0.45f;
    [SerializeField] private float startLifetime = 0.4f;
    [SerializeField] private int burstCount = 12;
    [SerializeField] private int poolPrewarmCount = 24;

    [Header("Lifetime Curves")]
    [SerializeField] private AnimationCurve sizeOverLifetime = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.15f);
    [SerializeField] private AnimationCurve alphaOverLifetime = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    private readonly System.Collections.Generic.Stack<PooledParticleEffect> inactive =
        new System.Collections.Generic.Stack<PooledParticleEffect>();
    private readonly System.Collections.Generic.HashSet<PooledParticleEffect> owned =
        new System.Collections.Generic.HashSet<PooledParticleEffect>();
    private readonly System.Collections.Generic.HashSet<PooledParticleEffect> inactiveLookup =
        new System.Collections.Generic.HashSet<PooledParticleEffect>();

    private readonly System.Collections.Generic.Stack<IceShardBurst> inactiveIceShards =
        new System.Collections.Generic.Stack<IceShardBurst>();
    private readonly System.Collections.Generic.List<IceShardBurst> activeIceShards =
        new System.Collections.Generic.List<IceShardBurst>();
    private Transform poolRoot;
    private Transform iceShardRoot;
    private bool poolReady;
    private readonly Gradient fadeGradient = new Gradient();
    private readonly GradientColorKey[] colorKeys = new GradientColorKey[2];
    private readonly GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3];

    public GameObject GemPopEffectPrefab
    {
        get => gemPopEffectPrefab;
        set => gemPopEffectPrefab = value;
    }

    public Sprite IceShardSprite
    {
        get => iceShardSprite;
        set => iceShardSprite = value;
    }

    public int ActiveIceShardCount => activeIceShards.Count;

    public void Initialize(GameObject effectPrefab)
    {
        if (effectPrefab != null)
        {
            gemPopEffectPrefab = effectPrefab;
        }

        EnsurePool();
        RemoveStraySceneEffects();
    }

    public void PlayGemPop(Vector3 worldPosition, Color gemColor)
    {
        if (!EnsurePool())
        {
            return;
        }

        PooledParticleEffect effect = GetEffect();
        effect.transform.SetParent(null, true);
        effect.transform.position = worldPosition;
        effect.transform.rotation = Quaternion.identity;
        effect.PrepareForPlay();
        ConfigureParticleSystem(effect, gemColor);
        effect.ParticleSystem.Play(true);
    }

    public void PlaySpecialActivation(Vector3 worldPosition, SpecialGemType special, Color gemColor)
    {
        Color color = gemColor;
        if (special == SpecialGemType.RoyalOrb)
        {
            color = new Color(1f, 0.92f, 0.45f, 1f);
        }
        else if (special == SpecialGemType.Bomb)
        {
            color = Color.Lerp(gemColor, Color.white, 0.35f);
        }
        else if (SpecialGemRules.IsRocket(special))
        {
            color = Color.Lerp(gemColor, Color.cyan, 0.25f);
        }

        PlayGemPop(worldPosition, color);
        PlayGemPop(worldPosition, Color.white);
    }

    public void BindIceShardSprite(Sprite sprite)
    {
        if (sprite != null)
        {
            iceShardSprite = sprite;
        }
    }

    public void PlayIceHit(Vector3 worldPosition)
    {
        PlayIceShard(worldPosition, false);
    }

    public void PlayIceDestroyed(Vector3 worldPosition)
    {
        PlayIceShard(worldPosition, true);
    }

    public int CountIceShardColliders()
    {
        if (iceShardRoot == null)
        {
            return 0;
        }

        return iceShardRoot.GetComponentsInChildren<Collider2D>(true).Length;
    }

    private bool EnsurePool()
    {
        if (poolReady)
        {
            return true;
        }

        if (gemPopEffectPrefab == null)
        {
            Debug.LogError("VisualEffectsController is missing the GemPopEffect prefab.");
            return false;
        }

        if (poolRoot == null)
        {
            GameObject root = new GameObject("GemPopEffectPool");
            poolRoot = root.transform;
            poolRoot.SetParent(transform, false);
        }

        for (int i = 0; i < poolPrewarmCount; i++)
        {
            ReleaseEffect(CreateEffect());
        }

        poolReady = true;
        return true;
    }

    private PooledParticleEffect CreateEffect()
    {
        GameObject instance = Instantiate(gemPopEffectPrefab, poolRoot);
        instance.name = "GemPopEffect_Pooled";

        PooledParticleEffect effect = instance.GetComponent<PooledParticleEffect>();
        if (effect == null)
        {
            effect = instance.AddComponent<PooledParticleEffect>();
        }

        effect.CacheComponents();
        effect.BindReleaseCallback(ReleaseEffect);
        owned.Add(effect);
        return effect;
    }

    private PooledParticleEffect GetEffect()
    {
        PooledParticleEffect effect = inactive.Count > 0 ? inactive.Pop() : CreateEffect();
        inactiveLookup.Remove(effect);
        effect.gameObject.SetActive(true);
        return effect;
    }

    private void ConfigureParticleSystem(PooledParticleEffect effect, Color gemColor)
    {
        ParticleSystem particleSystem = effect.ParticleSystem;
        ParticleSystemRenderer renderer = effect.ParticleRenderer;
        if (particleSystem == null)
        {
            return;
        }

        effect.BindReleaseCallback(ReleaseEffect);

        ParticleSystem.MainModule main = particleSystem.main;
        main.duration = 0.5f;
        main.loop = false;
        main.playOnAwake = false;
        main.stopAction = ParticleSystemStopAction.Callback;
        main.startLifetime = startLifetime;
        main.startSpeed = new ParticleSystem.MinMaxCurve(
            Mathf.Max(0.1f, startSpeed - speedVariation),
            startSpeed + speedVariation);
        main.startSize = new ParticleSystem.MinMaxCurve(
            Mathf.Max(0.01f, startSize - sizeVariation),
            startSize + sizeVariation);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = gemColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0.15f;
        main.maxParticles = Mathf.Max(burstCount, 16);

        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burstCount) });

        ParticleSystem.ShapeModule shape = particleSystem.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.05f;

        ParticleSystem.SizeOverLifetimeModule sizeModule = particleSystem.sizeOverLifetime;
        sizeModule.enabled = true;
        sizeModule.size = new ParticleSystem.MinMaxCurve(1f, sizeOverLifetime);

        BuildFadeGradient();
        ParticleSystem.ColorOverLifetimeModule colorModule = particleSystem.colorOverLifetime;
        colorModule.enabled = true;
        colorModule.color = fadeGradient;

        ParticleSystem.RotationOverLifetimeModule rotationModule = particleSystem.rotationOverLifetime;
        rotationModule.enabled = true;
        rotationModule.z = new ParticleSystem.MinMaxCurve(-2.4f, 2.4f);

        if (renderer != null)
        {
            renderer.sortingLayerName = sortingLayerName;
            renderer.sortingOrder = sortingOrder;
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.alignment = ParticleSystemRenderSpace.View;
        }
    }

    private void BuildFadeGradient()
    {
        colorKeys[0] = new GradientColorKey(Color.white, 0f);
        colorKeys[1] = new GradientColorKey(Color.white, 1f);
        alphaKeys[0] = new GradientAlphaKey(EvaluateAlpha(0f), 0f);
        alphaKeys[1] = new GradientAlphaKey(EvaluateAlpha(0.45f), 0.45f);
        alphaKeys[2] = new GradientAlphaKey(EvaluateAlpha(1f), 1f);
        fadeGradient.SetKeys(colorKeys, alphaKeys);
    }

    private float EvaluateAlpha(float time)
    {
        if (alphaOverLifetime == null)
        {
            return 1f - time;
        }

        return Mathf.Clamp01(alphaOverLifetime.Evaluate(time));
    }

    private void ReleaseEffect(PooledParticleEffect effect)
    {
        if (effect == null || !owned.Contains(effect) || inactiveLookup.Contains(effect))
        {
            return;
        }

        effect.PrepareForPool();
        effect.gameObject.SetActive(false);
        effect.transform.SetParent(poolRoot, false);
        inactive.Push(effect);
        inactiveLookup.Add(effect);
    }

    private void Update()
    {
        for (int i = activeIceShards.Count - 1; i >= 0; i--)
        {
            IceShardBurst burst = activeIceShards[i];
            if (burst == null || burst.Tick(Time.deltaTime))
            {
                ReleaseIceShard(burst);
                activeIceShards.RemoveAt(i);
            }
        }
    }

    private void PlayIceShard(Vector3 worldPosition, bool destroyed)
    {
        if (iceShardSprite == null)
        {
            return;
        }

        IceShardBurst burst = GetIceShard();
        burst.Play(worldPosition, iceShardSprite, destroyed, sortingLayerName, ObstacleVisualLayout.IceShardSortingOrder);
        activeIceShards.Add(burst);
    }

    private IceShardBurst GetIceShard()
    {
        EnsureIceShardRoot();
        IceShardBurst burst = inactiveIceShards.Count > 0 ? inactiveIceShards.Pop() : CreateIceShard();
        burst.gameObject.SetActive(true);
        return burst;
    }

    private IceShardBurst CreateIceShard()
    {
        EnsureIceShardRoot();
        GameObject shardObject = new GameObject("IceShardBurst");
        shardObject.transform.SetParent(iceShardRoot, false);
        IceShardBurst burst = shardObject.AddComponent<IceShardBurst>();
        burst.Cache();
        return burst;
    }

    private void ReleaseIceShard(IceShardBurst burst)
    {
        if (burst == null)
        {
            return;
        }

        burst.Stop();
        burst.gameObject.SetActive(false);
        burst.transform.SetParent(iceShardRoot, false);
        inactiveIceShards.Push(burst);
    }

    private void EnsureIceShardRoot()
    {
        if (iceShardRoot != null)
        {
            return;
        }

        Transform existing = transform.Find(ObstacleVisualLayout.IceShardRootName);
        if (existing != null)
        {
            iceShardRoot = existing;
            return;
        }

        GameObject root = new GameObject(ObstacleVisualLayout.IceShardRootName);
        iceShardRoot = root.transform;
        iceShardRoot.SetParent(transform, false);
    }

    private void RemoveStraySceneEffects()
    {
        ParticleSystem[] systems = FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude);
        for (int i = 0; i < systems.Length; i++)
        {
            ParticleSystem system = systems[i];
            if (system == null)
            {
                continue;
            }

            GameObject candidate = system.gameObject;
            if (!candidate.name.StartsWith("GemPopEffect"))
            {
                continue;
            }

            PooledParticleEffect pooled = candidate.GetComponent<PooledParticleEffect>();
            if (pooled != null && owned.Contains(pooled))
            {
                continue;
            }

            Destroy(candidate);
        }
    }
}

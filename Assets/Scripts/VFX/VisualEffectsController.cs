using System.Collections.Generic;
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
    [SerializeField] private int burstCount = VfxLayout.GemPopBurstCount;
    [SerializeField] private int poolPrewarmCount = 24;

    [Header("Lifetime Curves")]
    [SerializeField] private AnimationCurve sizeOverLifetime = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.15f);
    [SerializeField] private AnimationCurve alphaOverLifetime = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

    private readonly Stack<PooledParticleEffect> inactive = new Stack<PooledParticleEffect>();
    private readonly HashSet<PooledParticleEffect> owned = new HashSet<PooledParticleEffect>();
    private readonly HashSet<PooledParticleEffect> inactiveLookup = new HashSet<PooledParticleEffect>();
    private readonly List<PooledParticleEffect> activeEffects = new List<PooledParticleEffect>(32);

    private readonly Stack<IceShardBurst> inactiveIceShards = new Stack<IceShardBurst>();
    private readonly List<IceShardBurst> activeIceShards = new List<IceShardBurst>();
    private readonly HashSet<IceShardBurst> inactiveIceLookup = new HashSet<IceShardBurst>();

    private readonly Stack<PooledSpriteBurst> inactiveBursts = new Stack<PooledSpriteBurst>();
    private readonly List<PooledSpriteBurst> activeBursts = new List<PooledSpriteBurst>(16);
    private readonly HashSet<PooledSpriteBurst> inactiveBurstLookup = new HashSet<PooledSpriteBurst>();

    private readonly Stack<PooledCascadeBanner> inactiveBanners = new Stack<PooledCascadeBanner>();
    private readonly List<PooledCascadeBanner> activeBanners = new List<PooledCascadeBanner>(4);
    private readonly HashSet<PooledCascadeBanner> inactiveBannerLookup = new HashSet<PooledCascadeBanner>();

    private readonly Gradient fadeGradient = new Gradient();
    private readonly GradientColorKey[] colorKeys = new GradientColorKey[2];
    private readonly GradientAlphaKey[] alphaKeys = new GradientAlphaKey[3];
    private readonly ParticleSystem.Burst[] burstBuffer = new ParticleSystem.Burst[1];
    private readonly List<Vector3> beamTargets = new List<Vector3>(VfxLayout.MaxOrbBeams);

    private Transform poolRoot;
    private Transform iceShardRoot;
    private Transform spriteBurstRoot;
    private Transform cascadeBannerRoot;
    private bool poolReady;
    private bool spritePoolReady;
    private bool bannerPoolReady;
    private int activeGemPopCount;
    private string lastCascadeLabel = string.Empty;
    private float boardCellSize = 0.6f;
    private int boardWidth = 8;
    private int boardHeight = 8;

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
    public int ActivePooledEffectCount => activeEffects.Count;
    public int ActiveSpriteBurstCount => activeBursts.Count;
    public int ActiveCascadeBannerCount => activeBanners.Count;
    public int GemPopBurstLimit => Mathf.Min(burstCount, VfxLayout.GemPopBurstCount);
    public string LastCascadeLabel => lastCascadeLabel;
    public int OwnedParticleEffectCount => owned.Count;

    public void Initialize(GameObject effectPrefab)
    {
        if (effectPrefab != null)
        {
            gemPopEffectPrefab = effectPrefab;
        }

        EnsurePool();
        EnsureSpritePool();
        EnsureBannerPool();
        RemoveStraySceneEffects();
    }

    public void BindBoardMetrics(int width, int height, float cellSize)
    {
        boardWidth = Mathf.Max(1, width);
        boardHeight = Mathf.Max(1, height);
        boardCellSize = Mathf.Max(0.1f, cellSize);
    }

    public void PlayGemPop(Vector3 worldPosition, Color gemColor)
    {
        PlayConfiguredPop(worldPosition, gemColor, GemPopBurstLimit, startSpeed, startSize, startLifetime, 0.15f);
    }

    public void PlaySpecialActivation(Vector3 worldPosition, SpecialGemType special, Color gemColor)
    {
        Color color = gemColor;
        if (special == SpecialGemType.RoyalOrb)
        {
            color = VfxLayout.OrbGold;
        }
        else if (special == SpecialGemType.Bomb)
        {
            color = Color.Lerp(gemColor, VfxLayout.BombPurple, 0.55f);
        }
        else if (SpecialGemRules.IsRocket(special))
        {
            color = Color.Lerp(gemColor, VfxLayout.RocketCyan, 0.35f);
        }

        PlayGemPop(worldPosition, color);
        PlayGemPop(worldPosition, Color.white);

        if (SpecialGemRules.IsRocket(special))
        {
            PlayRocketTrail(worldPosition, special, color);
        }
        else if (special == SpecialGemType.Bomb)
        {
            PlayBombExplosion(worldPosition);
        }
        else if (special == SpecialGemType.RoyalOrb)
        {
            PlayRoyalOrbBurst(worldPosition);
        }
    }

    public void PlayRocketTrail(Vector3 worldPosition, SpecialGemType special, Color gemColor)
    {
        bool horizontal = special != SpecialGemType.RocketVertical;
        float rotation = horizontal ? 90f : 0f;
        Color color = Color.Lerp(gemColor, VfxLayout.RocketCyan, 0.4f);
        color.a = 0.9f;
        PlaySpriteBurst(worldPosition, VfxSpriteFactory.GetBeamSprite(), color, PooledSpriteBurst.BurstKind.Trail, rotation);

        float extent = boardCellSize * (horizontal ? boardWidth : boardHeight) * 0.42f;
        Vector3 offset = horizontal ? new Vector3(extent, 0f, 0f) : new Vector3(0f, extent, 0f);
        PlayConfiguredPop(
            worldPosition + offset * 0.35f,
            color,
            VfxLayout.RocketTrailBurstCount,
            2.6f,
            0.07f,
            0.28f,
            0.02f,
            horizontal ? new Vector3(1.8f, 0.25f, 0.1f) : new Vector3(0.25f, 1.8f, 0.1f));
        PlayConfiguredPop(
            worldPosition - offset * 0.35f,
            Color.white,
            VfxLayout.RocketTrailBurstCount,
            2.4f,
            0.06f,
            0.26f,
            0.02f,
            horizontal ? new Vector3(1.8f, 0.25f, 0.1f) : new Vector3(0.25f, 1.8f, 0.1f));
    }

    public void PlayBombExplosion(Vector3 worldPosition)
    {
        PlayConfiguredPop(
            worldPosition,
            VfxLayout.BombPurple,
            VfxLayout.BombBurstCount,
            2.8f,
            0.1f,
            0.36f,
            0.05f);
        PlaySpriteBurst(
            worldPosition,
            VfxSpriteFactory.GetRingSprite(),
            new Color(VfxLayout.BombPurple.r, VfxLayout.BombPurple.g, VfxLayout.BombPurple.b, 0.78f),
            PooledSpriteBurst.BurstKind.Shockwave);
        PlaySpriteBurst(
            worldPosition,
            VfxSpriteFactory.GetGlowSprite(),
            new Color(0.86f, 0.62f, 1f, 0.45f),
            PooledSpriteBurst.BurstKind.Sparkle);
    }

    public void PlayRoyalOrbBurst(Vector3 worldPosition)
    {
        PlayConfiguredPop(
            worldPosition,
            VfxLayout.OrbGold,
            VfxLayout.OrbBurstCount,
            2.2f,
            0.09f,
            0.34f,
            0.04f);
        PlaySpriteBurst(
            worldPosition,
            VfxSpriteFactory.GetGlowSprite(),
            new Color(1f, 0.94f, 0.55f, 0.55f),
            PooledSpriteBurst.BurstKind.Sparkle);
    }

    public void PlayRoyalOrbBeams(Vector3 origin, IList<Vector3> targets)
    {
        if (targets == null)
        {
            return;
        }

        int count = Mathf.Min(targets.Count, VfxLayout.MaxOrbBeams);
        for (int i = 0; i < count; i++)
        {
            Vector3 target = targets[i];
            Vector3 delta = target - origin;
            if (delta.sqrMagnitude < 0.0001f)
            {
                continue;
            }

            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg - 90f;
            Color color = Color.HSVToRGB((i * 0.13f) % 1f, 0.45f, 1f);
            color.a = 0.82f;
            PlaySpriteBurst(origin, VfxSpriteFactory.GetBeamSprite(), color, PooledSpriteBurst.BurstKind.Beam, angle, target);
        }
    }

    public void PlayCombination(Vector3 worldPosition, SpecialGemType first, SpecialGemType second)
    {
        Color color = VfxLayout.OrbGold;
        if (first == SpecialGemType.Bomb || second == SpecialGemType.Bomb)
        {
            color = VfxLayout.BombPurple;
            PlayBombExplosion(worldPosition);
        }

        if (SpecialGemRules.IsRocket(first) || SpecialGemRules.IsRocket(second))
        {
            PlayRocketTrail(worldPosition, SpecialGemRules.IsRocket(first) ? first : second, color);
            SpecialGemType other = SpecialGemRules.IsRocket(first) ? second : first;
            if (SpecialGemRules.IsRocket(other) && other != (SpecialGemRules.IsRocket(first) ? first : second))
            {
                PlayRocketTrail(worldPosition, other, color);
            }
            else if (SpecialGemRules.IsRocket(first) && SpecialGemRules.IsRocket(second) && first == second)
            {
                PlayRocketTrail(
                    worldPosition,
                    first == SpecialGemType.RocketHorizontal ? SpecialGemType.RocketVertical : SpecialGemType.RocketHorizontal,
                    color);
            }
        }

        if (first == SpecialGemType.RoyalOrb || second == SpecialGemType.RoyalOrb)
        {
            PlayRoyalOrbBurst(worldPosition);
        }

        PlayConfiguredPop(
            worldPosition,
            Color.Lerp(color, Color.white, 0.35f),
            VfxLayout.CombinationBurstCount,
            3f,
            0.1f,
            0.32f,
            0.03f);
        PlaySpriteBurst(
            worldPosition,
            VfxSpriteFactory.GetRingSprite(),
            new Color(color.r, color.g, color.b, 0.7f),
            PooledSpriteBurst.BurstKind.Shockwave);
    }

    public void PlayCascadeFeedback(Vector3 worldPosition, int cascadeIndex)
    {
        string label = ComboFeedback.GetLabel(cascadeIndex);
        lastCascadeLabel = label;
        if (string.IsNullOrEmpty(label))
        {
            return;
        }

        EnsureBannerPool();
        PooledCascadeBanner banner = GetBanner();
        Color color = cascadeIndex >= 4 ? VfxLayout.VictoryGold : Color.white;
        banner.Play(worldPosition, label, color, sortingLayerName, VfxLayout.CascadeBannerSortingOrder);
        activeBanners.Add(banner);
    }

    public void PlayVictoryCelebration()
    {
        Camera camera = Camera.main;
        Vector3 origin = camera != null
            ? camera.transform.position + new Vector3(0f, camera.orthographicSize * 0.72f, 10f)
            : new Vector3(0f, 3.2f, 0f);
        origin.z = 0f;

        PlayConfiguredPop(
            origin,
            VfxLayout.VictoryGold,
            VfxLayout.ConfettiBurstCount,
            1.6f,
            0.09f,
            0.85f,
            0.55f,
            new Vector3(2.4f, 0.4f, 0.1f),
            VfxLayout.ConfettiSortingOrder);
        PlayConfiguredPop(
            origin + new Vector3(-0.8f, -0.2f, 0f),
            Color.Lerp(VfxLayout.VictoryGold, Color.white, 0.35f),
            VfxLayout.ConfettiBurstCount / 2,
            1.4f,
            0.07f,
            0.8f,
            0.5f,
            new Vector3(1.8f, 0.3f, 0.1f),
            VfxLayout.ConfettiSortingOrder);
    }

    public void PlayStarSparkle(Vector3 worldPosition)
    {
        PlaySpriteBurst(
            worldPosition,
            VfxSpriteFactory.GetSparkleSprite(),
            new Color(1f, 0.92f, 0.45f, 0.95f),
            PooledSpriteBurst.BurstKind.Sparkle);
        PlayConfiguredPop(
            worldPosition,
            VfxLayout.VictoryGold,
            VfxLayout.StarSparkleBurstCount,
            1.3f,
            0.06f,
            0.28f,
            0.02f);
    }

    public void PlayDefeatTransition()
    {
        Camera camera = Camera.main;
        Vector3 origin = camera != null
            ? new Vector3(camera.transform.position.x, camera.transform.position.y, 0f)
            : Vector3.zero;
        PlaySpriteBurst(
            origin,
            VfxSpriteFactory.GetGlowSprite(),
            new Color(0.18f, 0.08f, 0.16f, 0.28f),
            PooledSpriteBurst.BurstKind.Shockwave);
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

    public void ClearActiveEffects()
    {
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            ReleaseEffect(activeEffects[i]);
        }

        activeEffects.Clear();
        activeGemPopCount = 0;

        for (int i = activeIceShards.Count - 1; i >= 0; i--)
        {
            ReleaseIceShard(activeIceShards[i]);
        }

        activeIceShards.Clear();

        for (int i = activeBursts.Count - 1; i >= 0; i--)
        {
            ReleaseSpriteBurst(activeBursts[i]);
        }

        activeBursts.Clear();

        for (int i = activeBanners.Count - 1; i >= 0; i--)
        {
            ReleaseBanner(activeBanners[i]);
        }

        activeBanners.Clear();
        lastCascadeLabel = string.Empty;
        beamTargets.Clear();
    }

    public int CountIceShardColliders()
    {
        return CountColliders(iceShardRoot);
    }

    public int CountEffectColliders()
    {
        return CountColliders(poolRoot) +
               CountColliders(iceShardRoot) +
               CountColliders(spriteBurstRoot) +
               CountColliders(cascadeBannerRoot);
    }

    public List<Vector3> BeamTargetBuffer => beamTargets;

    private void PlayConfiguredPop(
        Vector3 worldPosition,
        Color gemColor,
        int particles,
        float speed,
        float size,
        float lifetime,
        float gravity,
        Vector3? shapeScale = null,
        int? overrideSorting = null)
    {
        if (!EnsurePool())
        {
            return;
        }

        if (activeGemPopCount >= VfxLayout.MaxActiveGemPops)
        {
            return;
        }

        PooledParticleEffect effect = GetEffect();
        effect.transform.SetParent(poolRoot, true);
        effect.transform.position = worldPosition;
        effect.transform.rotation = Quaternion.identity;
        effect.PrepareForPlay();
        ConfigureParticleSystem(effect, gemColor, particles, speed, size, lifetime, gravity, shapeScale, overrideSorting);
        effect.ParticleSystem.Play(true);
        activeEffects.Add(effect);
        activeGemPopCount++;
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

    private void ConfigureParticleSystem(
        PooledParticleEffect effect,
        Color gemColor,
        int particles,
        float speed,
        float size,
        float lifetime,
        float gravity,
        Vector3? shapeScale,
        int? overrideSorting)
    {
        ParticleSystem particleSystem = effect.ParticleSystem;
        ParticleSystemRenderer renderer = effect.ParticleRenderer;
        if (particleSystem == null)
        {
            return;
        }

        effect.BindReleaseCallback(ReleaseEffect);

        int cappedParticles = Mathf.Clamp(particles, 1, VfxLayout.ConfettiBurstCount);
        ParticleSystem.MainModule main = particleSystem.main;
        main.duration = Mathf.Max(0.2f, lifetime + 0.1f);
        main.loop = false;
        main.playOnAwake = false;
        main.stopAction = ParticleSystemStopAction.Callback;
        main.startLifetime = lifetime;
        main.startSpeed = new ParticleSystem.MinMaxCurve(
            Mathf.Max(0.1f, speed - speedVariation),
            speed + speedVariation);
        main.startSize = new ParticleSystem.MinMaxCurve(
            Mathf.Max(0.01f, size - sizeVariation),
            size + sizeVariation);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = gemColor;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = gravity;
        main.maxParticles = Mathf.Max(cappedParticles, VfxLayout.GemPopMaxParticles);

        ParticleSystem.EmissionModule emission = particleSystem.emission;
        emission.rateOverTime = 0f;
        burstBuffer[0] = new ParticleSystem.Burst(0f, (short)cappedParticles);
        emission.SetBursts(burstBuffer);

        ParticleSystem.ShapeModule shape = particleSystem.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.05f;
        shape.scale = shapeScale ?? Vector3.one;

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
            renderer.sortingOrder = overrideSorting ?? sortingOrder;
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
        activeEffects.Remove(effect);
        if (activeGemPopCount > 0)
        {
            activeGemPopCount--;
        }
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        for (int i = activeIceShards.Count - 1; i >= 0; i--)
        {
            IceShardBurst burst = activeIceShards[i];
            if (burst == null || burst.Tick(deltaTime))
            {
                ReleaseIceShard(burst);
                activeIceShards.RemoveAt(i);
            }
        }

        for (int i = activeBursts.Count - 1; i >= 0; i--)
        {
            PooledSpriteBurst burst = activeBursts[i];
            if (burst == null || burst.Tick(deltaTime))
            {
                ReleaseSpriteBurst(burst);
                activeBursts.RemoveAt(i);
            }
        }

        for (int i = activeBanners.Count - 1; i >= 0; i--)
        {
            PooledCascadeBanner banner = activeBanners[i];
            if (banner == null || banner.Tick(deltaTime))
            {
                ReleaseBanner(banner);
                activeBanners.RemoveAt(i);
            }
        }
    }

    private void OnDisable()
    {
        ClearActiveEffects();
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
        inactiveIceLookup.Remove(burst);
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
        if (burst == null || inactiveIceLookup.Contains(burst))
        {
            return;
        }

        burst.Stop();
        burst.gameObject.SetActive(false);
        burst.transform.SetParent(iceShardRoot, false);
        inactiveIceShards.Push(burst);
        inactiveIceLookup.Add(burst);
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

    private void PlaySpriteBurst(
        Vector3 worldPosition,
        Sprite sprite,
        Color color,
        PooledSpriteBurst.BurstKind kind,
        float rotationZ = 0f,
        Vector3? target = null)
    {
        EnsureSpritePool();
        PooledSpriteBurst burst = GetSpriteBurst();
        burst.Play(worldPosition, sprite, color, kind, sortingLayerName, VfxLayout.SpriteBurstSortingOrder, target, rotationZ);
        activeBursts.Add(burst);
    }

    private bool EnsureSpritePool()
    {
        if (spritePoolReady)
        {
            return true;
        }

        EnsureSpriteBurstRoot();
        for (int i = 0; i < VfxLayout.SpriteBurstPrewarm; i++)
        {
            ReleaseSpriteBurst(CreateSpriteBurst());
        }

        spritePoolReady = true;
        return true;
    }

    private PooledSpriteBurst GetSpriteBurst()
    {
        EnsureSpriteBurstRoot();
        PooledSpriteBurst burst = inactiveBursts.Count > 0 ? inactiveBursts.Pop() : CreateSpriteBurst();
        inactiveBurstLookup.Remove(burst);
        burst.gameObject.SetActive(true);
        return burst;
    }

    private PooledSpriteBurst CreateSpriteBurst()
    {
        EnsureSpriteBurstRoot();
        GameObject burstObject = new GameObject("SpriteBurst");
        burstObject.transform.SetParent(spriteBurstRoot, false);
        PooledSpriteBurst burst = burstObject.AddComponent<PooledSpriteBurst>();
        burst.Cache();
        return burst;
    }

    private void ReleaseSpriteBurst(PooledSpriteBurst burst)
    {
        if (burst == null || inactiveBurstLookup.Contains(burst))
        {
            return;
        }

        burst.Stop();
        burst.gameObject.SetActive(false);
        burst.transform.SetParent(spriteBurstRoot, false);
        inactiveBursts.Push(burst);
        inactiveBurstLookup.Add(burst);
    }

    private void EnsureSpriteBurstRoot()
    {
        if (spriteBurstRoot != null)
        {
            return;
        }

        Transform existing = transform.Find(VfxLayout.SpriteBurstRootName);
        if (existing != null)
        {
            spriteBurstRoot = existing;
            return;
        }

        GameObject root = new GameObject(VfxLayout.SpriteBurstRootName);
        spriteBurstRoot = root.transform;
        spriteBurstRoot.SetParent(transform, false);
    }

    private bool EnsureBannerPool()
    {
        if (bannerPoolReady)
        {
            return true;
        }

        EnsureCascadeBannerRoot();
        for (int i = 0; i < VfxLayout.CascadeBannerPrewarm; i++)
        {
            ReleaseBanner(CreateBanner());
        }

        bannerPoolReady = true;
        return true;
    }

    private PooledCascadeBanner GetBanner()
    {
        EnsureCascadeBannerRoot();
        PooledCascadeBanner banner = inactiveBanners.Count > 0 ? inactiveBanners.Pop() : CreateBanner();
        inactiveBannerLookup.Remove(banner);
        banner.gameObject.SetActive(true);
        return banner;
    }

    private PooledCascadeBanner CreateBanner()
    {
        EnsureCascadeBannerRoot();
        GameObject bannerObject = new GameObject("CascadeBanner");
        bannerObject.transform.SetParent(cascadeBannerRoot, false);
        PooledCascadeBanner banner = bannerObject.AddComponent<PooledCascadeBanner>();
        banner.Cache();
        return banner;
    }

    private void ReleaseBanner(PooledCascadeBanner banner)
    {
        if (banner == null || inactiveBannerLookup.Contains(banner))
        {
            return;
        }

        banner.Stop();
        banner.gameObject.SetActive(false);
        banner.transform.SetParent(cascadeBannerRoot, false);
        inactiveBanners.Push(banner);
        inactiveBannerLookup.Add(banner);
    }

    private void EnsureCascadeBannerRoot()
    {
        if (cascadeBannerRoot != null)
        {
            return;
        }

        Transform existing = transform.Find(VfxLayout.CascadeBannerRootName);
        if (existing != null)
        {
            cascadeBannerRoot = existing;
            return;
        }

        GameObject root = new GameObject(VfxLayout.CascadeBannerRootName);
        cascadeBannerRoot = root.transform;
        cascadeBannerRoot.SetParent(transform, false);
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

    private static int CountColliders(Transform root)
    {
        if (root == null)
        {
            return 0;
        }

        return root.GetComponentsInChildren<Collider2D>(true).Length +
               root.GetComponentsInChildren<Collider>(true).Length;
    }
}

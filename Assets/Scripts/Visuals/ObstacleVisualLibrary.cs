using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ObstacleVisualLibrary", menuName = "Gemora/Obstacle Visual Library")]
public class ObstacleVisualLibrary : ScriptableObject
{
    [Serializable]
    public struct IceVisual
    {
        public Sprite sprite;
        [Range(0.01f, 1f)] public float contentWidthFraction;
        [Range(0.01f, 1f)] public float contentHeightFraction;

        public float ResolvedWidthFraction => contentWidthFraction > 0f ? contentWidthFraction : 1f;
        public float ResolvedHeightFraction => contentHeightFraction > 0f ? contentHeightFraction : 1f;
    }

    [SerializeField] private IceVisual iceLevel1;
    [SerializeField] private IceVisual iceLevel2;
    [SerializeField] private IceVisual iceLevel3;
    [SerializeField] private Sprite iceShard;

    public Sprite IceLevel1 => iceLevel1.sprite;
    public Sprite IceLevel2 => iceLevel2.sprite;
    public Sprite IceLevel3 => iceLevel3.sprite;
    public Sprite IceShard => iceShard;

    public bool HasIceSprites => iceLevel1.sprite != null && iceLevel2.sprite != null && iceLevel3.sprite != null;
    public bool HasIceShard => iceShard != null;
    public bool HasMeasuredIceBounds =>
        iceLevel1.contentWidthFraction > 0f && iceLevel1.contentHeightFraction > 0f &&
        iceLevel2.contentWidthFraction > 0f && iceLevel2.contentHeightFraction > 0f &&
        iceLevel3.contentWidthFraction > 0f && iceLevel3.contentHeightFraction > 0f;

    public Sprite GetIceSprite(int durability)
    {
        return GetIceVisual(durability).sprite;
    }

    public IceVisual GetIceVisual(int durability)
    {
        switch (durability)
        {
            case 1:
                return iceLevel1;
            case 2:
                return iceLevel2;
            case 3:
                return iceLevel3;
            default:
                return default;
        }
    }

    public void SetIceSprites(Sprite level1, Sprite level2, Sprite level3)
    {
        SetIceVisuals(
            new IceVisual { sprite = level1, contentWidthFraction = 1f, contentHeightFraction = 1f },
            new IceVisual { sprite = level2, contentWidthFraction = 1f, contentHeightFraction = 1f },
            new IceVisual { sprite = level3, contentWidthFraction = 1f, contentHeightFraction = 1f },
            iceShard);
    }

    public void SetIceVisuals(IceVisual level1, IceVisual level2, IceVisual level3, Sprite shard)
    {
        iceLevel1 = level1;
        iceLevel2 = level2;
        iceLevel3 = level3;
        iceShard = shard;
    }
}

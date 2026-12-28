using UnityEngine;

[CreateAssetMenu(menuName = "Gemora/Level Catalog", fileName = "LevelCatalog")]
public sealed class LevelCatalog : ScriptableObject
{
    public LevelData[] levels;

    public int Count => levels != null ? levels.Length : 0;

    public LevelDefinition GetDefinition(int levelId)
    {
        LevelData data = GetLevel(levelId);
        return data != null ? data.ToDefinition() : DefaultLevelLibrary.Create(levelId);
    }

    public LevelData GetLevel(int levelId)
    {
        if (levels == null)
        {
            return null;
        }

        for (int i = 0; i < levels.Length; i++)
        {
            if (levels[i] != null && levels[i].levelId == levelId)
            {
                return levels[i];
            }
        }

        return null;
    }

    public bool HasLevel(int levelId)
    {
        return GetLevel(levelId) != null || (levelId >= 1 && levelId <= DefaultLevelLibrary.LevelCount);
    }

    public int GetNextLevelId(int currentLevelId)
    {
        int next = currentLevelId + 1;
        return HasLevel(next) ? next : -1;
    }
}

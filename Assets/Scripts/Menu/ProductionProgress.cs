using System;

public static class ProductionProgress
{
    public const int FirstLevelId = 1;
    public const int LastLevelId = 10;
    public const int MaxStarsPerLevel = 3;
    public const int MaxTotalStars = LastLevelId * MaxStarsPerLevel;

    public static bool IsProductionLevel(int levelId)
    {
        return levelId >= FirstLevelId && levelId <= LastLevelId;
    }

    public static bool IsDevelopmentLevel(int levelId)
    {
        return levelId == FrozenTileTestLibrary.DevelopmentLevelId;
    }

    public static int ClampProductionLevel(int levelId)
    {
        if (levelId < FirstLevelId)
        {
            return FirstLevelId;
        }

        if (levelId > LastLevelId)
        {
            return LastLevelId;
        }

        return levelId;
    }

    public static int GetContinueLevel(ProgressData data)
    {
        int highest = data != null ? data.highestUnlockedLevelId : FirstLevelId;
        return ClampProductionLevel(highest);
    }

    public static bool CanStart(int levelId, ProgressData data)
    {
        if (!IsProductionLevel(levelId) || data == null)
        {
            return false;
        }

        return data.IsUnlocked(levelId);
    }

    public static int GetBestStars(ProgressData data, int levelId)
    {
        if (data == null || !IsProductionLevel(levelId) || data.levels == null)
        {
            return 0;
        }

        for (int i = 0; i < data.levels.Length; i++)
        {
            LevelProgressRecord record = data.levels[i];
            if (record != null && record.levelId == levelId)
            {
                return Math.Max(0, Math.Min(MaxStarsPerLevel, record.bestStars));
            }
        }

        return 0;
    }

    public static bool IsCompleted(ProgressData data, int levelId)
    {
        return GetBestStars(data, levelId) > 0;
    }

    public static int GetTotalStars(ProgressData data)
    {
        int total = 0;
        for (int levelId = FirstLevelId; levelId <= LastLevelId; levelId++)
        {
            total += GetBestStars(data, levelId);
        }

        return total;
    }

    public static int ResolveReplayLevel(int currentLevelId, int lastProductionLevelId, ProgressData data)
    {
        if (IsProductionLevel(currentLevelId) && (data == null || data.IsUnlocked(currentLevelId)))
        {
            return currentLevelId;
        }

        if (IsProductionLevel(lastProductionLevelId) && (data == null || data.IsUnlocked(lastProductionLevelId)))
        {
            return lastProductionLevelId;
        }

        return GetContinueLevel(data);
    }

    public static int[] GetProductionLevelIds()
    {
        int[] ids = new int[LastLevelId];
        for (int i = 0; i < ids.Length; i++)
        {
            ids[i] = i + 1;
        }

        return ids;
    }
}

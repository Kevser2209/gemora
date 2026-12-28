using System;

[Serializable]
public sealed class LevelProgressRecord
{
    public int levelId;
    public int bestScore;
    public int bestStars;
}

[Serializable]
public sealed class ProgressData
{
    public const int CurrentVersion = 1;

    public int version = CurrentVersion;
    public int highestUnlockedLevelId = 1;
    public LevelProgressRecord[] levels = Array.Empty<LevelProgressRecord>();

    public static ProgressData CreateDefault()
    {
        return new ProgressData
        {
            version = CurrentVersion,
            highestUnlockedLevelId = 1,
            levels = Array.Empty<LevelProgressRecord>()
        };
    }

    public bool IsUnlocked(int levelId)
    {
        return levelId > 0 && levelId <= Math.Max(1, highestUnlockedLevelId);
    }

    public LevelProgressRecord GetOrCreate(int levelId)
    {
        if (levels != null)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                if (levels[i] != null && levels[i].levelId == levelId)
                {
                    return levels[i];
                }
            }
        }

        LevelProgressRecord created = new LevelProgressRecord { levelId = levelId };
        int oldLength = levels != null ? levels.Length : 0;
        LevelProgressRecord[] expanded = new LevelProgressRecord[oldLength + 1];
        if (oldLength > 0)
        {
            Array.Copy(levels, expanded, oldLength);
        }

        expanded[oldLength] = created;
        levels = expanded;
        return created;
    }

    public void RecordWin(int levelId, int score, int stars, int nextLevelId)
    {
        LevelProgressRecord record = GetOrCreate(levelId);
        if (score > record.bestScore)
        {
            record.bestScore = score;
        }

        if (stars > record.bestStars)
        {
            record.bestStars = stars;
        }

        if (nextLevelId > highestUnlockedLevelId)
        {
            highestUnlockedLevelId = nextLevelId;
        }
        else if (levelId > highestUnlockedLevelId)
        {
            highestUnlockedLevelId = levelId;
        }
    }
}

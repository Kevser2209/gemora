using System;
using System.Collections.Generic;

public sealed class ObjectiveProgress
{
    public ObjectiveDefinition Definition { get; }
    public int Current { get; private set; }
    public int Target => Definition != null ? Definition.target : 0;
    public int Remaining => Math.Max(0, Target - Current);
    public bool IsComplete => Current >= Target;

    public ObjectiveProgress(ObjectiveDefinition definition)
    {
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));
        Current = 0;
    }

    public void SetCurrent(int value)
    {
        Current = Math.Max(0, Math.Min(Target, value));
    }

    public void Add(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        SetCurrent(Current + amount);
    }
}

public sealed class ObjectiveTracker
{
    private readonly List<ObjectiveProgress> objectives = new List<ObjectiveProgress>();
    private readonly HashSet<int> collectedCells = new HashSet<int>();
    private readonly HashSet<int> activatedSpecials = new HashSet<int>();
    private readonly HashSet<int> destroyedIceCells = new HashSet<int>();

    public IReadOnlyList<ObjectiveProgress> Objectives => objectives;

    public event Action ProgressChanged;

    public void Load(ObjectiveDefinition[] definitions)
    {
        objectives.Clear();
        collectedCells.Clear();
        activatedSpecials.Clear();
        destroyedIceCells.Clear();

        if (definitions != null)
        {
            for (int i = 0; i < definitions.Length; i++)
            {
                if (definitions[i] != null)
                {
                    objectives.Add(new ObjectiveProgress(definitions[i]));
                }
            }
        }

        ProgressChanged?.Invoke();
    }

    public void ResetWaveDedup()
    {
        collectedCells.Clear();
        activatedSpecials.Clear();
    }

    public void RegisterScore(int score)
    {
        bool changed = false;
        for (int i = 0; i < objectives.Count; i++)
        {
            ObjectiveProgress objective = objectives[i];
            if (objective.Definition.type != ObjectiveType.ReachScore)
            {
                continue;
            }

            int previous = objective.Current;
            objective.SetCurrent(score);
            changed |= previous != objective.Current;
        }

        if (changed)
        {
            ProgressChanged?.Invoke();
        }
    }

    public bool RegisterCollectedGem(int cellKey, Gem.GemType color)
    {
        if (!collectedCells.Add(cellKey))
        {
            return false;
        }

        bool changed = false;
        for (int i = 0; i < objectives.Count; i++)
        {
            ObjectiveProgress objective = objectives[i];
            if (objective.Definition.type == ObjectiveType.CollectColor &&
                objective.Definition.color == color)
            {
                objective.Add(1);
                changed = true;
            }
        }

        if (changed)
        {
            ProgressChanged?.Invoke();
        }

        return true;
    }

    public bool RegisterSpecialActivation(int cellKey, SpecialGemType special)
    {
        if (!SpecialGemRules.IsSpecial(special) || !activatedSpecials.Add(cellKey))
        {
            return false;
        }

        bool changed = false;
        for (int i = 0; i < objectives.Count; i++)
        {
            ObjectiveProgress objective = objectives[i];
            if (objective.Definition.type == ObjectiveType.ActivateSpecialGem &&
                objective.Definition.MatchesSpecial(special))
            {
                objective.Add(1);
                changed = true;
            }
        }

        if (changed)
        {
            ProgressChanged?.Invoke();
        }

        return true;
    }

    public bool RegisterClearedIce(int cellKey)
    {
        if (!destroyedIceCells.Add(cellKey))
        {
            return false;
        }

        bool changed = false;
        for (int i = 0; i < objectives.Count; i++)
        {
            ObjectiveProgress objective = objectives[i];
            if (objective.Definition.type == ObjectiveType.ClearIce)
            {
                objective.Add(1);
                changed = true;
            }
        }

        if (changed)
        {
            ProgressChanged?.Invoke();
        }

        return true;
    }

    public bool AreAllComplete()
    {
        if (objectives.Count == 0)
        {
            return false;
        }

        for (int i = 0; i < objectives.Count; i++)
        {
            if (!objectives[i].IsComplete)
            {
                return false;
            }
        }

        return true;
    }
}

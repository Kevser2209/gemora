using UnityEngine;

[DisallowMultipleComponent]
public sealed class AudioDirector : MonoBehaviour
{
    private GameManager gameManager;
    private BoardManager board;
    private LevelSession session;
    private bool subscribed;
    private bool combinationThisWave;
    private int lastCascadeCombo;
    private GameState lastOutcome = GameState.Initializing;

    public bool IsBound => subscribed;
    public int BoundEventCount { get; private set; }
    public AudioSfxId LastRequestedSfx { get; private set; }
    public int RequestCount { get; private set; }

    public void Bind(GameManager manager)
    {
        if (subscribed && gameManager == manager && board == manager.Board && session == manager.Session)
        {
            return;
        }

        Unbind();
        gameManager = manager;
        if (gameManager == null)
        {
            return;
        }

        board = gameManager.Board;
        session = gameManager.Session;
        Subscribe();
    }

    public void Unbind()
    {
        Unsubscribe();
        gameManager = null;
        board = null;
        session = null;
        combinationThisWave = false;
        lastCascadeCombo = 0;
        lastOutcome = GameState.Initializing;
    }

    private void OnDisable()
    {
        Unbind();
    }

    private void OnDestroy()
    {
        Unbind();
    }

    private void Subscribe()
    {
        if (board != null)
        {
            board.GemSelected += HandleGemSelected;
            board.SwapStarted += HandleSwapStarted;
            board.InvalidSwap += HandleInvalidSwap;
            board.SpecialCombinationActivated += HandleSpecialCombination;
            board.MatchesCleared += HandleMatchesCleared;
            board.SpecialGemActivated += HandleSpecialGemActivated;
            board.ComboChanged += HandleComboChanged;
            board.IceDamaged += HandleIceDamaged;
            board.LevelStarted += HandleLevelStarted;
            BoundEventCount += 9;
        }

        if (session != null)
        {
            session.StateChanged += HandleStateChanged;
            BoundEventCount += 1;
        }

        subscribed = board != null || session != null;
    }

    private void Unsubscribe()
    {
        if (board != null)
        {
            board.GemSelected -= HandleGemSelected;
            board.SwapStarted -= HandleSwapStarted;
            board.InvalidSwap -= HandleInvalidSwap;
            board.SpecialCombinationActivated -= HandleSpecialCombination;
            board.MatchesCleared -= HandleMatchesCleared;
            board.SpecialGemActivated -= HandleSpecialGemActivated;
            board.ComboChanged -= HandleComboChanged;
            board.IceDamaged -= HandleIceDamaged;
            board.LevelStarted -= HandleLevelStarted;
        }

        if (session != null)
        {
            session.StateChanged -= HandleStateChanged;
        }

        subscribed = false;
        BoundEventCount = 0;
    }

    private void HandleGemSelected()
    {
        Request(AudioSfxId.GemSelect);
    }

    private void HandleSwapStarted()
    {
        combinationThisWave = false;
        Request(AudioSfxId.GemSwap);
    }

    private void HandleInvalidSwap()
    {
        Request(AudioSfxId.InvalidSwap);
    }

    private void HandleSpecialCombination()
    {
        combinationThisWave = true;
        Request(AudioSfxId.SpecialCombo);
    }

    private void HandleMatchesCleared(int clearedCount)
    {
        if (clearedCount > 0)
        {
            Request(AudioSfxId.GemMatch);
        }

        combinationThisWave = false;
    }

    private void HandleSpecialGemActivated(int cellKey, SpecialGemType special)
    {
        if (combinationThisWave)
        {
            return;
        }

        switch (special)
        {
            case SpecialGemType.RocketHorizontal:
            case SpecialGemType.RocketVertical:
                Request(AudioSfxId.MagicRocket);
                break;
            case SpecialGemType.Bomb:
                Request(AudioSfxId.ArcaneBomb);
                break;
            case SpecialGemType.RoyalOrb:
                Request(AudioSfxId.RoyalOrb);
                break;
        }
    }

    private void HandleComboChanged(int combo)
    {
        if (combo >= 2 && combo != lastCascadeCombo)
        {
            lastCascadeCombo = combo;
            float pitch = 1f + 0.02f * Mathf.Clamp(combo - 2, 0, 4);
            Request(AudioSfxId.Cascade, pitch);
        }

        if (combo <= 1)
        {
            lastCascadeCombo = combo;
        }
    }

    private void HandleIceDamaged(int cellKey, int remainingDurability)
    {
        Request(AudioSfxId.FrozenTile);
    }

    private void HandleLevelStarted()
    {
        combinationThisWave = false;
        lastCascadeCombo = 0;
        lastOutcome = GameState.Playing;
        AudioManager manager = AudioManager.Instance;
        if (manager != null)
        {
            manager.StopAllSfx();
            manager.PlayMusic();
        }
    }

    private void HandleStateChanged(GameState state)
    {
        if (state == lastOutcome)
        {
            return;
        }

        lastOutcome = state;
        if (state == GameState.Won)
        {
            Request(AudioSfxId.Victory);
        }
        else if (state == GameState.Lost)
        {
            Request(AudioSfxId.Defeat);
        }
    }

    private void Request(AudioSfxId id, float pitch = 1f)
    {
        LastRequestedSfx = id;
        RequestCount++;
        AudioManager manager = AudioManager.Instance != null ? AudioManager.Instance : AudioManager.Ensure();
        manager.PlaySfx(id, pitch);
    }
}

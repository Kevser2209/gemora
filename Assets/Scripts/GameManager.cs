using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private bool lockPortraitOrientation = true;

    public BoardManager Board => boardManager;

    private void Awake()
    {
        if (lockPortraitOrientation)
        {
            ApplyPortraitLock();
        }

        if (boardManager == null)
        {
            boardManager = FindAnyObjectByType<BoardManager>();
        }
    }

    private void OnEnable()
    {
        if (boardManager == null)
        {
            return;
        }

        boardManager.MatchesCleared += HandleMatchesCleared;
        boardManager.BoardSettled += HandleBoardSettled;
        boardManager.ScoreChanged += HandleScoreChanged;
        boardManager.ComboChanged += HandleComboChanged;
        boardManager.MovesChanged += HandleMovesChanged;
    }

    private void OnDisable()
    {
        if (boardManager == null)
        {
            return;
        }

        boardManager.MatchesCleared -= HandleMatchesCleared;
        boardManager.BoardSettled -= HandleBoardSettled;
        boardManager.ScoreChanged -= HandleScoreChanged;
        boardManager.ComboChanged -= HandleComboChanged;
        boardManager.MovesChanged -= HandleMovesChanged;
    }

    private static void ApplyPortraitLock()
    {
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = ScreenOrientation.Portrait;
    }

    private void HandleMatchesCleared(int clearedCount)
    {
    }

    private void HandleBoardSettled()
    {
    }

    private void HandleScoreChanged(int score)
    {
    }

    private void HandleComboChanged(int combo)
    {
    }

    private void HandleMovesChanged(int remainingMoves)
    {
    }
}

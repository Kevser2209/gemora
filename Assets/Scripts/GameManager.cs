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
    }

    private void OnDisable()
    {
        if (boardManager == null)
        {
            return;
        }

        boardManager.MatchesCleared -= HandleMatchesCleared;
        boardManager.BoardSettled -= HandleBoardSettled;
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
        // Score, combo and objective systems will subscribe in a later phase.
    }

    private void HandleBoardSettled()
    {
        // Level fail/win evaluation will subscribe in a later phase.
    }
}

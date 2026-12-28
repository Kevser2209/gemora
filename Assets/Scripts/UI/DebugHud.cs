using UnityEngine;

public sealed class DebugHud : MonoBehaviour
{
    [SerializeField] private BoardManager boardManager;

    public void Bind(BoardManager board)
    {
        boardManager = board;
    }

    private void OnGUI()
    {
        if (boardManager == null)
        {
            return;
        }

        const int width = 260;
        GUI.Box(new Rect(16f, 16f, width, 92f), "GEMORA DEBUG");
        GUI.Label(new Rect(28f, 40f, width - 24f, 20f), $"Score: {boardManager.Score}");
        GUI.Label(new Rect(28f, 60f, width - 24f, 20f), $"Combo: {boardManager.Combo}");
        GUI.Label(new Rect(28f, 80f, width - 24f, 20f), $"Moves: {boardManager.RemainingMoves}");
    }
}

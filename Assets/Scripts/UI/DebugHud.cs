using UnityEngine;

public sealed class DebugHud : MonoBehaviour
{
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private GameManager gameManager;

    public void Bind(BoardManager board)
    {
        boardManager = board;
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }
    }

    private void OnGUI()
    {
        // Production HUD is the Canvas GameplayHud. OnGUI is kept only as a disabled fallback.
    }
}

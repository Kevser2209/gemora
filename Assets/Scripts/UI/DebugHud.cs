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
        if (boardManager == null)
        {
            return;
        }

        float scale = Mathf.Max(1f, Screen.width / 1080f);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

        float width = Screen.width / scale;
        DrawStatusPanel(width);
        DrawObjectivePanel(width);
        DrawResultPanel(width);

        GUI.matrix = previous;
    }

    private void DrawStatusPanel(float width)
    {
        const float panelWidth = 320f;
        float panelHeight = gameManager != null && gameManager.IsDevelopmentTestMode ? 138f : 118f;
        GUI.Box(new Rect(16f, 16f, panelWidth, panelHeight), "GEMORA");

        string levelLabel = "Level: -";
        if (gameManager != null && gameManager.GetCurrentLevel() != null)
        {
            LevelDefinition level = gameManager.GetCurrentLevel();
            levelLabel = $"Level {level.levelId}: {level.levelName}";
        }

        GUI.Label(new Rect(28f, 40f, panelWidth - 24f, 20f), levelLabel);
        GUI.Label(new Rect(28f, 60f, panelWidth - 24f, 20f), $"Moves: {boardManager.RemainingMoves}");
        GUI.Label(new Rect(28f, 80f, panelWidth - 24f, 20f), $"Score: {boardManager.Score}");
        GUI.Label(new Rect(28f, 100f, panelWidth - 24f, 20f), $"Combo: {boardManager.Combo}");
        if (gameManager != null && gameManager.IsDevelopmentTestMode)
        {
            GUI.Label(new Rect(28f, 118f, panelWidth - 24f, 20f), "DEV: Frozen Tile Test");
        }
    }

    private void DrawObjectivePanel(float width)
    {
        if (gameManager == null || gameManager.Session == null)
        {
            return;
        }

        var objectives = gameManager.Session.Objectives.Objectives;
        float panelHeight = 36f + objectives.Count * 22f;
        float x = width - 336f;
        GUI.Box(new Rect(x, 16f, 320f, panelHeight), "OBJECTIVES");

        for (int i = 0; i < objectives.Count; i++)
        {
            ObjectiveProgress objective = objectives[i];
            string line = $"{objective.Definition.Describe()}  {objective.Current}/{objective.Target}  Left {objective.Remaining}";
            GUI.Label(new Rect(x + 12f, 40f + i * 22f, 296f, 20f), line);
        }
    }

    private void DrawResultPanel(float width)
    {
        if (gameManager == null)
        {
            return;
        }

        if (gameManager.State != GameState.Won && gameManager.State != GameState.Lost)
        {
            return;
        }

        float panelWidth = 360f;
        float panelHeight = gameManager.IsDevelopmentTestMode ? 250f : 210f;
        float x = (width - panelWidth) * 0.5f;
        float y = 240f;
        bool won = gameManager.State == GameState.Won;
        GUI.Box(new Rect(x, y, panelWidth, panelHeight), won ? "LEVEL COMPLETE" : "LEVEL FAILED");

        if (won)
        {
            GUI.Label(new Rect(x + 20f, y + 36f, panelWidth - 40f, 22f), $"Stars: {gameManager.Session.AwardedStars}");
            GUI.Label(new Rect(x + 20f, y + 58f, panelWidth - 40f, 22f), $"Best Score: {gameManager.BestScore}");
            GUI.Label(new Rect(x + 20f, y + 80f, panelWidth - 40f, 22f), $"Best Stars: {gameManager.BestStars}");
        }
        else
        {
            GUI.Label(new Rect(x + 20f, y + 40f, panelWidth - 40f, 22f), "No moves left.");
        }

        if (GUI.Button(new Rect(x + 20f, y + 120f, 150f, 36f), "Restart"))
        {
            gameManager.RestartLevel();
        }

        if (gameManager.IsDevelopmentTestMode &&
            GUI.Button(new Rect(x + 20f, y + 162f, 320f, 32f), "Restore Normal Gameplay"))
        {
            gameManager.RestoreNormalGameplay();
        }

        GUI.enabled = won && gameManager.GetNextLevelId() > 0;
        if (GUI.Button(new Rect(x + 190f, y + 120f, 150f, 36f), "Next Level"))
        {
            gameManager.TryStartNextLevel();
        }

        GUI.enabled = true;
    }
}

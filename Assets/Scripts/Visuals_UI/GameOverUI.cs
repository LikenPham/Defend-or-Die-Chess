using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("Gameplay")]
    [SerializeField] private ChessGameService gameplay;

    [Header("Piece Spawner")]
    [SerializeField] private PieceSpawner pieceSpawner;

    [Header("Input Manager")]
    [SerializeField] private InputManager inputManager;

    [Header("Game Over Panel")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Texts")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text winnerText;

    private void Awake()
    {
        Debug.Log("GameOverUI Awake");

        if (gameplay == null)
        {
            Debug.LogError(
                "GameOverUIManager: " +
                "ChessGameService chưa được gán!"
            );

            return;
        }

        gameplay.OnCheckmate += ShowGameOver;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        else
        {
            Debug.LogError(
                "GameOverUIManager: " +
                "GameOverPanel chưa được gán!"
            );
        }
    }

    private void OnDestroy()
    {
        if (gameplay != null)
        {
            gameplay.OnCheckmate -= ShowGameOver;
        }
    }

    private void ShowGameOver(
        GameOverData data)
    {
        Debug.Log("============================");
        Debug.Log("GAME OVER");
        Debug.Log("Result: " + data.Result);
        Debug.Log("Winner: " + data.WinnerColor);
        Debug.Log("============================");

        if (gameOverPanel == null)
            return;

        gameOverPanel.SetActive(true);

        gameOverPanel.transform.SetAsLastSibling();

        if (resultText != null)
        {
            if (data.Result == GameResult.WhiteWin ||
                data.Result == GameResult.BlackWin)
            {
                resultText.text = "CHECKMATE!";
            }
            else
            {
                resultText.text = "GAME OVER";
            }
        }

        if (winnerText != null)
        {
            switch (data.WinnerColor)
            {
                case PieceColor.White:

                    winnerText.text =
                        "WHITE WINS!";

                    break;

                case PieceColor.Black:

                    winnerText.text =
                        "BLACK WINS!";

                    break;

                default:

                    winnerText.text = "";

                    break;
            }
        }
    }

    // ============================================
    // PLAY AGAIN
    // ============================================

    public void PlayAgain()
    {
        // 1. Reset dữ liệu bàn cờ
        if (gameplay != null)
        {
            gameplay.StartNewGame();
        }

        // 2. Reset trạng thái Input
        if (inputManager != null)
        {
            inputManager.ResetInput();
        }

        // 3. Reset quân cờ 3D
        if (pieceSpawner != null)
        {
            pieceSpawner.ResetBoard();
        }
        else
        {
            Debug.LogError(
                "GameOverUI: PieceSpawner chưa được gán!"
            );
        }

        // 4. Tắt Game Over UI
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        Debug.Log("New chess game started!");
    }
}
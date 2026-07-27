using UnityEngine;

public class StockfishTester : MonoBehaviour
{
    [SerializeField] private ChessGameService gameplay;

    private void Start()
    {
        Debug.Log("=== TEST 4: STOCKFISH ===");

        if (gameplay == null)
        {
            Debug.LogError(
                "StockfishTester: Gameplay reference is missing."
            );

            return;
        }

        if (!gameplay.IsStockfishReady)
        {
            Debug.LogError(
                "StockfishTester: Stockfish is not ready."
            );

            return;
        }

        ChessMoveData aiMove =
            gameplay.ChooseStockfishMove(PieceColor.White, 3);

        if (!aiMove.IsValid())
        {
            Debug.LogError(
                "Stockfish returned an invalid move."
            );

            return;
        }

        Debug.Log(
            $"AI move: ({aiMove.From.X},{aiMove.From.Y})" +
            $" -> ({aiMove.To.X},{aiMove.To.Y})"
        );

        bool legal = gameplay.IsLegalMove(aiMove);

        Debug.Log("AI move legal: " + legal);

        if (!legal)
            return;

        if (gameplay.IsCaptureMove(aiMove))
            gameplay.ApplyCaptureMove(aiMove);
        else
            gameplay.ApplyNormalMove(aiMove);

        Debug.Log("AI move applied successfully.");
    }
}
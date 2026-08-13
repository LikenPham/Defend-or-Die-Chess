using UnityEngine;

public class FenTester : MonoBehaviour
{
    [SerializeField] private ChessGameService gameplay;

    private void Start()
    {
        gameplay.StartNewGame();

        string fen = FenConverter.CreateFen(
            gameplay.CreateBoardSnapshot(),
            PieceColor.White
        );

        Debug.Log("=== TEST 3: FEN ===");
        Debug.Log(fen);
    }
}
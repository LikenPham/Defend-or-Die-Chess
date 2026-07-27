using UnityEngine;

public class ChessMoveTester : MonoBehaviour
{
    [SerializeField] private ChessGameService gameplay;

    private void Start()
    {
        gameplay.StartNewGame();

        Debug.Log("=== TEST 2: BASIC MOVES ===");

        TestMove("E2 -> E4", 4, 1, 4, 3);
        TestMove("E7 -> E5", 4, 6, 4, 4);
        TestMove("G1 -> F3", 6, 0, 5, 2);
    }

    private void TestMove(string name, byte fromX, byte fromY, byte toX, byte toY)
    {
        ChessMoveData move = new ChessMoveData(
            new BoardPosition(fromX, fromY),
            new BoardPosition(toX, toY)
        );

        Debug.Log("Move: " + name);
        Debug.Log("Legal: " + gameplay.IsLegalMove(move));

        if (gameplay.IsLegalMove(move))
        {
            gameplay.ApplyNormalMove(move);
            Debug.Log("Turn after move: " + gameplay.CurrentTurnColor);
        }
    }
}
using Unity.VisualScripting;
using UnityEngine;

public class ChessLogicTester : MonoBehaviour
{
    [SerializeField] private ChessGameService gameplay;

    private void Start()
    {
        gameplay.StartNewGame();
        Debug.Log("=== START CHESS LOGIC TEST ===");

        TestMove("E2 -> E4",
            new ChessMoveData(
                new BoardPosition((byte)4, (byte)1),
                new BoardPosition((byte)4, (byte)3)
            )
        );

        TestMove("E7 -> E5",
            new ChessMoveData(
                new BoardPosition((byte)4, (byte)6),
                new BoardPosition((byte)4, (byte)4)
            )
        );

        TestMove("G1 -> F3",
            new ChessMoveData(
                new BoardPosition((byte)6, (byte)0),
                new BoardPosition((byte)5, (byte)2)
            )
        );

        TestMove("E2 -> E5 Sai",
            new ChessMoveData(
                new BoardPosition((byte)4, (byte)1),
                new BoardPosition((byte)4, (byte)4)
            )
        );
    }

    private void TestMove(string moveName, ChessMoveData move)
    {
        Debug.Log("Test move: " + moveName);

        bool legal = gameplay.IsLegalMove(move);
        Debug.Log("Is legal: " + legal);

        if (!legal)
            return;

        if (gameplay.IsCaptureMove(move))
        {
            Debug.Log("This is capture move");
            gameplay.ApplyCaptureMove(move);
        }
        else
        {
            Debug.Log("This is normal move");
            gameplay.ApplyNormalMove(move);
        }

        Debug.Log("Current turn: " + gameplay.CurrentTurnColor);
    }
}
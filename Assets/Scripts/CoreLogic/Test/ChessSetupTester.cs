using UnityEngine;

public class ChessSetupTester : MonoBehaviour
{
    [SerializeField] private ChessGameService gameplay;

    private void Start()
    {
        gameplay.StartNewGame();

        var pieces = gameplay.CreateBoardSnapshot();

        Debug.Log("=== TEST 1: SETUP BOARD ===");
        Debug.Log("Total pieces: " + pieces.Count);

        foreach (var piece in pieces)
        {
            Debug.Log(
                piece.Id + " | " +
                piece.Color + " | " +
                piece.Type + " | " +
                piece.Position.X + "," + piece.Position.Y + " | Alive: " +
                piece.IsAlive
            );
        }
    }
}
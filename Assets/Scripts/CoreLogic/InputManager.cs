using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField]
    private Camera mainCamera;
    [SerializeField]
    private ChessGameService gameplay;
    [SerializeField]
    private PieceSpawner pieceSpawner;
    [SerializeField]
    private BoardManager boardManager;

    private PieceView selectedPiece;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Click();
        }
    }
    private void Click()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        PieceView piece = hit.collider.GetComponent<PieceView>();

        // Click quân
        if (piece != null)
        {
            if (piece.PieceColor != gameplay.CurrentTurnColor)
            {
                Debug.Log("Not your turn.");
                return;
            }

            selectedPiece = piece;

            Debug.Log($"Selected {piece.PieceType}");

            return;
        }

        // Click bàn
        if (hit.collider.CompareTag("Board"))
        {
            MoveSelectedPiece(hit.point);
        }
    }
    private void MoveSelectedPiece(Vector3 worldPos)
    {
        if (selectedPiece == null)
            return;

        PieceData? pieceData =
            gameplay.GetPieceById(selectedPiece.PieceId);

        if (!pieceData.HasValue)
            return;

        BoardPosition from = pieceData.Value.Position;

        BoardPosition to =
            boardManager.GetBoardPosition(worldPos);

        ChessMoveData move =
            new ChessMoveData(from, to);

        bool success =
            gameplay.MovePiece(move);

        if (!success)
        {
            Debug.Log("Illegal Move");
            return;
        }

        pieceSpawner.MovePiece(
            selectedPiece.PieceId,
            to
        );

        selectedPiece = null;
    }
}
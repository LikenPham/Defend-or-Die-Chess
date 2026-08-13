using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private ChessGameService gameplay;
    [SerializeField] private PieceSpawner pieceSpawner;
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private MoveHighlightManager moveHighlightManager;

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
        if (gameplay.IsWaitingForPromotion)
            return;

        Ray ray =
            mainCamera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        MoveHighlight highlight =
            hit.collider.GetComponentInParent<MoveHighlight>();

        if (highlight != null)
        {
            MoveSelectedPiece(
                highlight.BoardPosition
            );

            return;
        }

        PieceView piece =
            hit.collider.GetComponentInParent<PieceView>();

        if (piece != null)
        {
            if (selectedPiece != null &&
                piece.PieceColor != gameplay.CurrentTurnColor)
            {
                PieceData? targetData =
                    gameplay.GetPieceById(piece.PieceId);

                if (targetData.HasValue)
                {
                    MoveSelectedPiece(
                        targetData.Value.Position
                    );

                    return;
                }
            }

            if (piece.PieceColor != gameplay.CurrentTurnColor)
            {
                Debug.Log("Not your turn.");
                return;
            }

            selectedPiece = piece;

            moveHighlightManager.ShowLegalMoves(
                piece
            );

            return;
        }

        if (hit.collider.CompareTag("Board"))
        {
            moveHighlightManager.ClearHighlights();
            selectedPiece = null;
        }
    }

    private void MoveSelectedPiece(BoardPosition to)
    {
        if (selectedPiece == null)
            return;

        PieceData? pieceData =
            gameplay.GetPieceById(
                selectedPiece.PieceId
            );

        if (!pieceData.HasValue)
            return;

        BoardPosition from =
            pieceData.Value.Position;

        ChessMoveData move =
            new ChessMoveData(from, to);

        bool isCapture =
            gameplay.IsCaptureMove(move);

        PendingCaptureData pendingCapture =
            default;

        if (isCapture)
        {
            pendingCapture =
                gameplay.CreatePendingCapture(move);

            if (pendingCapture.Equals(
                default(PendingCaptureData)))
            {
                Debug.LogError(
                    "Failed to create PendingCaptureData."
                );

                return;
            }
        }

        bool success =
            gameplay.MovePiece(move);

        if (!success)
        {
            Debug.Log("Illegal Move");
            return;
        }

        if (isCapture)
        {
            pieceSpawner.RemovePiece(
                pendingCapture.DefenderPieceId
            );
        }

        pieceSpawner.MovePiece(
            selectedPiece.PieceId,
            to
        );

        moveHighlightManager.ClearHighlights();

        selectedPiece = null;
    }
    public void ResetInput()
    {
        selectedPiece = null;

        if (moveHighlightManager != null)
        {
            moveHighlightManager.ClearHighlights();
        }

        Debug.Log("InputManager reset.");
    }
}
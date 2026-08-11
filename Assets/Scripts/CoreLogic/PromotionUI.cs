using UnityEngine;

public class PromotionUI : MonoBehaviour
{
    [SerializeField] private ChessGameService gameplay;
    [SerializeField] private PieceSpawner pieceSpawner;

    [SerializeField] private GameObject promotionPanel;

    private void Awake()
    {
        if (gameplay != null)
            gameplay.OnPromotionRequired += Show;

        if (promotionPanel != null)
            promotionPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (gameplay != null)
            gameplay.OnPromotionRequired -= Show;
    }

    private void Show(PieceData piece)
    {
        if (promotionPanel != null)
            promotionPanel.SetActive(true);
    }

    public void SelectQueen()
    {
        Promote(PromotionChoice.Queen);
    }

    public void SelectRook()
    {
        Promote(PromotionChoice.Rook);
    }

    public void SelectBishop()
    {
        Promote(PromotionChoice.Bishop);
    }

    public void SelectKnight()
    {
        Promote(PromotionChoice.Knight);
    }

    private void Promote(PromotionChoice choice)
    {
        if (gameplay == null)
            return;

        if (!gameplay.IsWaitingForPromotion)
            return;

        byte pieceId =
            gameplay.PromotionPieceId;

        bool success =
            gameplay.Promote(choice);

        if (!success)
            return;

        PieceData? promotedPiece =
            gameplay.GetPieceById(pieceId);

        if (promotedPiece.HasValue)
        {
            pieceSpawner.UpdatePieceModel(
                promotedPiece.Value
            );
        }

        if (promotionPanel != null)
            promotionPanel.SetActive(false);
    }
}
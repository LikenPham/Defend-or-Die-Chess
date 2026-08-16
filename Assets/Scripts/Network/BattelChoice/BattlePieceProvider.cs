using UnityEngine;

public class BattlePieceProvider : MonoBehaviour
{
    [Header("White")]
    [SerializeField] private GameObject whiteKing;
    [SerializeField] private GameObject whiteQueen;
    [SerializeField] private GameObject whiteRook;
    [SerializeField] private GameObject whiteBishop;
    [SerializeField] private GameObject whiteKnight;
    [SerializeField] private GameObject whitePawn;

    [Header("Black")]
    [SerializeField] private GameObject blackKing;
    [SerializeField] private GameObject blackQueen;
    [SerializeField] private GameObject blackRook;
    [SerializeField] private GameObject blackBishop;
    [SerializeField] private GameObject blackKnight;
    [SerializeField] private GameObject blackPawn;

    public GameObject GetPrefab(PieceData piece)
    {
        if (piece.Color == PieceColor.White)
        {
            switch (piece.Type)
            {
                case PieceType.King:
                    return whiteKing;

                case PieceType.Queen:
                    return whiteQueen;

                case PieceType.Rook:
                    return whiteRook;

                case PieceType.Bishop:
                    return whiteBishop;

                case PieceType.Knight:
                    return whiteKnight;

                case PieceType.Pawn:
                    return whitePawn;
            }
        }
        else
        {
            switch (piece.Type)
            {
                case PieceType.King:
                    return blackKing;

                case PieceType.Queen:
                    return blackQueen;

                case PieceType.Rook:
                    return blackRook;

                case PieceType.Bishop:
                    return blackBishop;

                case PieceType.Knight:
                    return blackKnight;

                case PieceType.Pawn:
                    return blackPawn;
            }
        }

        return null;
    }
}
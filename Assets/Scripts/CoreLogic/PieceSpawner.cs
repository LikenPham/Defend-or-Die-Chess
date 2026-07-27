using System.Collections.Generic;
using UnityEngine;

public class PieceSpawner : MonoBehaviour
{
    private Dictionary<byte, PieceView> pieceViews =
    new Dictionary<byte, PieceView>();

    [Header("Gameplay")]
    [SerializeField] private ChessGameService gameplay;

    [Header("Board")]
    [SerializeField] private BoardManager boardManager;

    [Header("Parent")]
    [SerializeField] private Transform pieceParent;

    // Prefab trắng
    [Header("White")]
    [SerializeField] private GameObject whiteKing;
    [SerializeField] private GameObject whiteQueen;
    [SerializeField] private GameObject whiteRook;
    [SerializeField] private GameObject whiteBishop;
    [SerializeField] private GameObject whiteKnight;
    [SerializeField] private GameObject whitePawn;

    // Prefab đen
    [Header("Black")]
    [SerializeField] private GameObject blackKing;
    [SerializeField] private GameObject blackQueen;
    [SerializeField] private GameObject blackRook;
    [SerializeField] private GameObject blackBishop;
    [SerializeField] private GameObject blackKnight;
    [SerializeField] private GameObject blackPawn;

    private void Start()
    {
        SpawnPieces();
    }

    private void SpawnPieces()
    {
        List<PieceData> pieces = gameplay.CreateBoardSnapshot();

        foreach (PieceData piece in pieces)
        {
            SpawnPiece(piece);
        }
    }

    private void SpawnPiece(PieceData data)
    {
        GameObject prefab = GetPrefab(data);

        if (prefab == null)
        {
            Debug.LogError("Missing prefab: " + data.Type);
            return;
        }

        Vector3 position = boardManager.GetWorldPosition(data.Position);

        GameObject obj = Instantiate(
            prefab,
            position,
            Quaternion.identity,
            pieceParent
        );

        PieceView view = obj.GetComponent<PieceView>();

        view.Initialize(data);

        pieceViews.Add(data.Id, view);
    }

    private GameObject GetPrefab(PieceData piece)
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

    public PieceView GetPieceView(byte id)
    {
        if (pieceViews.TryGetValue(id, out PieceView view))
            return view;

        return null;
    }

    public void MovePiece(byte id, BoardPosition position)
    {
        PieceView view = GetPieceView(id);

        if (view == null)
            return;

        view.transform.position =
            BoardManager.Instance.GetWorldPosition(position);
    }
    public void RemovePiece(byte id)
    {
        PieceView view = GetPieceView(id);

        if (view == null)
            return;

        Destroy(view.gameObject);

        pieceViews.Remove(id);
    }
}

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

    // White
    [Header("White")]
    [SerializeField] private GameObject whiteKing;
    [SerializeField] private GameObject whiteQueen;
    [SerializeField] private GameObject whiteRook;
    [SerializeField] private GameObject whiteBishop;
    [SerializeField] private GameObject whiteKnight;
    [SerializeField] private GameObject whitePawn;

    // Black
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

    // ============================================
    // SPAWN
    // ============================================

    public void SpawnPieces()
    {
        List<PieceData> pieces =
            gameplay.CreateBoardSnapshot();

        foreach (PieceData piece in pieces)
        {
            if (piece.IsAlive)
            {
                SpawnPiece(piece);
            }
        }
    }

    private void SpawnPiece(PieceData data)
    {
        GameObject prefab = GetPrefab(data);

        if (prefab == null)
        {
            Debug.LogError(
                "Missing prefab: " + data.Type
            );

            return;
        }

        Vector3 position =
            boardManager.GetWorldPosition(
                data.Position
            );

        GameObject obj = Instantiate(
            prefab,
            position,
            Quaternion.identity,
            pieceParent
        );

        PieceView view =
            obj.GetComponent<PieceView>();

        if (view == null)
        {
            Debug.LogError(
                "Piece prefab does not have PieceView!"
            );

            Destroy(obj);
            return;
        }

        view.Initialize(data);

        pieceViews[data.Id] = view;
    }

    // ============================================
    // RESET BOARD
    // ============================================

    public void ResetBoard()
    {
        Debug.Log("========== RESET BOARD ==========");

        // Xóa tất cả object con trong PieceParent
        if (pieceParent != null)
        {
            Debug.Log(
                "PieceParent children BEFORE: " +
                pieceParent.childCount
            );

            for (int i = pieceParent.childCount - 1; i >= 0; i--)
            {
                GameObject obj = pieceParent.GetChild(i).gameObject;

                Debug.Log(
                    "Destroying: " + obj.name
                );

                Destroy(obj);
            }
        }
        else
        {
            Debug.LogError(
                "PieceSpawner: pieceParent = NULL!"
            );
        }

        // Xóa dictionary
        pieceViews.Clear();

        // Đợi 1 frame rồi spawn lại
        StartCoroutine(RespawnNextFrame());
    }
    private System.Collections.IEnumerator RespawnNextFrame()
    {
        yield return null;

        Debug.Log(
            "========== SPAWN NEW BOARD =========="
        );

        List<PieceData> pieces =
            gameplay.CreateBoardSnapshot();

        Debug.Log(
            "Pieces in ChessBoard: " +
            pieces.Count
        );

        foreach (PieceData piece in pieces)
        {
            if (piece.IsAlive)
            {
                SpawnPiece(piece);
            }
        }

        Debug.Log(
            "PieceParent children AFTER: " +
            pieceParent.childCount
        );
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
        if (pieceViews.TryGetValue(
            id,
            out PieceView view))
        {
            return view;
        }

        return null;
    }

    public void MovePiece(
        byte id,
        BoardPosition position)
    {
        PieceView view =
            GetPieceView(id);

        if (view == null)
            return;

        PieceData? data =
            gameplay.GetPieceById(id);

        if (!data.HasValue)
            return;

        view.transform.position =
            boardManager.GetWorldPosition(
                position
            );

        if (view.PieceType != data.Value.Type)
        {
            UpdatePieceModel(
                data.Value
            );
        }
    }

    public void RemovePiece(byte id)
    {
        PieceView view =
            GetPieceView(id);

        if (view == null)
            return;

        pieceViews.Remove(id);

        Destroy(view.gameObject);
    }

    public void UpdatePieceModel(PieceData data)
    {
        PieceView oldView =
    GetPieceView(data.Id);

        if (oldView == null)
            return;

        Vector3 position =
            oldView.transform.position;

        Quaternion rotation =
            oldView.transform.rotation;

        GameObject prefab =
            GetPrefab(data);

        if (prefab == null)
        {
            Debug.LogError(
                "Missing prefab: " + data.Type
            );

            return;
        }

        pieceViews.Remove(data.Id);

        Destroy(oldView.gameObject);

        GameObject newObject =
            Instantiate(
                prefab,
                position,
                rotation,
                pieceParent
            );

        PieceView newView =
            newObject.GetComponent<PieceView>();

        newView.Initialize(data);

        pieceViews.Add(data.Id, newView);
    }
}
using System.Collections.Generic;
using UnityEngine;

public class MoveHighlightManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ChessGameService gameplay;
    [SerializeField] private BoardManager boardManager;

    [Header("Highlight")]
    [SerializeField] private GameObject highlightPrefab;
    [SerializeField] private Transform highlightParent;

    private List<GameObject> activeHighlights =
        new List<GameObject>();

    public void ShowLegalMoves(PieceView piece)
    {
        ClearHighlights();

        if (piece == null)
            return;

        PieceData? pieceData =
            gameplay.GetPieceById(piece.PieceId);

        if (!pieceData.HasValue)
            return;

        BoardPosition from =
            pieceData.Value.Position;

        for (byte x = 0; x < 8; x++)
        {
            for (byte y = 0; y < 8; y++)
            {
                BoardPosition to =
                    new BoardPosition(x, y);

                ChessMoveData move =
                    new ChessMoveData(from, to);

                if (gameplay.IsLegalMove(move))
                {
                    CreateHighlight(to);
                }
            }
        }

        Debug.Log(
            $"Legal moves for {piece.PieceColor} {piece.PieceType}: {activeHighlights.Count}"
        );
    }

    private void CreateHighlight(BoardPosition position)
    {
        Vector3 worldPosition =
            boardManager.GetWorldPosition(position);

        worldPosition.y += 0.03f;

        GameObject highlight =
            Instantiate(
                highlightPrefab,
                worldPosition,
                Quaternion.Euler(90f, 0f, 0f),
                highlightParent
            );

        MoveHighlight moveHighlight =
            highlight.GetComponentInChildren<MoveHighlight>();

        if (moveHighlight == null)
        {
            Debug.LogError(
                "MoveHighlight component not found on highlight prefab."
            );

            Destroy(highlight);
            return;
        }

        moveHighlight.Initialize(position);

        activeHighlights.Add(highlight);
    }

    public void ClearHighlights()
    {
        foreach (GameObject highlight in activeHighlights)
        {
            if (highlight != null)
            {
                Destroy(highlight);
            }
        }

        activeHighlights.Clear();
    }
}
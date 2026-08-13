using System.Collections.Generic;
using UnityEngine;

public class FakeGameplayService : MonoBehaviour, IGameplayService
{
    public PieceColor CurrentTurnColor { get; private set; } = PieceColor.White;

    public bool IsLegalMove(ChessMoveData move)
    {
        Debug.Log($"[FakeGameplayService] IsLegalMove: {move.From.X},{move.From.Y} -> {move.To.X},{move.To.Y}");
        return move.IsValid();
    }

    public bool IsCaptureMove(ChessMoveData move)
    {
        Debug.Log("[FakeGameplayService] IsCaptureMove = false");
        return false;
    }

    public PendingCaptureData CreatePendingCapture(ChessMoveData move)
    {
        PieceColor defenderColor = CurrentTurnColor == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;

        return new PendingCaptureData(
            move,
            0,
            1,
            CurrentTurnColor,
            defenderColor
        );
    }

    public void ApplyNormalMove(ChessMoveData move)
    {
        Debug.Log($"[FakeGameplayService] ApplyNormalMove: {move.From.X},{move.From.Y} -> {move.To.X},{move.To.Y}");
    }

    public void ApplyCaptureMove(ChessMoveData move)
    {
        Debug.Log($"[FakeGameplayService] ApplyCaptureMove: {move.From.X},{move.From.Y} -> {move.To.X},{move.To.Y}");
    }

    public void SwitchTurn()
    {
        CurrentTurnColor = CurrentTurnColor == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;

        Debug.Log($"[FakeGameplayService] SwitchTurn -> {CurrentTurnColor}");
    }

    public bool IsCheckmate(out GameOverData gameOverData)
    {
        gameOverData = default;
        return false;
    }

    public List<PieceData> CreateBoardSnapshot()
    {
        return new List<PieceData>();
    }
}
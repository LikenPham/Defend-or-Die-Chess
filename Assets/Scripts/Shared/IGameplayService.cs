using System.Collections.Generic;

public interface IGameplayService
{
    PieceColor CurrentTurnColor { get; }

    bool IsLegalMove(ChessMoveData move);
    bool IsCaptureMove(ChessMoveData move);

    PendingCaptureData CreatePendingCapture(ChessMoveData move);

    void ApplyNormalMove(ChessMoveData move);
    void ApplyCaptureMove(ChessMoveData move);

    void SwitchTurn();

    bool IsCheckmate(out GameOverData gameOverData);

    List<PieceData> CreateBoardSnapshot();
}
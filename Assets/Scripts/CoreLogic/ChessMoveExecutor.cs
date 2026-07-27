public class ChessMoveExecutor
{
    private readonly ChessBoard board;

    public ChessMoveExecutor(ChessBoard board)
    {
        this.board = board;
    }

    public void ApplyNormalMove(ChessMoveData move)
    {
        PieceData? pieceNullable = board.GetPieceAt(move.From);

        if (!pieceNullable.HasValue)
            return;

        PieceData piece = pieceNullable.Value;
        piece.Position = move.To;

        PromotePawnIfNeeded(ref piece);

        board.SetPiece(piece);
    }

    public PendingCaptureData CreatePendingCapture(ChessMoveData move)
    {
        PieceData? attackerNullable = board.GetPieceAt(move.From);
        PieceData? defenderNullable = board.GetPieceAt(move.To);

        if (!attackerNullable.HasValue || !defenderNullable.HasValue)
            return default;

        PieceData attacker = attackerNullable.Value;
        PieceData defender = defenderNullable.Value;

        return new PendingCaptureData(
            move,
            attacker.Id,
            defender.Id,
            attacker.Color,
            defender.Color
        );
    }

    public void ApplyCaptureMove(ChessMoveData move)
    {
        PieceData? attackerNullable = board.GetPieceAt(move.From);
        PieceData? defenderNullable = board.GetPieceAt(move.To);

        if (!attackerNullable.HasValue || !defenderNullable.HasValue)
            return;

        PieceData attacker = attackerNullable.Value;
        PieceData defender = defenderNullable.Value;

        defender.IsAlive = false;
        attacker.Position = move.To;

        PromotePawnIfNeeded(ref attacker);

        board.SetPiece(defender);
        board.SetPiece(attacker);
    }

    public void ApplyCaptureMove(PendingCaptureData pendingCapture)
    {
        ApplyCaptureMove(pendingCapture.Move);
    }

    public void BlockCapture(PendingCaptureData pendingCapture)
    {
        // Block thì bàn cờ giữ nguyên.
    }

    private void PromotePawnIfNeeded(ref PieceData piece)
    {
        if (piece.Type != PieceType.Pawn)
            return;

        if (piece.Color == PieceColor.White && piece.Position.Y == 7)
            piece.Type = PieceType.Queen;

        if (piece.Color == PieceColor.Black && piece.Position.Y == 0)
            piece.Type = PieceType.Queen;
    }
}
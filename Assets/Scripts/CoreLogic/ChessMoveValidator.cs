using UnityEngine;

public class ChessMoveValidator
{
    private readonly ChessBoard board;

    public ChessMoveValidator(ChessBoard board)
    {
        this.board = board;
    }

    public bool IsLegalMove(ChessMoveData move, PieceColor currentTurn)
    {
        if (!IsLegalMoveWithoutTurnCheck(move))
            return false;

        PieceData? piece =
            board.GetPieceAt(move.From);

        if (!piece.HasValue)
            return false;

        return piece.Value.Color == currentTurn;
    }

    public bool IsCaptureMove(ChessMoveData move)
    {
        PieceData? attackerNullable = board.GetPieceAt(move.From);
        PieceData? defenderNullable = board.GetPieceAt(move.To);

        if (!attackerNullable.HasValue || !defenderNullable.HasValue)
            return false;

        return attackerNullable.Value.Color != defenderNullable.Value.Color;
    }

    private bool IsValidByPieceRule(PieceData piece, BoardPosition from, BoardPosition to)
    {
        int dx = to.X - from.X;
        int dy = to.Y - from.Y;

        switch (piece.Type)
        {
            case PieceType.Pawn:
                return IsValidPawnMove(piece, from, to, dx, dy);

            case PieceType.Rook:
                return (dx == 0 || dy == 0) && IsPathClear(from, to);

            case PieceType.Bishop:
                return Mathf.Abs(dx) == Mathf.Abs(dy) && IsPathClear(from, to);

            case PieceType.Queen:
                return (dx == 0 || dy == 0 || Mathf.Abs(dx) == Mathf.Abs(dy))
                    && IsPathClear(from, to);

            case PieceType.Knight:
                return Mathf.Abs(dx) == 1 && Mathf.Abs(dy) == 2
                    || Mathf.Abs(dx) == 2 && Mathf.Abs(dy) == 1;

            case PieceType.King:
                return Mathf.Abs(dx) <= 1 && Mathf.Abs(dy) <= 1;

            default:
                return false;
        }
    }

    private bool IsValidPawnMove(
        PieceData piece,
        BoardPosition from,
        BoardPosition to,
        int dx,
        int dy)
    {
        int direction = piece.Color == PieceColor.White ? 1 : -1;
        int startRow = piece.Color == PieceColor.White ? 1 : 6;

        PieceData? targetNullable = board.GetPieceAt(to);

        if (dx == 0 && dy == direction && !targetNullable.HasValue)
            return true;

        if (dx == 0 && dy == 2 * direction && from.Y == startRow && !targetNullable.HasValue)
        {
            BoardPosition middle = new BoardPosition(
                from.X,
                (byte)(from.Y + direction)
            );

            return !board.GetPieceAt(middle).HasValue;
        }

        if (Mathf.Abs(dx) == 1 && dy == direction && targetNullable.HasValue)
            return targetNullable.Value.Color != piece.Color;

        return false;
    }

    private bool IsPathClear(BoardPosition from, BoardPosition to)
    {
        int stepX = System.Math.Sign(to.X - from.X);
        int stepY = System.Math.Sign(to.Y - from.Y);

        int x = from.X + stepX;
        int y = from.Y + stepY;

        while (x != to.X || y != to.Y)
        {
            BoardPosition checkPosition = new BoardPosition(
                (byte)x,
                (byte)y
            );

            if (board.GetPieceAt(checkPosition).HasValue)
                return false;

            x += stepX;
            y += stepY;
        }

        return true;
    }
    public bool IsLegalMoveWithoutTurnCheck(ChessMoveData move)
    {
        if (!move.IsValid())
            return false;

        if (move.From.X == move.To.X &&
            move.From.Y == move.To.Y)
            return false;

        PieceData? pieceNullable =
            board.GetPieceAt(move.From);

        if (!pieceNullable.HasValue)
            return false;

        PieceData piece = pieceNullable.Value;

        if (!piece.IsAlive)
            return false;

        PieceData? targetNullable =
            board.GetPieceAt(move.To);

        if (targetNullable.HasValue &&
            targetNullable.Value.Color == piece.Color)
            return false;

        return IsValidByPieceRule(
            piece,
            move.From,
            move.To
        );
    }
}
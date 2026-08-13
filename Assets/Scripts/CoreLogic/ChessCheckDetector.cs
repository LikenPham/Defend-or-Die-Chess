using System.Collections.Generic;

public class ChessCheckDetector
{
    private readonly ChessBoard board;
    private readonly ChessMoveValidator validator;

    public ChessCheckDetector(
        ChessBoard board,
        ChessMoveValidator validator)
    {
        this.board = board;
        this.validator = validator;
    }

    public bool IsKingInCheck(PieceColor kingColor)
    {
        PieceData? king = FindKing(kingColor);

        if (!king.HasValue)
            return false;

        PieceColor enemyColor =
            kingColor == PieceColor.White
                ? PieceColor.Black
                : PieceColor.White;

        List<PieceData> pieces =
            board.GetSnapshot();

        foreach (PieceData piece in pieces)
        {
            if (!piece.IsAlive)
                continue;

            if (piece.Color != enemyColor)
                continue;

            if (CanPieceAttack(
                piece,
                king.Value.Position))
            {
                return true;
            }
        }

        return false;
    }

    private bool CanPieceAttack(
        PieceData piece,
        BoardPosition target)
    {
        int dx =
            target.X - piece.Position.X;

        int dy =
            target.Y - piece.Position.Y;

        switch (piece.Type)
        {
            case PieceType.Pawn:
                int direction =
                    piece.Color == PieceColor.White
                        ? 1
                        : -1;

                return System.Math.Abs(dx) == 1
                    && dy == direction;

            case PieceType.Knight:
                return
                    System.Math.Abs(dx) == 1 &&
                    System.Math.Abs(dy) == 2
                    ||
                    System.Math.Abs(dx) == 2 &&
                    System.Math.Abs(dy) == 1;

            case PieceType.Bishop:
                return
                    System.Math.Abs(dx) ==
                    System.Math.Abs(dy)
                    &&
                    IsPathClear(
                        piece.Position,
                        target);

            case PieceType.Rook:
                return
                    (dx == 0 || dy == 0)
                    &&
                    IsPathClear(
                        piece.Position,
                        target);

            case PieceType.Queen:
                return
                    (
                        dx == 0 ||
                        dy == 0 ||
                        System.Math.Abs(dx) ==
                        System.Math.Abs(dy)
                    )
                    &&
                    IsPathClear(
                        piece.Position,
                        target);

            case PieceType.King:
                return
                    System.Math.Abs(dx) <= 1 &&
                    System.Math.Abs(dy) <= 1;

            default:
                return false;
        }
    }

    private bool IsPathClear(
        BoardPosition from,
        BoardPosition to)
    {
        int stepX =
            System.Math.Sign(
                to.X - from.X);

        int stepY =
            System.Math.Sign(
                to.Y - from.Y);

        int x = from.X + stepX;
        int y = from.Y + stepY;

        while (x != to.X || y != to.Y)
        {
            BoardPosition position =
                new BoardPosition(
                    (byte)x,
                    (byte)y);

            if (board.GetPieceAt(position).HasValue)
                return false;

            x += stepX;
            y += stepY;
        }

        return true;
    }

    private PieceData? FindKing(
        PieceColor color)
    {
        List<PieceData> pieces =
            board.GetSnapshot();

        foreach (PieceData piece in pieces)
        {
            if (!piece.IsAlive)
                continue;

            if (piece.Color == color &&
                piece.Type == PieceType.King)
            {
                return piece;
            }
        }

        return null;
    }
}
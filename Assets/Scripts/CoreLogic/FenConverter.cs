using System.Collections.Generic;
using System.Text;

public static class FenConverter
{
    public static string CreateFen(List<PieceData> pieces, PieceColor currentTurn)
    {
        StringBuilder fen = new StringBuilder();

        for (int y = 7; y >= 0; y--)
        {
            int emptyCount = 0;

            for (int x = 0; x < 8; x++)
            {
                PieceData? piece = GetPieceAt(pieces, x, y);

                if (!piece.HasValue)
                {
                    emptyCount++;
                    continue;
                }

                if (emptyCount > 0)
                {
                    fen.Append(emptyCount);
                    emptyCount = 0;
                }

                fen.Append(GetFenChar(piece.Value));
            }

            if (emptyCount > 0)
                fen.Append(emptyCount);

            if (y > 0)
                fen.Append('/');
        }

        fen.Append(currentTurn == PieceColor.White ? " w " : " b ");

        // Tạm thời chưa xử lý nhập thành
        fen.Append("- ");

        // Tạm thời chưa xử lý en passant
        fen.Append("- ");

        // Halfmove clock
        fen.Append("0 ");

        // Fullmove number
        fen.Append("1");

        return fen.ToString();
    }

    private static PieceData? GetPieceAt(List<PieceData> pieces, int x, int y)
    {
        foreach (PieceData piece in pieces)
        {
            if (piece.IsAlive && piece.Position.X == x && piece.Position.Y == y)
                return piece;
        }

        return null;
    }

    private static char GetFenChar(PieceData piece)
    {
        char c = ' ';

        switch (piece.Type)
        {
            case PieceType.King:
                c = 'k';
                break;

            case PieceType.Queen:
                c = 'q';
                break;

            case PieceType.Rook:
                c = 'r';
                break;

            case PieceType.Bishop:
                c = 'b';
                break;

            case PieceType.Knight:
                c = 'n';
                break;

            case PieceType.Pawn:
                c = 'p';
                break;
        }

        if (piece.Color == PieceColor.White)
            c = char.ToUpper(c);

        return c;
    }
}
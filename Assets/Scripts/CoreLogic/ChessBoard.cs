using System.Collections.Generic;

public class ChessBoard
{
    private readonly List<PieceData> pieces = new List<PieceData>();

    public void SetupBoard()
    {
        pieces.Clear();

        byte id = 0;

        CreateBackRank(PieceColor.White, 0, ref id);
        CreatePawns(PieceColor.White, 1, ref id);

        CreateBackRank(PieceColor.Black, 7, ref id);
        CreatePawns(PieceColor.Black, 6, ref id);
    }

    private void CreateBackRank(PieceColor color, byte y, ref byte id)
    {
        AddPiece(++id, PieceType.Rook, color, 0, y);
        AddPiece(++id, PieceType.Knight, color, 1, y);
        AddPiece(++id, PieceType.Bishop, color, 2, y);
        AddPiece(++id, PieceType.Queen, color, 3, y);
        AddPiece(++id, PieceType.King, color, 4, y);
        AddPiece(++id, PieceType.Bishop, color, 5, y);
        AddPiece(++id, PieceType.Knight, color, 6, y);
        AddPiece(++id, PieceType.Rook, color, 7, y);
    }

    private void CreatePawns(PieceColor color, byte y, ref byte id)
    {
        for (int x = 0; x < 8; x++)
        {
            AddPiece(++id, PieceType.Pawn, color, (byte)x, y);
        }
    }

    private void AddPiece(byte id, PieceType type, PieceColor color, byte x, byte y)
    {
        pieces.Add(new PieceData(
            id,
            type,
            color,
            new BoardPosition(x, y),
            true
        ));
    }

    public List<PieceData> GetSnapshot()
    {
        return new List<PieceData>(pieces);
    }

    public PieceData? GetPieceAt(BoardPosition position)
    {
        foreach (PieceData piece in pieces)
        {
            if (piece.IsAlive && piece.Position.Equals(position))
                return piece;
        }

        return null;
    }

    public PieceData? GetPieceById(byte id)
    {
        foreach (PieceData piece in pieces)
        {
            if (piece.Id == id)
                return piece;
        }

        return null;
    }

    public int GetPieceIndexById(byte id)
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].Id == id)
                return i;
        }

        return -1;
    }
    public void SetPiece(PieceData piece)
    {
        int index = GetPieceIndexById(piece.Id);

        if (index >= 0)
            pieces[index] = piece;
    }

    public bool IsKingAlive(PieceColor color)
    {
        foreach (PieceData piece in pieces)
        {
            if (piece.IsAlive && piece.Color == color && piece.Type == PieceType.King)
                return true;
        }

        return false;
    }

    public byte GetKingId(PieceColor color)
    {
        foreach (PieceData piece in pieces)
        {
            if (piece.Color == color && piece.Type == PieceType.King)
                return piece.Id;
        }

        return 0;
    }
    public ChessBoard Clone()
    {
        ChessBoard clone = new ChessBoard();

        foreach (PieceData piece in pieces)
        {
            clone.pieces.Add(piece);
        }

        return clone;
    }
}

using Unity.Netcode;

public struct PieceData : INetworkSerializable
{
    public byte Id;
    public PieceType Type;
    public PieceColor Color;
    public BoardPosition Position;
    public bool IsAlive;

    public PieceData(
        byte id,
        PieceType type,
        PieceColor color,
        BoardPosition position,
        bool isAlive)
    {
        Id = id;
        Type = type;
        Color = color;
        Position = position;
        IsAlive = isAlive;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Id);
        serializer.SerializeValue(ref Type);
        serializer.SerializeValue(ref Color);
        serializer.SerializeValue(ref Position);
        serializer.SerializeValue(ref IsAlive);
    }
}
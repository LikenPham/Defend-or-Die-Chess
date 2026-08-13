using Unity.Netcode;

public struct BoardPosition : INetworkSerializable
{
    public byte X;
    public byte Y;

    public BoardPosition(byte x, byte y)
    {
        X = x;
        Y = y;
    }

    public bool IsValid()
    {
        return X < 8 && Y < 8;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref X);
        serializer.SerializeValue(ref Y);
    }
}
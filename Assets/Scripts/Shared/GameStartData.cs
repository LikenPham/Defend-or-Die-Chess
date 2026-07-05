using Unity.Netcode;

public struct GameStartData : INetworkSerializable
{
    public ulong WhiteClientId;
    public ulong BlackClientId;

    public GameStartData(ulong whiteClientId, ulong blackClientId)
    {
        WhiteClientId = whiteClientId;
        BlackClientId = blackClientId;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref WhiteClientId);
        serializer.SerializeValue(ref BlackClientId);
    }
}
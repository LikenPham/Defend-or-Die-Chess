using Unity.Netcode;
using UnityEngine;

public struct ChessMoveData : INetworkSerializable
{
    public BoardPosition From;
    public BoardPosition To;

    public ChessMoveData(BoardPosition from, BoardPosition to)
    {
        From = from;
        To = to;
    }

    public bool IsValid()
    {
        return From.IsValid() && To.IsValid();
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref From);
        serializer.SerializeValue(ref To);
    }
}

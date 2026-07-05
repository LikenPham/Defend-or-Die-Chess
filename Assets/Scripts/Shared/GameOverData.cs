using Unity.Netcode;

public struct GameOverData : INetworkSerializable
{
    public GameResult Result;
    public PieceColor WinnerColor;
    public byte CheckmatedKingId;

    public GameOverData(
        GameResult result,
        PieceColor winnerColor,
        byte checkmatedKingId)
    {
        Result = result;
        WinnerColor = winnerColor;
        CheckmatedKingId = checkmatedKingId;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref Result);
        serializer.SerializeValue(ref WinnerColor);
        serializer.SerializeValue(ref CheckmatedKingId);
    }
}
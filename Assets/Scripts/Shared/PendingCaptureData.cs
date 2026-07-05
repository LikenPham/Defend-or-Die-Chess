using Unity.Netcode;

public struct PendingCaptureData : INetworkSerializable
{
    public ChessMoveData Move;

    public byte AttackerPieceId;
    public byte DefenderPieceId;

    public PieceColor AttackerColor;
    public PieceColor DefenderColor;

    public PendingCaptureData(
        ChessMoveData move,
        byte attackerPieceId,
        byte defenderPieceId,
        PieceColor attackerColor,
        PieceColor defenderColor)
    {
        Move = move;
        AttackerPieceId = attackerPieceId;
        DefenderPieceId = defenderPieceId;
        AttackerColor = attackerColor;
        DefenderColor = defenderColor;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        Move.NetworkSerialize(serializer);

        serializer.SerializeValue(ref AttackerPieceId);
        serializer.SerializeValue(ref DefenderPieceId);

        serializer.SerializeValue(ref AttackerColor);
        serializer.SerializeValue(ref DefenderColor);
    }
}
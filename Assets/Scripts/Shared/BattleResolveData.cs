using Unity.Netcode;

public struct BattleResolveData : INetworkSerializable
{
    public ChessMoveData Move;

    public byte AttackerPieceId;
    public byte DefenderPieceId;

    public BattleChoice AttackerChoice;
    public BattleChoice DefenderChoice;
    public BattleResult Result;

    public BattleResolveData(
        ChessMoveData move,
        byte attackerPieceId,
        byte defenderPieceId,
        BattleChoice attackerChoice,
        BattleChoice defenderChoice,
        BattleResult result)
    {
        Move = move;
        AttackerPieceId = attackerPieceId;
        DefenderPieceId = defenderPieceId;
        AttackerChoice = attackerChoice;
        DefenderChoice = defenderChoice;
        Result = result;
    }

    public bool IsHit()
    {
        return Result == BattleResult.Hit;
    }

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        Move.NetworkSerialize(serializer);

        serializer.SerializeValue(ref AttackerPieceId);
        serializer.SerializeValue(ref DefenderPieceId);

        serializer.SerializeValue(ref AttackerChoice);
        serializer.SerializeValue(ref DefenderChoice);
        serializer.SerializeValue(ref Result);
    }
}
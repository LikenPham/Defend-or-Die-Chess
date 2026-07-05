public static class BattleResolver
{
    public static BattleResult Resolve(BattleChoice attackerChoice, BattleChoice defenderChoice)
    {
        if (attackerChoice == BattleChoice.None || defenderChoice == BattleChoice.None)
            return BattleResult.None;

        return attackerChoice != defenderChoice
            ? BattleResult.Hit
            : BattleResult.Block;
    }
}
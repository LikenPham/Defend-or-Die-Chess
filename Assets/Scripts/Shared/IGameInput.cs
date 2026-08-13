public interface IGameInput
{
    void TryMove(BoardPosition from, BoardPosition to);

    void SubmitBattleChoice(BattleChoice choice);
}
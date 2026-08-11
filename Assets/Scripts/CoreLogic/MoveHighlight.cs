using UnityEngine;

public class MoveHighlight : MonoBehaviour
{
    public BoardPosition BoardPosition { get; private set; }

    public void Initialize(BoardPosition position)
    {
        BoardPosition = position;
    }
}
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance;

    [SerializeField] private Transform cellOrigin;
    [SerializeField] private float cellSize = 1f;

    private void Awake()
    {
        Instance = this;
    }

    public Vector3 GetWorldPosition(BoardPosition position)
    {
        return cellOrigin.position +
               new Vector3(
                   position.X * cellSize,
                   0,
                   position.Y * cellSize
               );
    }

    public BoardPosition GetBoardPosition(Vector3 worldPosition)
    {
        byte x = (byte)Mathf.RoundToInt(
            (worldPosition.x - cellOrigin.position.x) / cellSize);

        byte y = (byte)Mathf.RoundToInt(
            (worldPosition.z - cellOrigin.position.z) / cellSize);

        return new BoardPosition(x, y);
    }
}
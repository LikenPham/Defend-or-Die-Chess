using UnityEngine;

public class PieceView : MonoBehaviour
{
    public byte PieceId { get; private set; }
    public PieceType PieceType { get; private set; }
    public PieceColor PieceColor { get; private set; }

    public void Initialize(PieceData data)
    {
        PieceId = data.Id;
        PieceType = data.Type;
        PieceColor = data.Color;
    }
    public void UpdatePieceType(PieceType newType)
    {
        PieceType = newType;
    }
}

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Cầu nối giữa NetworkGameController và ChessGameService hiện tại.
///
/// ChessGameService đang tự đổi lượt trong ApplyNormalMove/ApplyCaptureMove,
/// trong khi NetworkGameController cũng gọi SwitchTurn sau khi xử lý xong.
/// Adapter này ngăn việc đổi lượt hai lần mà không sửa code gameplay.
/// </summary>
public sealed class ChessGameServiceNetworkAdapter
    : MonoBehaviour, IGameplayService
{
    [SerializeField] private ChessGameService chessGameService;

    // Đánh dấu gameplay đã tự đổi lượt trong lần Apply gần nhất.
    private bool turnAlreadySwitchedByApply;

    private void Awake()
    {
        if (chessGameService == null)
        {
            Debug.LogError(
                "[ChessGameServiceNetworkAdapter] " +
                "ChessGameService is not assigned."
            );
        }
    }

    public PieceColor CurrentTurnColor
    {
        get
        {
            return chessGameService != null
                ? chessGameService.CurrentTurnColor
                : PieceColor.None;
        }
    }

    public bool IsLegalMove(ChessMoveData move)
    {
        if (chessGameService == null)
            return false;

        bool result = chessGameService.IsLegalMove(move);

        Debug.Log(
            $"[GameplayAdapter] IsLegalMove " +
            $"({move.From.X},{move.From.Y}) -> " +
            $"({move.To.X},{move.To.Y}) = {result}"
        );

        return result;
    }

    public bool IsCaptureMove(ChessMoveData move)
    {
        if (chessGameService == null)
            return false;

        bool result = chessGameService.IsCaptureMove(move);

        Debug.Log(
            $"[GameplayAdapter] IsCaptureMove = {result}"
        );

        return result;
    }

    public PendingCaptureData CreatePendingCapture(
        ChessMoveData move)
    {
        if (chessGameService == null)
            return default;

        PendingCaptureData data =
            chessGameService.CreatePendingCapture(move);

        Debug.Log(
            $"[GameplayAdapter] Pending capture created. " +
            $"Attacker={data.AttackerPieceId}, " +
            $"Defender={data.DefenderPieceId}"
        );

        return data;
    }

    public void ApplyNormalMove(ChessMoveData move)
    {
        if (chessGameService == null)
            return;

        chessGameService.ApplyNormalMove(move);

        // ChessGameService hiện tại đã tự SwitchTurn trong hàm trên.
        turnAlreadySwitchedByApply = true;

        Debug.Log("[GameplayAdapter] Normal move applied.");
    }

    public void ApplyCaptureMove(ChessMoveData move)
    {
        if (chessGameService == null)
            return;

        chessGameService.ApplyCaptureMove(move);

        // ChessGameService hiện tại đã tự SwitchTurn trong hàm trên.
        turnAlreadySwitchedByApply = true;

        Debug.Log("[GameplayAdapter] Capture move applied.");
    }

    public void SwitchTurn()
    {
        if (chessGameService == null)
            return;

        // NetworkGameController gọi SwitchTurn sau Apply.
        // Nếu gameplay đã tự đổi rồi thì bỏ qua để tránh đổi hai lần.
        if (turnAlreadySwitchedByApply)
        {
            turnAlreadySwitchedByApply = false;

            Debug.Log(
                "[GameplayAdapter] Skip SwitchTurn because " +
                "ChessGameService already switched turn."
            );

            return;
        }

        // Trường hợp battle bị Block:
        // không có ApplyCaptureMove nên gameplay chưa đổi lượt.
        chessGameService.SwitchTurn();

        Debug.Log(
            "[GameplayAdapter] SwitchTurn delegated to ChessGameService."
        );
    }

    public bool IsCheckmate(
        out GameOverData gameOverData)
    {
        if (chessGameService == null)
        {
            gameOverData = default;
            return false;
        }

        return chessGameService.IsCheckmate(
            out gameOverData
        );
    }

    public List<PieceData> CreateBoardSnapshot()
    {
        if (chessGameService == null)
            return new List<PieceData>();

        return chessGameService.CreateBoardSnapshot();
    }
}
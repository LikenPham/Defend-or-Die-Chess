using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ChessGameService : MonoBehaviour, IGameplayService
{
    private ChessBoard board;
    private ChessMoveValidator validator;
    private ChessMoveExecutor executor;
    private StockfishAIService stockfishAI;

    private PieceColor currentTurn = PieceColor.White;
    private bool stockfishReady;

    public PieceColor CurrentTurnColor => currentTurn;
    public bool IsStockfishReady => stockfishReady;

    private void Awake()
    {
        board = new ChessBoard();
        validator = new ChessMoveValidator(board);
        executor = new ChessMoveExecutor(board);
        stockfishAI = new StockfishAIService();

        StartNewGame();

        string enginePath = Path.Combine(
            Application.streamingAssetsPath,
            "stockfish.exe"
        );

        stockfishReady = stockfishAI.StartEngine(enginePath);

        if (!stockfishReady)
        {
            Debug.LogError(
                "ChessGameService: Stockfish could not be initialized."
            );
        }
    }

    private void Start()
    {
    }

    private void OnDestroy()
    {
        stockfishAI?.StopEngine();
    }

    public void StartNewGame()
    {
        board.SetupBoard();
        currentTurn = PieceColor.White;
    }

    public List<PieceData> CreateBoardSnapshot()
    {
        return board.GetSnapshot();
    }
    public PieceData? GetPieceById(byte id)
    {
        return board.GetPieceById(id);
    }
    public PieceData? GetPieceAt(BoardPosition position)
    {
        return board.GetPieceAt(position);
    }
    public bool MovePiece(ChessMoveData move)
    {
        if (!IsLegalMove(move))
        {
            Debug.Log("Illegal move.");
            return false;
        }

        if (IsCaptureMove(move))
            ApplyCaptureMove(move);
        else
            ApplyNormalMove(move);

        return true;
    }
    public bool IsLegalMove(ChessMoveData move)
    {
        return validator.IsLegalMove(move, currentTurn);
    }

    public bool IsCaptureMove(ChessMoveData move)
    {
        return validator.IsCaptureMove(move);
    }

    public PendingCaptureData CreatePendingCapture(ChessMoveData move)
    {
        return executor.CreatePendingCapture(move);
    }

    public void ApplyNormalMove(ChessMoveData move)
    {
        executor.ApplyNormalMove(move);
        SwitchTurn();
    }

    public void ApplyCaptureMove(ChessMoveData move)
    {
        PendingCaptureData pendingCapture = executor.CreatePendingCapture(move);

        if (pendingCapture.Equals(default(PendingCaptureData)))
        {
            Debug.LogWarning("ApplyCaptureMove failed: pendingCapture is default.");
            return;
        }

        executor.ApplyCaptureMove(pendingCapture);
        SwitchTurn();
    }

    public void ApplyCaptureMove(PendingCaptureData pendingCapture)
    {
        if (pendingCapture.Equals(default(PendingCaptureData)))
        {
            Debug.LogWarning("ApplyCaptureMove failed: pendingCapture is default.");
            return;
        }

        executor.ApplyCaptureMove(pendingCapture);
        SwitchTurn();
    }

    public void BlockCapture(PendingCaptureData pendingCapture)
    {
        executor.BlockCapture(pendingCapture);
        SwitchTurn();
    }

    public ChessMoveData ChooseStockfishMove(PieceColor aiColor, int depth = 5)
    {
        if (!stockfishReady)
        {
            Debug.LogError(
                "Cannot choose Stockfish move because engine is not ready."
            );

            return default;
        }

        string fen = FenConverter.CreateFen(
            CreateBoardSnapshot(),
            aiColor
        );

        return stockfishAI.GetBestMove(fen, depth);
    }

    public BattleChoice ChooseAIBattleChoice()
    {
        return Random.value < 0.5f
            ? BattleChoice.Left
            : BattleChoice.Right;
    }

    public bool IsGameOver()
    {
        return !board.IsKingAlive(PieceColor.White)
            || !board.IsKingAlive(PieceColor.Black);
    }

    public bool IsCheckmate(out GameOverData gameOverData)
    {
        bool whiteKingAlive = board.IsKingAlive(PieceColor.White);
        bool blackKingAlive = board.IsKingAlive(PieceColor.Black);

        if (!whiteKingAlive)
        {
            gameOverData = new GameOverData(
                GameResult.BlackWin,
                PieceColor.Black,
                board.GetKingId(PieceColor.White)
            );

            return true;
        }

        if (!blackKingAlive)
        {
            gameOverData = new GameOverData(
                GameResult.WhiteWin,
                PieceColor.White,
                board.GetKingId(PieceColor.Black)
            );

            return true;
        }

        gameOverData = default;
        return false;
    }

    public void SwitchTurn()
    {
        currentTurn = currentTurn == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;
    }
}
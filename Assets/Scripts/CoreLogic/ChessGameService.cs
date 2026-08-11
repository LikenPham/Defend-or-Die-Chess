using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ChessGameService : MonoBehaviour, IGameplayService
{
    private ChessBoard board;
    private ChessMoveValidator validator;
    private ChessMoveExecutor executor;
    private StockfishAIService stockfishAI;
    private ChessCheckDetector checkDetector;

    private PieceColor currentTurn = PieceColor.White;
    private bool stockfishReady;

    private bool waitingForPromotion;
    private byte promotionPieceId;

    private bool gameOver;
    public bool IsGameOverState => gameOver;

    public bool IsWaitingForPromotion => waitingForPromotion;
    public byte PromotionPieceId => promotionPieceId;

    public System.Action<PieceData> OnPromotionRequired;
    public System.Action<GameOverData> OnCheckmate;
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
        checkDetector = new ChessCheckDetector(board, validator);
    }

    private void OnDestroy()
    {
        stockfishAI?.StopEngine();
    }

    public void StartNewGame()
    {
        board.SetupBoard();
        currentTurn = PieceColor.White;

        waitingForPromotion = false;
        promotionPieceId = 0;
        gameOver = false;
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
        if (gameOver)
        {
            Debug.Log("Game is over.");
            return false;
        }

        if (waitingForPromotion)
        {
            Debug.Log("Waiting for promotion.");
            return false;
        }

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
    public bool MovePiece( ChessMoveData move, out PendingCaptureData pendingCapture)
    {
        pendingCapture = default;

        if (gameOver)
        {
            Debug.Log("Game is over.");
            return false;
        }

        if (waitingForPromotion)
        {
            Debug.Log("Waiting for promotion.");
            return false;
        }

        if (!IsLegalMove(move))
        {
            Debug.Log("Illegal move.");
            return false;
        }

        if (IsCaptureMove(move))
        {
            pendingCapture = CreatePendingCapture(move);

            if (pendingCapture.Equals(
                default(PendingCaptureData)))
            {
                Debug.LogWarning(
                    "Cannot create PendingCaptureData."
                );

                return false;
            }

            ApplyCaptureMove(pendingCapture);
        }
        else
        {
            ApplyNormalMove(move);
        }

        return true;
    }
    public bool IsLegalMove(ChessMoveData move)
    {
        if (!validator.IsLegalMove(move, currentTurn))
            return false;

        if (WouldLeaveKingInCheck(move, currentTurn))
            return false;

        return true;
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

        if (IsPromotionMoveAfterMove(move))
        {
            StartPromotion(move.To);
            return;
        }

        SwitchTurn();
        CheckAfterMove();
    }

    public void ApplyCaptureMove(ChessMoveData move)
    {
        PendingCaptureData pendingCapture =
        executor.CreatePendingCapture(move);

        if (pendingCapture.Equals(default(PendingCaptureData)))
        {
            Debug.LogWarning(
                "ApplyCaptureMove failed: pendingCapture is default."
            );

            return;
        }

        executor.ApplyCaptureMove(pendingCapture);

        // Kiểm tra Promotion sau khi ăn quân
        if (IsPromotionMoveAfterMove(move))
        {
            StartPromotion(move.To);
            return;
        }

        SwitchTurn();
        CheckAfterMove();
    }

    public void ApplyCaptureMove(PendingCaptureData pendingCapture)
    {
        if (pendingCapture.Equals(default(PendingCaptureData)))
        {
            Debug.LogWarning("ApplyCaptureMove failed: pendingCapture is default.");
            return;
        }

        executor.ApplyCaptureMove(pendingCapture);

        if (IsPromotionMoveAfterMove(pendingCapture.Move))
        {
            StartPromotion(pendingCapture.Move.To);
            return;
        }

        SwitchTurn();
        CheckAfterMove();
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
        return IsCheckmateForPlayer(
            currentTurn,
            out gameOverData
        );

    }

    public void SwitchTurn()
    {
        currentTurn = currentTurn == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;
    }
    public bool IsPromotionMove(ChessMoveData move)
    {
        PieceData? piece =
            board.GetPieceAt(move.From);

        if (!piece.HasValue)
            return false;

        if (piece.Value.Type != PieceType.Pawn)
            return false;

        if (piece.Value.Color == PieceColor.White && move.To.Y == 7)
            return true;

        if (piece.Value.Color == PieceColor.Black && move.To.Y == 0)
            return true;

        return false;
    }
    private bool IsPromotionMoveAfterMove(ChessMoveData move)
    {
        PieceData? piece =
        board.GetPieceAt(move.To);

        if (!piece.HasValue)
            return false;

        if (piece.Value.Type != PieceType.Pawn)
            return false;

        if (piece.Value.Color == PieceColor.White &&
            piece.Value.Position.Y == 7)
        {
            return true;
        }

        if (piece.Value.Color == PieceColor.Black &&
            piece.Value.Position.Y == 0)
        {
            return true;
        }

        return false;
    }
    public bool Promote(PromotionChoice choice)
    {
        if (!waitingForPromotion)
            return false;

        PieceData? piece =
            board.GetPieceById(promotionPieceId);

        if (!piece.HasValue)
            return false;

        PieceData promotedPiece =
            piece.Value;

        switch (choice)
        {
            case PromotionChoice.Queen:
                promotedPiece.Type = PieceType.Queen;
                break;

            case PromotionChoice.Rook:
                promotedPiece.Type = PieceType.Rook;
                break;

            case PromotionChoice.Bishop:
                promotedPiece.Type = PieceType.Bishop;
                break;

            case PromotionChoice.Knight:
                promotedPiece.Type = PieceType.Knight;
                break;

            default:
                return false;
        }

        board.SetPiece(promotedPiece);

        waitingForPromotion = false;
        promotionPieceId = 0;

        SwitchTurn();
        CheckAfterMove();

        return true;
    }
    private void StartPromotion(BoardPosition position)
    {
        PieceData? piece =
        board.GetPieceAt(position);

        if (!piece.HasValue)
            return;

        waitingForPromotion = true;
        promotionPieceId = piece.Value.Id;

        OnPromotionRequired?.Invoke(piece.Value);
    }
    private void CheckAfterMove()
    {
        PieceColor playerToCheck = currentTurn;

        bool inCheck =
            checkDetector.IsKingInCheck(playerToCheck);

        if (!inCheck)
            return;

        Debug.Log(
            playerToCheck == PieceColor.White
                ? "♔ WHITE KING IS IN CHECK!"
                : "♚ BLACK KING IS IN CHECK!"
        );

        if (IsCheckmateForPlayer(
            playerToCheck,
            out GameOverData gameOverData))
        {
            gameOver = true;

            Debug.Log(
                "CHECKMATE! Winner = " +
                gameOverData.WinnerColor
            );

            OnCheckmate?.Invoke(gameOverData);
        }
    }
    public bool IsCurrentPlayerInCheck()
    {
        return checkDetector.IsKingInCheck(
            currentTurn
        );
    }
    public bool IsPlayerInCheck(PieceColor color)
    {
        return checkDetector.IsKingInCheck(color);
    }
    private bool WouldLeaveKingInCheck(ChessMoveData move, PieceColor playerColor)
    {
        ChessBoard simulationBoard =
         board.Clone();

        PieceData? movingPiece =
            simulationBoard.GetPieceAt(move.From);

        if (!movingPiece.HasValue)
            return true;

        PieceData moving =
            movingPiece.Value;

        PieceData? targetPiece =
            simulationBoard.GetPieceAt(move.To);

        if (targetPiece.HasValue)
        {
            PieceData captured =
                targetPiece.Value;

            captured.IsAlive = false;

            simulationBoard.SetPiece(captured);
        }

        moving.Position =
            move.To;

        simulationBoard.SetPiece(moving);

        ChessMoveValidator simulationValidator =
            new ChessMoveValidator(
                simulationBoard);

        ChessCheckDetector simulationDetector =
            new ChessCheckDetector(
                simulationBoard,
                simulationValidator);

        return simulationDetector.IsKingInCheck(
            playerColor);
    }
    public bool IsCheckmateForPlayer(
    PieceColor playerColor,
    out GameOverData gameOverData)
    {
        gameOverData = default;

        // Người chơi phải đang bị chiếu
        if (!checkDetector.IsKingInCheck(playerColor))
            return false;

        List<PieceData> pieces = board.GetSnapshot();

        // Thử tất cả quân của người đang bị chiếu
        foreach (PieceData piece in pieces)
        {
            if (!piece.IsAlive)
                continue;

            if (piece.Color != playerColor)
                continue;

            // Thử đi quân này tới tất cả 64 ô
            for (byte x = 0; x < 8; x++)
            {
                for (byte y = 0; y < 8; y++)
                {
                    BoardPosition target =
                        new BoardPosition(x, y);

                    ChessMoveData move =
                        new ChessMoveData(
                            piece.Position,
                            target
                        );

                    // Không đúng luật quân cờ
                    if (!validator.IsLegalMoveWithoutTurnCheck(move))
                        continue;

                    // Nếu đi nước này mà vua vẫn bị chiếu
                    // thì nước đó không giúp thoát chiếu
                    if (WouldLeaveKingInCheck(
                        move,
                        playerColor))
                    {
                        continue;
                    }

                    // Có ít nhất một nước thoát chiếu
                    return false;
                }
            }
        }

        // Không còn nước nào thoát chiếu => CHECKMATE

        PieceColor winner =
            playerColor == PieceColor.White
                ? PieceColor.Black
                : PieceColor.White;

        byte kingId =
            board.GetKingId(playerColor);

        gameOverData = new GameOverData(
            playerColor == PieceColor.White
                ? GameResult.BlackWin
                : GameResult.WhiteWin,

            winner,
            kingId
        );

        return true;
    }
}
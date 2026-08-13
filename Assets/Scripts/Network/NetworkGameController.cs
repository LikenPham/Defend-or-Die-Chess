using System;
using Unity.Netcode;
using UnityEngine;

public class NetworkGameController : NetworkBehaviour, IGameInput
{
    [Header("Gameplay Service")]
    [SerializeField] private MonoBehaviour gameplayServiceBehaviour;
    [SerializeField] private MultiplayerSessionManager sessionManager;

    private IGameplayService gameService;

    public event Action<GameStartData> OnGameStarted;
    public event Action<ChessMoveData> OnMoveApplied;
    public event Action<PendingCaptureData> OnBattleStarted;
    public event Action<BattleResolveData> OnBattleResolved;
    public event Action<PlayerSide> OnTurnChanged;
    public event Action<GameOverData> OnGameOver;

    private bool hasGameStarted;

    private ulong whiteClientId;
    private ulong blackClientId;

    private PendingCaptureData pendingCapture;
    private bool hasPendingCapture;
    private bool isLeavingSession;

    private BattleChoice attackerChoice = BattleChoice.None;
    private BattleChoice defenderChoice = BattleChoice.None;

    private bool hasAttackerChosen;
    private bool hasDefenderChosen;

    public NetworkVariable<PlayerSide> CurrentTurn = new NetworkVariable<PlayerSide>(
        PlayerSide.White,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public NetworkVariable<MatchState> State = new NetworkVariable<MatchState>(
        MatchState.WaitingForPlayers,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Awake()
    {
        TryResolveGameplayService();
    }

    private void OnEnable()
    {
        if (sessionManager != null)
        {
            sessionManager.OnSessionLeft += HandleSessionLeft;
        }
    }

    private void OnDisable()
    {
        if (sessionManager != null)
        {
            sessionManager.OnSessionLeft -= HandleSessionLeft;
        }
    }

    public void BeginSessionLeave()
    {
        isLeavingSession = true;

        Debug.Log(
            "[NetworkGameController] Session leave started. " +
            "Disconnect callbacks will be ignored."
        );
    }

    public void HandleLocalLeave()
    {
        if (!IsServer)
            return;

        if (!hasGameStarted)
            return;

        if (State.Value == MatchState.GameOver)
            return;

        ulong localClientId = NetworkManager.Singleton.LocalClientId;

        if (localClientId == whiteClientId)
        {
            Debug.Log(
                "[NetworkGameController] White is leaving. Black wins."
            );

            ForceGameOver(
                GameResult.BlackWin,
                PieceColor.Black
            );
        }
    }

    private void HandleSessionLeft()
    {
        Debug.Log(
            "[NetworkGameController] Session left. " +
            "Resetting match state."
        );

        ResetMatchState();
    }

    public override void OnNetworkSpawn()
    {
        TryResolveGameplayService();

        if (!IsServer)
            return;

        Debug.Log("[NetworkGameController] OnNetworkSpawn -> resetting match state.");

        ResetMatchState();

        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnected;

        TryStartGameIfReady();
    }

    public override void OnNetworkDespawn()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (NetworkManager.Singleton != null && IsServer)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnected;
        }

        ResetMatchState();
    }

    private bool TryResolveGameplayService()
    {
        if (gameService != null)
            return true;

        if (gameplayServiceBehaviour == null)
        {
            Debug.LogError("[NetworkGameController] Gameplay Service Behaviour is not assigned in Inspector.");
            return false;
        }

        gameService = gameplayServiceBehaviour as IGameplayService;

        if (gameService == null)
        {
            Debug.LogError("[NetworkGameController] Assigned Gameplay Service does not implement IGameplayService.");
            return false;
        }

        Debug.Log("[NetworkGameController] Gameplay service resolved successfully.");
        return true;
    }

    private void HandleClientConnected(ulong clientId)
    {
        int count = NetworkManager.Singleton.ConnectedClientsIds.Count;

        Debug.Log(
        $"[NetworkGameController] Client connected: " +
        $"ClientId={clientId}, " +
        $"CurrentConnectedCount={count}"
    );

        TryStartGameIfReady();
    }

    private void HandleClientDisconnected(ulong clientId)
    {
        if (!IsServer)
            return;

        ulong localClientId = NetworkManager.Singleton.LocalClientId;

        int connectedCount =
        NetworkManager.Singleton.ConnectedClientsIds.Count;

        Debug.Log(
        $"[NetworkGameController] Client disconnected. " +
        $"DisconnectedClient={clientId}, " +
        $"LocalClient={localClientId}, " +
        $"ConnectedCount={connectedCount}, " +
        $"HasGameStarted={hasGameStarted}, " +
        $"State={State.Value}, " +
        $"IsServer={IsServer}, " +
        $"WhiteClient={whiteClientId}, " +
        $"BlackClient={blackClientId}"
    );

        if (isLeavingSession)
        {
            Debug.Log(
                "[NetworkGameController] Ignoring disconnect because " +
                "the local session is being left."
            );

            return;
        }

        if (!hasGameStarted)
        {
            Debug.Log("[NetworkGameController] Disconnect ignored. Game has not started yet.");
            return;
        }

        if (State.Value == MatchState.GameOver)
        {
            Debug.Log("[NetworkGameController] Disconnect ignored. Game is already over.");
            return;
        }

        if (clientId == whiteClientId)
        {
            Debug.Log("[NetworkGameController] White disconnected. Black wins.");
            ForceGameOver(GameResult.BlackWin, PieceColor.Black);
            return;
        }

        if (clientId == blackClientId)
        {
            Debug.Log("[NetworkGameController] Black disconnected. White wins.");
            ForceGameOver(GameResult.WhiteWin, PieceColor.White);
            return;
        }

        Debug.Log("[NetworkGameController] Disconnected client was not White or Black. Ignored.");
    }

    private void TryStartGameIfReady()
    {
        if (!IsServer)
            return;

        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("[NetworkGameController] Cannot start game. NetworkManager is null.");
            return;
        }

        int connectedCount = NetworkManager.Singleton.ConnectedClientsIds.Count;

        Debug.Log(
        $"[NetworkGameController] TryStartGameIfReady. " +
        $"ConnectedCount={connectedCount}, " +
        $"HasGameStarted={hasGameStarted}, " +
        $"State={State.Value}"
    );

        if (connectedCount < 2)
        {
            Debug.Log($"[NetworkGameController] Waiting for players. Connected={connectedCount}/2");
            return;
        }

        // Nếu đây là trận cũ đã kết thúc,
        // cho phép bắt đầu một trận mới.
        if (State.Value == MatchState.GameOver)
        {
            Debug.Log(
                "[NetworkGameController] Previous game is over. " +
                "A previous game has ended and both players are connected again. " +
            "Resetting state for a new game."
            );

            ResetMatchState();
        }

        // Sau khi reset, nếu vẫn đang active thì không start lại.
        if (hasGameStarted)
        {
            Debug.Log(
                "[NetworkGameController] TryStartGameIfReady ignored. " +
                "Game is already running."
            );

            return;
        }

        AssignPlayersAndStartGame();
    }

    public void BeginSessionConnected()
    {
        isLeavingSession = false;
    }

    private void ResetMatchState()
    {
        Debug.Log("[NetworkGameController] Resetting match state.");

        hasGameStarted = false;

        whiteClientId = 0;
        blackClientId = 0;

        pendingCapture = default;
        hasPendingCapture = false;

        attackerChoice = BattleChoice.None;
        defenderChoice = BattleChoice.None;

        hasAttackerChosen = false;
        hasDefenderChosen = false;

        if (IsServer)
        {
            CurrentTurn.Value = PlayerSide.White;
            State.Value = MatchState.WaitingForPlayers;
        }
    }

    private void AssignPlayersAndStartGame()
    {
        if (!TryResolveGameplayService())
            return;

        if (hasGameStarted)
        {
            Debug.Log("[NetworkGameController] AssignPlayersAndStartGame ignored. Game already started.");
            return;
        }

        whiteClientId = NetworkManager.ServerClientId;
        blackClientId = ulong.MaxValue;

        foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (id != whiteClientId)
            {
                blackClientId = id;
                break;
            }
        }

        if (blackClientId == ulong.MaxValue)
        {
            Debug.LogError("[NetworkGameController] Cannot start game. Black client was not found.");
            return;
        }

        hasGameStarted = true;

        CurrentTurn.Value = PlayerSide.White;
        State.Value = MatchState.ChessTurn;

        GameStartData startData = new GameStartData(whiteClientId, blackClientId);

        Debug.Log(
            $"[NetworkGameController] Game started. " +
            $"White={whiteClientId}, Black={blackClientId}, Turn={CurrentTurn.Value}"
        );

        StartGameClientRpc(startData);
        TurnChangedClientRpc(CurrentTurn.Value);
    }

    public void TryMove(BoardPosition from, BoardPosition to)
    {
        if (!IsSpawned)
        {
            Debug.LogWarning("[NetworkGameController] TryMove ignored. NetworkGameController is not spawned.");
            return;
        }

        ChessMoveData move = new ChessMoveData(from, to);
        RequestMoveServerRpc(move);
    }

    public void SubmitBattleChoice(BattleChoice choice)
    {
        if (!IsSpawned)
        {
            Debug.LogWarning("[NetworkGameController] SubmitBattleChoice ignored. NetworkGameController is not spawned.");
            return;
        }

        SubmitBattleChoiceServerRpc(choice);
    }

    [ServerRpc(RequireOwnership = false)]
    private void RequestMoveServerRpc(
        ChessMoveData move,
        ServerRpcParams rpcParams = default)
    {
        if (!TryResolveGameplayService())
            return;

        ulong senderId = rpcParams.Receive.SenderClientId;

        Debug.Log(
            $"[NetworkGameController] RequestMove from Client={senderId}, " +
            $"Move=({move.From.X},{move.From.Y}) -> ({move.To.X},{move.To.Y}), " +
            $"State={State.Value}, Turn={CurrentTurn.Value}"
        );

        if (!hasGameStarted)
        {
            Debug.LogWarning("[NetworkGameController] Reject move. Reason=GameNotStarted.");
            return;
        }

        if (State.Value != MatchState.ChessTurn)
        {
            Debug.LogWarning(
                $"[NetworkGameController] Reject move. Reason=WrongState, " +
                $"CurrentState={State.Value}, RequiredState={MatchState.ChessTurn}"
            );
            return;
        }

        if (!move.IsValid())
        {
            Debug.LogWarning(
                $"[NetworkGameController] Reject move. Reason=InvalidMove, " +
                $"From=({move.From.X},{move.From.Y}), To=({move.To.X},{move.To.Y})"
            );
            return;
        }

        if (!IsPlayerTurn(senderId))
        {
            Debug.LogWarning(
                $"[NetworkGameController] Reject move. Reason=NotPlayerTurn, " +
                $"Sender={senderId}, Turn={CurrentTurn.Value}, " +
                $"WhiteClient={whiteClientId}, BlackClient={blackClientId}"
            );
            return;
        }

        if (!gameService.IsLegalMove(move))
        {
            Debug.LogWarning(
                $"[NetworkGameController] Reject move. Reason=IllegalMoveByGameplay, " +
                $"From=({move.From.X},{move.From.Y}), To=({move.To.X},{move.To.Y})"
            );
            return;
        }

        if (gameService.IsCaptureMove(move))
        {
            Debug.Log("[NetworkGameController] Move accepted as capture move. Starting battle.");
            StartCaptureBattle(move);
            return;
        }

        Debug.Log("[NetworkGameController] Move accepted as normal move.");

        gameService.ApplyNormalMove(move);
        ApplyMoveClientRpc(move);

        FinishTurnOrGame();
    }

    private void StartCaptureBattle(ChessMoveData move)
    {
        if (!TryResolveGameplayService())
            return;

        pendingCapture = gameService.CreatePendingCapture(move);
        hasPendingCapture = true;

        attackerChoice = BattleChoice.None;
        defenderChoice = BattleChoice.None;

        hasAttackerChosen = false;
        hasDefenderChosen = false;

        State.Value = MatchState.BattleInput;

        Debug.Log(
            $"[NetworkGameController] Battle started. " +
            $"Move=({move.From.X},{move.From.Y}) -> ({move.To.X},{move.To.Y}), " +
            $"AttackerPiece={pendingCapture.AttackerPieceId}, " +
            $"DefenderPiece={pendingCapture.DefenderPieceId}, " +
            $"AttackerColor={pendingCapture.AttackerColor}, " +
            $"DefenderColor={pendingCapture.DefenderColor}"
        );

        StartBattleClientRpc(pendingCapture);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitBattleChoiceServerRpc(
        BattleChoice choice,
        ServerRpcParams rpcParams = default)
    {
        ulong senderId = rpcParams.Receive.SenderClientId;

        Debug.Log(
            $"[NetworkGameController] SubmitBattleChoice from Client={senderId}, " +
            $"Choice={choice}, State={State.Value}"
        );

        if (!hasGameStarted)
        {
            Debug.LogWarning("[NetworkGameController] Reject battle choice. Reason=GameNotStarted.");
            return;
        }

        if (State.Value != MatchState.BattleInput)
        {
            Debug.LogWarning(
                $"[NetworkGameController] Reject battle choice. Reason=WrongState, " +
                $"CurrentState={State.Value}, RequiredState={MatchState.BattleInput}"
            );
            return;
        }

        if (!hasPendingCapture)
        {
            Debug.LogWarning("[NetworkGameController] Reject battle choice. Reason=NoPendingCapture.");
            return;
        }

        if (choice != BattleChoice.Left && choice != BattleChoice.Right)
        {
            Debug.LogWarning($"[NetworkGameController] Reject battle choice. Reason=InvalidChoice, Choice={choice}");
            return;
        }

        bool isAttacker = IsAttacker(senderId);
        bool isDefender = IsDefender(senderId);

        if (!isAttacker && !isDefender)
        {
            Debug.LogWarning(
                $"[NetworkGameController] Reject battle choice. Reason=SenderNotInBattle, " +
                $"Sender={senderId}, WhiteClient={whiteClientId}, BlackClient={blackClientId}"
            );
            return;
        }

        if (isAttacker)
        {
            if (hasAttackerChosen)
            {
                Debug.LogWarning(
                    $"[NetworkGameController] Reject battle choice. Reason=AttackerAlreadyChosen, " +
                    $"Sender={senderId}, OldChoice={attackerChoice}, NewChoice={choice}"
                );
                return;
            }

            attackerChoice = choice;
            hasAttackerChosen = true;

            Debug.Log($"[NetworkGameController] Attacker choice accepted. Choice={choice}");
        }
        else if (isDefender)
        {
            if (hasDefenderChosen)
            {
                Debug.LogWarning(
                    $"[NetworkGameController] Reject battle choice. Reason=DefenderAlreadyChosen, " +
                    $"Sender={senderId}, OldChoice={defenderChoice}, NewChoice={choice}"
                );
                return;
            }

            defenderChoice = choice;
            hasDefenderChosen = true;

            Debug.Log($"[NetworkGameController] Defender choice accepted. Choice={choice}");
        }

        if (hasAttackerChosen && hasDefenderChosen)
        {
            ResolveBattle();
        }
    }

    private void ResolveBattle()
    {
        if (!TryResolveGameplayService())
            return;

        if (!hasPendingCapture)
        {
            Debug.LogWarning("[NetworkGameController] ResolveBattle ignored. No pending capture.");
            return;
        }

        if (!hasAttackerChosen || !hasDefenderChosen)
        {
            Debug.LogWarning(
                $"[NetworkGameController] ResolveBattle ignored. Choices incomplete. " +
                $"AttackerChosen={hasAttackerChosen}, DefenderChosen={hasDefenderChosen}"
            );
            return;
        }

        BattleResult result = BattleResolver.Resolve(attackerChoice, defenderChoice);

        Debug.Log(
            $"[NetworkGameController] ResolveBattle. " +
            $"AttackerChoice={attackerChoice}, DefenderChoice={defenderChoice}, Result={result}"
        );

        if (result == BattleResult.Hit)
        {
            Debug.Log("[NetworkGameController] Battle result is Hit. Applying capture move.");
            gameService.ApplyCaptureMove(pendingCapture.Move);
        }
        else if (result == BattleResult.Block)
        {
            Debug.Log("[NetworkGameController] Battle result is Block. Board remains unchanged.");
        }
        else
        {
            Debug.LogWarning("[NetworkGameController] Battle result is None. Battle will be cleared.");
            ClearPendingBattle();
            State.Value = MatchState.ChessTurn;
            return;
        }

        BattleResolveData resolveData = new BattleResolveData(
            pendingCapture.Move,
            pendingCapture.AttackerPieceId,
            pendingCapture.DefenderPieceId,
            attackerChoice,
            defenderChoice,
            result
        );

        ResolveBattleClientRpc(resolveData);

        ClearPendingBattle();

        FinishTurnOrGame();
    }

    private void ClearPendingBattle()
    {
        pendingCapture = default;
        hasPendingCapture = false;

        attackerChoice = BattleChoice.None;
        defenderChoice = BattleChoice.None;

        hasAttackerChosen = false;
        hasDefenderChosen = false;
    }

    private void FinishTurnOrGame()
    {
        if (!TryResolveGameplayService())
            return;

        if (gameService.IsCheckmate(out GameOverData gameOverData))
        {
            State.Value = MatchState.GameOver;

            Debug.Log($"[NetworkGameController] Game over by checkmate. Result={gameOverData.Result}");

            GameOverClientRpc(gameOverData);
            return;
        }

        gameService.SwitchTurn();

        CurrentTurn.Value = ConvertPieceColorToPlayerSide(gameService.CurrentTurnColor);
        State.Value = MatchState.ChessTurn;

        Debug.Log($"[NetworkGameController] Turn changed. NewTurn={CurrentTurn.Value}");

        TurnChangedClientRpc(CurrentTurn.Value);
    }

    private void ForceGameOver(GameResult result, PieceColor winnerColor)
    {
        State.Value = MatchState.GameOver;

        ClearPendingBattle();

        GameOverData gameOverData = new GameOverData(
            result,
            winnerColor,
            0
        );

        Debug.Log(
        $"[NetworkGameController] ForceGameOver. " +
        $"Result={result}, Winner={winnerColor}"
    );

        GameOverClientRpc(gameOverData);
    }

    [ClientRpc]
    private void StartGameClientRpc(GameStartData data)
    {
        Debug.Log(
            $"[NetworkGameController] StartGameClientRpc. " +
            $"White={data.WhiteClientId}, Black={data.BlackClientId}, " +
            $"Local={NetworkManager.Singleton.LocalClientId}"
        );

        OnGameStarted?.Invoke(data);
    }

    [ClientRpc]
    private void ApplyMoveClientRpc(ChessMoveData move)
    {
        Debug.Log(
            $"[NetworkGameController] ApplyMoveClientRpc. " +
            $"Move=({move.From.X},{move.From.Y}) -> ({move.To.X},{move.To.Y})"
        );

        OnMoveApplied?.Invoke(move);
    }

    [ClientRpc]
    private void StartBattleClientRpc(PendingCaptureData data)
    {
        Debug.Log(
            $"[NetworkGameController] StartBattleClientRpc. " +
            $"AttackerPiece={data.AttackerPieceId}, DefenderPiece={data.DefenderPieceId}, " +
            $"AttackerColor={data.AttackerColor}, DefenderColor={data.DefenderColor}"
        );

        OnBattleStarted?.Invoke(data);
    }

    [ClientRpc]
    private void ResolveBattleClientRpc(BattleResolveData data)
    {
        Debug.Log(
            $"[NetworkGameController] ResolveBattleClientRpc. " +
            $"AttackerChoice={data.AttackerChoice}, DefenderChoice={data.DefenderChoice}, Result={data.Result}"
        );

        OnBattleResolved?.Invoke(data);
    }

    [ClientRpc]
    private void TurnChangedClientRpc(PlayerSide side)
    {
        Debug.Log($"[NetworkGameController] TurnChangedClientRpc. Turn={side}");

        OnTurnChanged?.Invoke(side);
    }

    [ClientRpc]
    private void GameOverClientRpc(GameOverData data)
    {
        Debug.Log(
            $"[NetworkGameController] GameOverClientRpc. " +
            $"Result={data.Result}, WinnerColor={data.WinnerColor}, CheckmatedKingId={data.CheckmatedKingId}"
        );

        OnGameOver?.Invoke(data);
    }

    private bool IsPlayerTurn(ulong clientId)
    {
        if (CurrentTurn.Value == PlayerSide.White)
            return clientId == whiteClientId;

        if (CurrentTurn.Value == PlayerSide.Black)
            return clientId == blackClientId;

        return false;
    }

    private bool IsAttacker(ulong clientId)
    {
        if (!hasPendingCapture)
            return false;

        PlayerSide attackerSide = ConvertPieceColorToPlayerSide(pendingCapture.AttackerColor);
        return GetClientSide(clientId) == attackerSide;
    }

    private bool IsDefender(ulong clientId)
    {
        if (!hasPendingCapture)
            return false;

        PlayerSide defenderSide = ConvertPieceColorToPlayerSide(pendingCapture.DefenderColor);
        return GetClientSide(clientId) == defenderSide;
    }

    private PlayerSide GetClientSide(ulong clientId)
    {
        if (clientId == whiteClientId)
            return PlayerSide.White;

        if (clientId == blackClientId)
            return PlayerSide.Black;

        return PlayerSide.None;
    }

    private PlayerSide ConvertPieceColorToPlayerSide(PieceColor color)
    {
        if (color == PieceColor.White)
            return PlayerSide.White;

        if (color == PieceColor.Black)
            return PlayerSide.Black;

        return PlayerSide.None;
    }
}
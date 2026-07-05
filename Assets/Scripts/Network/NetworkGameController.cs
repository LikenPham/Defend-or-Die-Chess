using System;
using Unity.Netcode;
using UnityEngine;

public class NetworkGameController : NetworkBehaviour
{
    public event Action<ChessMoveData> OnMoveApplied;
    public event Action<PendingCaptureData> OnBattleStarted;
    public event Action<BattleResolveData> OnBattleResolved;
    public event Action<PlayerSide> OnTurnChanged;
    public event Action<GameOverData> OnGameOver;
    public event Action<GameStartData> OnGameStarted;

    [SerializeField] private MonoBehaviour gameplayServiceBehaviour;
    private IGameplayService gameService;

    private ulong whiteClientId;
    private ulong blackClientId;

    private PendingCaptureData pendingCapture;

    private BattleChoice attackerChoice = BattleChoice.None;
    private BattleChoice defenderChoice = BattleChoice.None;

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

    public override void OnNetworkSpawn()
    {
        TryResolveGameplayService();

        if (!IsServer)
            return;

        NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;

    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer)
            return;

        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
        }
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
            Debug.LogError("[NetworkGameController] Assigned object does not implement IGameplayService.");
            return false;
        }

        Debug.Log("[NetworkGameController] Gameplay service resolved successfully.");
        return true;
    }

    private void HandleClientConnected(ulong clientId)
    {
        if (!IsServer)
            return;

        if (NetworkManager.Singleton.ConnectedClientsIds.Count < 2)
            return;

        AssignPlayersAndStartGame();
    }

    private void AssignPlayersAndStartGame()
    {
        whiteClientId = NetworkManager.Singleton.LocalClientId;

        foreach (ulong id in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (id != whiteClientId)
            {
                blackClientId = id;
                break;
            }
        }

        CurrentTurn.Value = PlayerSide.White;
        State.Value = MatchState.ChessTurn;

        StartGameClientRpc(new GameStartData(whiteClientId, blackClientId));
        TurnChangedClientRpc(CurrentTurn.Value);
    }

    public void TryMove(BoardPosition from, BoardPosition to)
    {
        RequestMoveServerRpc(new ChessMoveData(from, to));
    }

    public void SubmitBattleChoice(BattleChoice choice)
    {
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

        Debug.Log($"[NetworkGameController] RequestMoveServerRpc from {senderId}: {move.From.X},{move.From.Y} -> {move.To.X},{move.To.Y}");

        if (State.Value != MatchState.ChessTurn)
        {
            Debug.Log($"[NetworkGameController] Reject move. State={State.Value}");
            return;
        }

        if (!move.IsValid())
        {
            Debug.Log("[NetworkGameController] Reject move. Invalid move.");
            return;
        }

        if (!IsPlayerTurn(senderId))
        {
            Debug.Log($"[NetworkGameController] Reject move. Not player's turn. Sender={senderId}, Turn={CurrentTurn.Value}");
            return;
        }

        if (!gameService.IsLegalMove(move))
        {
            Debug.Log("[NetworkGameController] Reject move. Illegal move.");
            return;
        }

        if (gameService.IsCaptureMove(move))
        {
            StartCaptureBattle(move);
            return;
        }

        gameService.ApplyNormalMove(move);

        ApplyMoveClientRpc(move);

        FinishTurnOrGame();
    }

    private void StartCaptureBattle(ChessMoveData move)
    {
        pendingCapture = gameService.CreatePendingCapture(move);

        attackerChoice = BattleChoice.None;
        defenderChoice = BattleChoice.None;

        State.Value = MatchState.BattleInput;

        StartBattleClientRpc(pendingCapture);
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitBattleChoiceServerRpc(
        BattleChoice choice,
        ServerRpcParams rpcParams = default)
    {
        ulong senderId = rpcParams.Receive.SenderClientId;

        if (State.Value != MatchState.BattleInput)
            return;

        if (choice != BattleChoice.Left && choice != BattleChoice.Right)
            return;

        if (IsAttacker(senderId))
        {
            if (attackerChoice != BattleChoice.None)
                return;

            attackerChoice = choice;
        }
        else if (IsDefender(senderId))
        {
            if (defenderChoice != BattleChoice.None)
                return;

            defenderChoice = choice;
        }
        else
        {
            return;
        }

        if (attackerChoice != BattleChoice.None &&
            defenderChoice != BattleChoice.None)
        {
            ResolveBattle();
        }
    }

    private void ResolveBattle()
    {
        BattleResult result = BattleResolver.Resolve(attackerChoice, defenderChoice);

        if (result == BattleResult.Hit)
        {
            gameService.ApplyCaptureMove(pendingCapture.Move);
        }

        var resolveData = new BattleResolveData(
            pendingCapture.Move,
            pendingCapture.AttackerPieceId,
            pendingCapture.DefenderPieceId,
            attackerChoice,
            defenderChoice,
            result
        );

        ResolveBattleClientRpc(resolveData);

        pendingCapture = default;
        attackerChoice = BattleChoice.None;
        defenderChoice = BattleChoice.None;

        FinishTurnOrGame();
    }

    private void FinishTurnOrGame()
    {
        if (gameService.IsCheckmate(out GameOverData gameOverData))
        {
            State.Value = MatchState.GameOver;
            GameOverClientRpc(gameOverData);
            return;
        }

        gameService.SwitchTurn();

        CurrentTurn.Value = CurrentTurn.Value == PlayerSide.White
            ? PlayerSide.Black
            : PlayerSide.White;

        State.Value = MatchState.ChessTurn;

        TurnChangedClientRpc(CurrentTurn.Value);
    }

    [ClientRpc]
    private void StartGameClientRpc(GameStartData data)
    {
        Debug.Log($"[NetworkGameController] Game Started. White={data.WhiteClientId}, Black={data.BlackClientId}, Local={NetworkManager.Singleton.LocalClientId}");
        OnGameStarted?.Invoke(data);
    }

    [ClientRpc]
    private void ApplyMoveClientRpc(ChessMoveData move)
    {
        Debug.Log($"[NetworkGameController] ApplyMoveClientRpc: {move.From.X},{move.From.Y} -> {move.To.X},{move.To.Y}");
        OnMoveApplied?.Invoke(move);
    }

    [ClientRpc]
    private void StartBattleClientRpc(PendingCaptureData data)
    {
        OnBattleStarted?.Invoke(data);
    }

    [ClientRpc]
    private void ResolveBattleClientRpc(BattleResolveData data)
    {
        OnBattleResolved?.Invoke(data);
    }

    [ClientRpc]
    private void TurnChangedClientRpc(PlayerSide side)
    {
        Debug.Log($"[NetworkGameController] TurnChangedClientRpc: {side}");
        OnTurnChanged?.Invoke(side);
    }

    [ClientRpc]
    private void GameOverClientRpc(GameOverData data)
    {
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
        PlayerSide attackerSide = pendingCapture.AttackerColor == PieceColor.White
            ? PlayerSide.White
            : PlayerSide.Black;

        return GetClientSide(clientId) == attackerSide;
    }

    private bool IsDefender(ulong clientId)
    {
        PlayerSide defenderSide = pendingCapture.DefenderColor == PieceColor.White
            ? PlayerSide.White
            : PlayerSide.Black;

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
}
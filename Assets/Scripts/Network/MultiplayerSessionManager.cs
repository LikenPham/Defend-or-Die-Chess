using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Multiplayer;
using UnityEngine;

public sealed class MultiplayerSessionManager : MonoBehaviour
{
    [SerializeField]
    private NetworkGameController networkGameController;

    public event Action<string> OnJoinCodeCreated;
    public event Action<string> OnStatusChanged;
    public event Action<string> OnError;
    public event Action<bool> OnBusyChanged;
    public event Action OnSessionJoined;
    public event Action OnSessionLeft;

    public ISession ActiveSession { get; private set; }

    public bool IsBusy { get; private set; }

    public bool HasActiveSession => ActiveSession != null;

    public string CurrentJoinCode =>
        ActiveSession != null ? ActiveSession.Code : string.Empty;

    public void DebugNetworkStatus(string label)
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.Log($"[TEST] {label} | NetworkManager = NULL");
            return;
        }

        Debug.Log(
            $"[TEST] {label} | " +
            $"LocalClientId={NetworkManager.Singleton.LocalClientId} | " +
            $"IsServer={NetworkManager.Singleton.IsServer} | " +
            $"IsClient={NetworkManager.Singleton.IsClient} | " +
            $"IsConnectedClient={NetworkManager.Singleton.IsConnectedClient} | " +
            $"HasActiveSession={HasActiveSession} | " +
            $"JoinCode={CurrentJoinCode}"
        );
    }

    public void TestNetworkStatus()
    {
        DebugNetworkStatus("MANUAL TEST");
    }
    /// <summary>
    /// Khởi tạo Unity Gaming Services và đăng nhập ẩn danh.
    /// </summary>
    private async Task<bool> EnsureServicesReadyAsync()
    {
        try
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
            {
                ReportStatus("Đang khởi tạo Unity Gaming Services...");
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                ReportStatus("Đang đăng nhập người chơi...");
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            Debug.Log(
                $"[MultiplayerSessionManager] Signed in. " +
                $"PlayerId={AuthenticationService.Instance.PlayerId}"
            );

            return true;
        }
        catch (Exception exception)
        {
            ReportError(
                $"Không thể khởi tạo dịch vụ multiplayer: {exception.Message}"
            );

            Debug.LogException(exception);
            return false;
        }
    }

    /// <summary>
    /// Host tạo phòng cho tối đa 2 người.
    /// Trả về join code nếu thành công.
    /// </summary>
    public async Task<string> CreateRoomAsync()
    {
        if (IsBusy)
        {
            ReportStatus("Một thao tác multiplayer khác đang chạy.");
            return string.Empty;
        }

        if (ActiveSession != null)
        {
            ReportStatus("Bạn đang ở trong một phòng.");

            if (ActiveSession.IsHost)
                OnJoinCodeCreated?.Invoke(ActiveSession.Code);

            return ActiveSession.Code;
        }

        SetBusy(true);

        try
        {
            if (!await EnsureServicesReadyAsync())
                return string.Empty;

            ReportStatus("Đang tạo phòng...");

            SessionOptions options = new SessionOptions
            {
                // Bao gồm cả Host.
                MaxPlayers = 2
            }.WithRelayNetwork();

            ActiveSession =
                await MultiplayerService.Instance.CreateSessionAsync(options);

            networkGameController?.BeginSessionConnected();

            string joinCode = ActiveSession.Code;

            Debug.Log(
                $"[MultiplayerSessionManager] Room created. " +
                $"SessionId={ActiveSession.Id}, JoinCode={joinCode}"
            );

            OnJoinCodeCreated?.Invoke(joinCode);
            OnSessionJoined?.Invoke();

            ReportStatus(
                $"Đã tạo phòng. Đang chờ người chơi nhập mã {joinCode}."
            );

            return joinCode;
        }
        catch (SessionException exception)
        {
            ReportError(
                $"Tạo phòng thất bại: {exception.Error}"
            );

            Debug.LogException(exception);
            return string.Empty;
        }
        catch (Exception exception)
        {
            ReportError(
                $"Tạo phòng thất bại: {exception.Message}"
            );

            Debug.LogException(exception);
            return string.Empty;
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>
    /// Client nhập join code để vào phòng của Host.
    /// </summary>
    public async Task<bool> JoinRoomAsync(string joinCode)
    {
        if (IsBusy)
        {
            ReportStatus("Một thao tác multiplayer khác đang chạy.");
            return false;
        }

        if (ActiveSession != null)
        {
            ReportStatus("Bạn đang ở trong một phòng khác.");
            return false;
        }

        joinCode = NormalizeJoinCode(joinCode);

        if (string.IsNullOrWhiteSpace(joinCode))
        {
            ReportError("Mã phòng không được để trống.");
            return false;
        }

        SetBusy(true);

        try
        {
            if (!await EnsureServicesReadyAsync())
                return false;

            ReportStatus($"Đang tham gia phòng {joinCode}...");

            ActiveSession =
                await MultiplayerService.Instance
                    .JoinSessionByCodeAsync(joinCode);

            networkGameController?.BeginSessionConnected();

            DebugNetworkStatus("AFTER JOIN");

            Debug.Log(
                $"[MultiplayerSessionManager] Joined room. " +
                $"SessionId={ActiveSession.Id}, JoinCode={ActiveSession.Code}"
            );

            OnSessionJoined?.Invoke();

            ReportStatus($"Đã tham gia phòng {joinCode}.");

            return true;
        }
        catch (SessionException exception)
        {
            ReportError(
                $"Không thể tham gia phòng: {exception.Error}"
            );

            Debug.LogException(exception);
            return false;
        }
        catch (Exception exception)
        {
            ReportError(
                $"Không thể tham gia phòng: {exception.Message}"
            );

            Debug.LogException(exception);
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    /// <summary>
    /// Rời session và đóng kết nối Relay/Netcode do session quản lý.
    /// </summary>
    public async Task<bool> LeaveRoomAsync()
    {
        if (IsBusy)
        {
            ReportStatus("Một thao tác multiplayer khác đang chạy.");
            return false;
        }

        if (ActiveSession == null)
        {
            ReportStatus("Bạn hiện không ở trong phòng.");
            return true;
        }

        SetBusy(true);

        try
        {
            ReportStatus("Đang rời phòng...");

            Debug.Log(
    "[MultiplayerSessionManager] BEFORE LeaveAsync | " +
    $"LocalClientId={NetworkManager.Singleton.LocalClientId} | " +
    $"IsServer={NetworkManager.Singleton.IsServer} | " +
    $"IsClient={NetworkManager.Singleton.IsClient} | " +
    $"SessionId={ActiveSession.Id} | " +
    $"SessionCode={ActiveSession.Code}"
);

            if (NetworkManager.Singleton.IsServer)
            {
                networkGameController?.HandleLocalLeave();
            }
            networkGameController?.BeginSessionLeave();

            await ActiveSession.LeaveAsync();

            Debug.Log(
    "[MultiplayerSessionManager] AFTER LeaveAsync | " +
    $"LocalClientId={NetworkManager.Singleton.LocalClientId} | " +
    $"IsServer={NetworkManager.Singleton.IsServer} | " +
    $"IsClient={NetworkManager.Singleton.IsClient}"
);

            ActiveSession = null;

            Debug.Log("[MultiplayerSessionManager] Left room successfully.");

            OnSessionLeft?.Invoke();
            ReportStatus("Đã rời phòng.");

            return true;
        }
        catch (SessionException exception)
        {
            ReportError(
                $"Rời phòng thất bại: {exception.Error}"
            );

            Debug.LogException(exception);
            return false;
        }
        catch (Exception exception)
        {
            ReportError(
                $"Rời phòng thất bại: {exception.Message}"
            );

            Debug.LogException(exception);
            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private static string NormalizeJoinCode(string joinCode)
    {
        if (string.IsNullOrWhiteSpace(joinCode))
            return string.Empty;

        return joinCode.Trim().ToUpperInvariant();
    }

    private void SetBusy(bool isBusy)
    {
        IsBusy = isBusy;
        OnBusyChanged?.Invoke(isBusy);
    }

    private void ReportStatus(string message)
    {
        Debug.Log($"[MultiplayerSessionManager] {message}");
        OnStatusChanged?.Invoke(message);
    }

    private void ReportError(string message)
    {
        Debug.LogError($"[MultiplayerSessionManager] {message}");
        OnError?.Invoke(message);
    }
}
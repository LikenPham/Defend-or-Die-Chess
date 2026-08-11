using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MultiplayerRoomUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MultiplayerSessionManager sessionManager;
    [SerializeField] private NetworkGameController networkGameController;

    [Header("Scene")]
    [SerializeField] private string menuName;

    [Header("Room UI")]
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_Text roomCodeText;
    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")]
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button joinRoomButton;
    [SerializeField] private Button leaveRoomButton;
    [SerializeField] private Button backButton;

    private void OnEnable()
    {
        if (networkGameController != null)
        {
            networkGameController.OnGameStarted += HandleGameStarted;
        }

        if (sessionManager == null)
            return;

        sessionManager.OnJoinCodeCreated += HandleJoinCodeCreated;
        sessionManager.OnStatusChanged += HandleStatusChanged;
        sessionManager.OnError += HandleError;
        sessionManager.OnBusyChanged += HandleBusyChanged;
        sessionManager.OnSessionJoined += HandleSessionJoined;
        sessionManager.OnSessionLeft += HandleSessionLeft;
    }

    private void OnDisable()
    {
        if (networkGameController != null)
        {
            networkGameController.OnGameStarted -= HandleGameStarted;
        }

        if (sessionManager == null)
            return;

        sessionManager.OnJoinCodeCreated -= HandleJoinCodeCreated;
        sessionManager.OnStatusChanged -= HandleStatusChanged;
        sessionManager.OnError -= HandleError;
        sessionManager.OnBusyChanged -= HandleBusyChanged;
        sessionManager.OnSessionJoined -= HandleSessionJoined;
        sessionManager.OnSessionLeft -= HandleSessionLeft;
    }

    public async void OnCreateRoomClicked()
    {
        if (sessionManager == null)
        {
            SetStatus("Không tìm thấy MultiplayerSessionManager.");
            return;
        }

        string joinCode = await sessionManager.CreateRoomAsync();

        if (string.IsNullOrWhiteSpace(joinCode))
            return;

        ShowRoomCode(joinCode);

        SetStatus($"Đã tạo phòng. Đang chờ người chơi nhập mã {joinCode}.");
    }

    public async void OnJoinRoomClicked()
    {
        if (sessionManager == null)
        {
            SetStatus("Không tìm thấy MultiplayerSessionManager.");
            return;
        }

        string joinCode = joinCodeInput != null
            ? joinCodeInput.text
            : string.Empty;

        bool joined = await sessionManager.JoinRoomAsync(joinCode);

        if (!joined)
            return;

        ShowRoomCode(joinCode.Trim().ToUpperInvariant());
    }

    public async void OnLeaveRoomClicked()
    {
        if (sessionManager == null)
            return;

        bool success = await sessionManager.LeaveRoomAsync();

        if (success)
        {
            // UI xử lý sau khi leave thành công nếu cần
        }
    }

    private void HandleJoinCodeCreated(string joinCode)
    {
        ShowRoomCode(joinCode);
    }

    private void HandleStatusChanged(string message)
    {
        SetStatus(message);
    }

    private void HandleError(string message)
    {
        SetStatus(message);
    }

    private void HandleGameStarted(GameStartData data)
    {
        ulong localClientId = NetworkManager.Singleton.LocalClientId;

        PlayerSide localSide = localClientId == data.WhiteClientId
            ? PlayerSide.White
            : PlayerSide.Black;

        SetStatus($"Đã đủ 2 người. Bạn là {localSide}.");
    }

    private void HandleBusyChanged(bool isBusy)
    {
        if (createRoomButton != null)
            createRoomButton.interactable = !isBusy;

        if (joinRoomButton != null)
            joinRoomButton.interactable = !isBusy;

        if (leaveRoomButton != null)
            leaveRoomButton.interactable = !isBusy;

        if (backButton != null)
            backButton.interactable = !isBusy;
    }

    private void HandleSessionJoined()
    {
        if (createRoomButton != null)
            createRoomButton.interactable = false;

        if (joinRoomButton != null)
            joinRoomButton.interactable = false;

        if (joinCodeInput != null)
            joinCodeInput.interactable = false;

        if (leaveRoomButton != null)
            leaveRoomButton.interactable = true;
    }

    private void HandleSessionLeft()
    {
        if (roomCodeText != null)
            roomCodeText.text = "ROOM CODE: ------";

        if (joinCodeInput != null)
        {
            joinCodeInput.text = string.Empty;
            joinCodeInput.interactable = true;
        }

        if (createRoomButton != null)
            createRoomButton.interactable = true;

        if (joinRoomButton != null)
            joinRoomButton.interactable = true;

        if (leaveRoomButton != null)
            leaveRoomButton.interactable = false;

        SetStatus("Đã rời phòng.");
    }

    private void ShowRoomCode(string joinCode)
    {
        if (roomCodeText != null)
            roomCodeText.text = $"ROOM CODE: {joinCode}";
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log($"[MultiplayerRoomUI] {message}");
    }

    public async void OnBackClicked()
    {
        if (sessionManager == null)
        {
            SceneManager.LoadScene(menuName);
            return;
        }

        if (sessionManager.HasActiveSession)
        {
            bool leftSuccessfully = await sessionManager.LeaveRoomAsync();

            if (!leftSuccessfully)
            {
                SetStatus("Không thể rời phòng. Chưa thể quay lại menu.");
                return;
            }
        }

        SceneManager.LoadScene(menuName);
    }
}
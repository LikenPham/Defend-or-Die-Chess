using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class MultiplayerRoomUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MultiplayerSessionManager sessionManager;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject multiplayerPanel;
    [SerializeField] private GameObject roomInformationPanel;

    [Header("Room UI")]
    [SerializeField] private TMP_InputField joinCodeInput;
    [SerializeField] private TMP_Text roomCodeText;
    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")]
    [SerializeField] private Button createRoomButton;
    [SerializeField] private Button joinRoomButton;
    [SerializeField] private Button leaveRoomButton;

    private void OnEnable()
    {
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
        if (sessionManager == null)
            return;

        sessionManager.OnJoinCodeCreated -= HandleJoinCodeCreated;
        sessionManager.OnStatusChanged -= HandleStatusChanged;
        sessionManager.OnError -= HandleError;
        sessionManager.OnBusyChanged -= HandleBusyChanged;
        sessionManager.OnSessionJoined -= HandleSessionJoined;
        sessionManager.OnSessionLeft -= HandleSessionLeft;
    }

    public void OpenMultiplayerPanel()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);

        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(true);

        if (roomInformationPanel != null)
            roomInformationPanel.SetActive(false);

        SetStatus("Tạo phòng mới hoặc nhập mã để tham gia.");
    }

    public void CloseMultiplayerPanel()
    {
        if (sessionManager != null && sessionManager.HasActiveSession)
        {
            SetStatus("Hãy rời phòng trước khi quay lại menu.");
            return;
        }

        if (multiplayerPanel != null)
            multiplayerPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }

    // Hàm này được Unity Button gọi nên async void chấp nhận được.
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

        ShowRoomInformation(joinCode);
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

        ShowRoomInformation(joinCode.Trim().ToUpperInvariant());
    }

    public async void OnLeaveRoomClicked()
    {
        if (sessionManager == null)
            return;

        await sessionManager.LeaveRoomAsync();
    }

    private void ShowRoomInformation(string joinCode)
    {
        if (roomInformationPanel != null)
            roomInformationPanel.SetActive(true);

        if (roomCodeText != null)
            roomCodeText.text = $"ROOM CODE: {joinCode}";
    }

    private void HandleJoinCodeCreated(string joinCode)
    {
        ShowRoomInformation(joinCode);
    }

    private void HandleStatusChanged(string message)
    {
        SetStatus(message);
    }

    private void HandleError(string message)
    {
        SetStatus(message);
    }

    private void HandleBusyChanged(bool isBusy)
    {
        if (createRoomButton != null)
            createRoomButton.interactable = !isBusy;

        if (joinRoomButton != null)
            joinRoomButton.interactable = !isBusy;

        if (leaveRoomButton != null)
            leaveRoomButton.interactable = !isBusy;
    }

    private void HandleSessionJoined()
    {
        if (roomInformationPanel != null)
            roomInformationPanel.SetActive(true);
    }

    private void HandleSessionLeft()
    {
        if (roomInformationPanel != null)
            roomInformationPanel.SetActive(false);

        if (roomCodeText != null)
            roomCodeText.text = "ROOM CODE: ------";

        if (joinCodeInput != null)
            joinCodeInput.text = string.Empty;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log($"[MultiplayerRoomUI] {message}");
    }
}
using System;
using System.Threading.Tasks;
using UnityEngine;

public class MultiplayerSessionManager : MonoBehaviour
{
    public string CurrentJoinCode { get; private set; }

    public event Action<string> OnJoinCodeCreated;
    public event Action OnHostStarted;
    public event Action OnClientStarted;
    public event Action<string> OnError;

    public async void HostGame()
    {
        try
        {
            string joinCode = await CreateSessionAndStartHostAsync();

            CurrentJoinCode = joinCode;
            OnJoinCodeCreated?.Invoke(joinCode);
            OnHostStarted?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            OnError?.Invoke(e.Message);
        }
    }

    public async void JoinGame(string joinCode)
    {
        try
        {
            await JoinSessionAndStartClientAsync(joinCode);

            OnClientStarted?.Invoke();
        }
        catch (Exception e)
        {
            Debug.LogError(e);
            OnError?.Invoke(e.Message);
        }
    }

    private async Task<string> CreateSessionAndStartHostAsync()
    {
        // TODO:
        // 1. UnityServices.InitializeAsync()
        // 2. Authentication anonymous
        // 3. Create Multiplayer Session
        // 4. Start Host / hoặc session API tự start tùy package/sample
        // 5. Return join code

        await Task.CompletedTask;
        return "TODO";
    }

    private async Task JoinSessionAndStartClientAsync(string joinCode)
    {
        // TODO:
        // 1. UnityServices.InitializeAsync()
        // 2. Authentication anonymous
        // 3. Join Multiplayer Session by code
        // 4. Start Client / hoặc session API tự start tùy package/sample

        await Task.CompletedTask;
    }
}
using Unity.Netcode;
using UnityEngine;

public class NetworkPlayer : NetworkBehaviour
{
    public NetworkVariable<PlayerSide> Side = new NetworkVariable<PlayerSide>(
        PlayerSide.None,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public override void OnNetworkSpawn()
    {
        Debug.Log($"[NetworkPlayer] Spawned. OwnerClientId = {OwnerClientId}, IsOwner = {IsOwner}, IsServer = {IsServer}");

        Side.OnValueChanged += OnSideChanged;

        if (!IsServer)
            return;

        if (OwnerClientId == NetworkManager.ServerClientId)
        {
            Side.Value = PlayerSide.White;
        }
        else
        {
            Side.Value = PlayerSide.Black;
        }

    }

    public override void OnNetworkDespawn()
    {
        Side.OnValueChanged -= OnSideChanged;
    }

    private void OnSideChanged(PlayerSide oldSide, PlayerSide newSide)
    {
        Debug.Log($"[NetworkPlayer] Client {OwnerClientId} side changed: {oldSide} -> {newSide}");
    }
}
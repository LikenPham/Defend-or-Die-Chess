using Unity.Netcode;
using UnityEngine;

public class LocalNetworkStartButtons : MonoBehaviour
{
    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(20, 20, 250, 200));

        if (GUILayout.Button("Start Host"))
        {
            Debug.Log("[LocalNetworkStartButtons] Start Host");
            NetworkManager.Singleton.StartHost();
        }

        if (GUILayout.Button("Start Client"))
        {
            Debug.Log("[LocalNetworkStartButtons] Start Client");
            NetworkManager.Singleton.StartClient();
        }

        GUILayout.EndArea();
    }
}
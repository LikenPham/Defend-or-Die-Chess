using UnityEngine;

public sealed class NetworkCoreBootstrap : MonoBehaviour
{
    private static NetworkCoreBootstrap instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
using Unity.Netcode;
using UnityEngine;

namespace CarPhysics.Utilities
{
    public class NetworkShutdownHandler : MonoBehaviour
    {
        private void OnApplicationQuit()
        {
            ShutdownNetwork();
        }

        private void OnDestroy()
        {
            ShutdownNetwork();
        }

        private void ShutdownNetwork()
        {
            if (NetworkManager.Singleton == null) 
                return;

            if (NetworkManager.Singleton.IsHost)
            {
                NetworkManager.Singleton.Shutdown();
            }
            else if (NetworkManager.Singleton.IsClient)
            {
                NetworkManager.Singleton.Shutdown();
            }
        }
    }
}

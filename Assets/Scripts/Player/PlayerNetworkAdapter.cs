using Unity.Netcode;
using UnityEngine;
using Zenject;
using System.Collections;

namespace CarPhysics.Player
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerNetworkAdapter : NetworkBehaviour
    {
        [Header("Network Components")]
        [SerializeField] private InputSender _inputSender;

        private PlayerController _playerController;

        private void Awake()
        {
            _playerController = GetComponent<PlayerController>();
        }

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            StartCoroutine(WaitAndInject());
        }

        private IEnumerator WaitAndInject()
        {
            DiContainer container = null;
            int attempts = 0;
            int maxAttempts = 60;

            while (container == null && attempts < maxAttempts)
            {
                var sceneContext = FindObjectOfType<SceneContext>();
                
                if (sceneContext != null)
                {
                    container = sceneContext.Container;
                }

                if (container == null)
                {
                    attempts++;
                    yield return null;
                }
            }

            if (container == null)
            {
                Debug.LogError("[PlayerNetworkAdapter] No Zenject container found!");
                yield break;
            }

            container.Inject(_playerController);

            _playerController.Initialize(IsOwner, _inputSender);

            if (_inputSender != null)
            {
                var charInput = _playerController.GetCharacterInput();
                var vehInput = _playerController.GetVehicleInput();
                
                _inputSender.Initialize(charInput, vehInput);
            }
        }

        public override void OnNetworkDespawn()
        {
            base.OnNetworkDespawn();
        }
    }
}

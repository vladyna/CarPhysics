using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Zenject;
using TMPro;
using CarPhysics.Managers.Abstractions;

namespace CarPhysics.Managers
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private string _gameplayScene = "GameplayScene";
        [SerializeField] private TextMeshProUGUI _notificationText;
        [SerializeField] private TMP_InputField _ipInput;
        [SerializeField] private TMP_InputField _portInput;
        [SerializeField] private Button _startGameButton;
        [SerializeField] private Button _startMPButton;
        [SerializeField] private Button _joinMPButton;

        private const ushort DEFAULT_PORT = 7777;
        private ushort _currentPort = DEFAULT_PORT;

        [Inject] private IGameManager _gameManager;

        private void Start()
        {
            InitializeUI();
            SubscribeToEvents();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        private void InitializeUI()
        {
            if (_portInput != null)
            {
                _portInput.text = DEFAULT_PORT.ToString();
            }

            if (_ipInput != null)
            {
                _ipInput.text = "127.0.0.1";
            }

            if (_notificationText != null)
            {
                _notificationText.text = "";
            }
        }

        private void SubscribeToEvents()
        {
            _startGameButton.onClick.AddListener(OnClickStartGame);
            _startMPButton.onClick.AddListener(OnClickHostMP);
            _joinMPButton.onClick.AddListener(OnClickJoinMP);
        }

        private void UnsubscribeEvents()
        {
            _startGameButton.onClick.RemoveListener(OnClickStartGame);
            _startMPButton.onClick.RemoveListener(OnClickHostMP);
            _joinMPButton.onClick.RemoveListener(OnClickJoinMP);
        }

        public void OnClickHostMP()
        {
            if (!TryParsePort(out ushort port))
            {
                _notificationText.text = "Invalid port number. Enter 1024-65535";
                return;
            }

            _currentPort = port;
            _gameManager.SetHostMP();

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetConnectionData("0.0.0.0", _currentPort);

            bool started = NetworkManager.Singleton.StartHost();

            if (started)
            {
                string localIP = GetLocalIPAddress();
                _notificationText.text = $"Host: {localIP}:{_currentPort}\nWaiting for clients...";
            }
            else
            {
                _notificationText.text = $"Failed to start host on port {_currentPort}. Port may be busy.";
                _currentPort++;
                _portInput.text = _currentPort.ToString();
            }
        }

        public void OnClickJoinMP()
        {
            if (!TryParsePort(out ushort port))
            {
                _notificationText.text = "Invalid port number. Enter 1024-65535";
                return;
            }

            string ip = _ipInput != null ? _ipInput.text : "127.0.0.1";

            if (string.IsNullOrWhiteSpace(ip))
            {
                _notificationText.text = "Invalid IP address";
                return;
            }

            _gameManager.SetClientMP();

            var transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
            transport.SetConnectionData(ip, port);

            bool started = NetworkManager.Singleton.StartClient();

            if (started)
            {
                _notificationText.text = $"Connecting to {ip}:{port}...";
            }
            else
            {
                _notificationText.text = $"Failed to connect to {ip}:{port}";
            }
        }

        public void OnClickStartGame()
        {
            if (_gameManager.MpStarted)
            {
                if (_gameManager.IsHost)
                {
                    NetworkManager.Singleton.SceneManager.LoadScene(_gameplayScene, LoadSceneMode.Single);
                }
                else
                {
                    _notificationText.text = "Waiting for host to start the game...";
                }
            }
            else
            {
                _gameManager.SetSinglePlayer();
                SceneManager.LoadScene(_gameplayScene);
            }
        }

        private bool TryParsePort(out ushort port)
        {
            port = DEFAULT_PORT;

            if (_portInput == null || string.IsNullOrWhiteSpace(_portInput.text))
            {
                return true;
            }

            if (ushort.TryParse(_portInput.text, out port))
            {
                return port >= 1024 && port <= 65535;
            }

            return false;
        }

        private string GetLocalIPAddress()
        {
            string localIP = "127.0.0.1";

            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        localIP = ip.ToString();
                        break;
                    }
                }
            }
            catch
            {
                localIP = "127.0.0.1";
            }

            return localIP;
        }
    }
}

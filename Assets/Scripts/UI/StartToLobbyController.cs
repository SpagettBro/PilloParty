using PilloParty.Audio;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace PilloParty.UI
{
    /// <summary>
    /// Transitions from the Game Start screen to the PlayerConnectPanel lobby,
    /// stores the final lineup, and loads the BoardGamePlaceholder scene.
    /// </summary>
    public class StartToLobbyController : MonoBehaviour
    {
        public static PlayerLineupEntry[] LastLineup { get; private set; }

        [SerializeField] private GameObject hangingSign;
        [SerializeField] private GameObject playerConnectPanel;
        [SerializeField] private string boardSceneName = "BoardGamePlaceholder";
        [SerializeField] private UnityEvent<PlayerLineupEntry[]> onMatchStarted;

        private bool hasEnteredLobby;

        public void Configure(GameObject sign, GameObject connectPanel)
        {
            hangingSign = sign;
            playerConnectPanel = connectPanel;
        }

        private void Start()
        {
            hasEnteredLobby = playerConnectPanel != null && playerConnectPanel.activeSelf;
        }

        private void Update()
        {
            if (hasEnteredLobby)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            {
                EnterLobby();
            }
        }

        public void EnterLobby()
        {
            hasEnteredLobby = true;
            AudioManager.Instance?.PlayTapJoinSwap();

            if (hangingSign != null)
            {
                hangingSign.SetActive(false);
            }

            if (playerConnectPanel != null)
            {
                playerConnectPanel.SetActive(true);
            }
        }

        public void StartMatch(PlayerLineupEntry[] finalLineup)
        {
            LastLineup = finalLineup;
            Debug.Log($"[StartToLobbyController] Starting match -> loading '{boardSceneName}'");
            onMatchStarted?.Invoke(finalLineup);
            SceneManager.LoadScene(boardSceneName);
        }
    }
}

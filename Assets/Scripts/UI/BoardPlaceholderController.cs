using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace PilloParty.UI
{
    /// <summary>
    /// Displays the carried-over 4-slot lineup in BoardGamePlaceholder
    /// and returns to Game Start when Escape is pressed.
    /// </summary>
    public class BoardPlaceholderController : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI lineupText;
        [SerializeField] private string returnSceneName = "Game Start";

        public void SetLineupText(TextMeshProUGUI targetText)
        {
            lineupText = targetText;
        }

        private void Start()
        {
            if (lineupText == null)
            {
                return;
            }

            PlayerLineupEntry[] lineup = StartToLobbyController.LastLineup;
            if (lineup == null || lineup.Length == 0)
            {
                lineupText.text = "No lobby lineup data found.\n(Start from the 'Game Start' scene to populate slots.)";
                return;
            }

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < lineup.Length; i++)
            {
                PlayerLineupEntry entry = lineup[i];
                string role = entry.isCPU ? "CPU" : "Human";
                sb.AppendLine($"PLAYER {entry.slotIndex + 1}  —  {entry.colorName}  ({role})");
            }

            lineupText.text = sb.ToString().TrimEnd();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(returnSceneName);
            }
        }
    }
}

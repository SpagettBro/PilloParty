using PilloParty.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PilloParty.UI
{
    /// <summary>
    /// Controls the visual and readiness state of a single player slot card in the lobby.
    /// </summary>
    public class PlayerSlotUI : MonoBehaviour
    {
        public static readonly Color[] AvailableColors =
        {
            new Color(0.24f, 0.80f, 0.38f, 1f), // Green
            new Color(0.22f, 0.56f, 0.96f, 1f), // Blue
            new Color(0.92f, 0.25f, 0.25f, 1f), // Red
            new Color(0.95f, 0.42f, 0.72f, 1f)  // Pink
        };

        public static readonly string[] ColorNames = { "Green", "Blue", "Red", "Pink" };

        private static readonly Color CpuSilhouetteColor = new Color(0.20f, 0.20f, 0.24f, 0.80f);
        private static readonly Color CpuBadgeColor = new Color(0.35f, 0.35f, 0.38f, 0.75f);
        private static readonly Color CpuStatusBoxColor = new Color(0.16f, 0.14f, 0.12f, 0.95f);
        private static readonly Color NotReadyStatusBoxColor = new Color(0.22f, 0.18f, 0.14f, 0.95f);
        private static readonly Color ReadyStatusBoxColor = new Color(0.16f, 0.55f, 0.26f, 1f);

        [Header("UI References")]
        [SerializeField] private Image readyOutline;
        [SerializeField] private Image colorIndicator;
        [SerializeField] private Image characterIcon;
        [SerializeField] private TextMeshProUGUI playerLabel;
        [SerializeField] private TextMeshProUGUI roleTag;
        [SerializeField] private Image statusBoxBackground;
        [SerializeField] private Image progressBarFill;
        [SerializeField] private TextMeshProUGUI statusText;

        [Header("Default State")]
        [SerializeField] private int playerNumber = 1;
        [SerializeField] private int colorIndex;

        public int PlayerNumber => playerNumber;
        public int ColorIndex => colorIndex;
        public string ColorName => ColorNames[colorIndex];
        public Color CurrentColor => AvailableColors[colorIndex];
        public bool IsConnected { get; private set; }
        public bool IsReady { get; private set; }
        public bool IsCPU => !IsConnected;

        private float currentFill;

        private void Awake()
        {
            colorIndex = Mathf.Clamp(colorIndex, 0, AvailableColors.Length - 1);
            RefreshVisuals();
        }

        public void Initialize(int number, int defaultColorIndex)
        {
            playerNumber = number;
            colorIndex = ((defaultColorIndex % AvailableColors.Length) + AvailableColors.Length) % AvailableColors.Length;
            IsConnected = false;
            IsReady = false;
            currentFill = 0f;
            RefreshVisuals();
        }

        public void JoinAsHuman(bool[] usedByHumans)
        {
            IsConnected = true;
            IsReady = false;

            int preferred = Mathf.Clamp(playerNumber - 1, 0, AvailableColors.Length - 1);
            if (usedByHumans != null && usedByHumans[preferred])
            {
                colorIndex = FindFirstAvailableColor(preferred, usedByHumans);
            }
            else
            {
                colorIndex = preferred;
            }

            RefreshVisuals();
            AudioManager.Instance?.PlayTapJoinSwap();
        }

        public void CycleColor(bool[] usedByHumans)
        {
            colorIndex = FindFirstAvailableColor(colorIndex, usedByHumans);
            RefreshVisuals();
            AudioManager.Instance?.PlayTapJoinSwap();
        }

        public void SetColorIndex(int index)
        {
            colorIndex = ((index % AvailableColors.Length) + AvailableColors.Length) % AvailableColors.Length;
            RefreshVisuals();
        }

        private static int FindFirstAvailableColor(int startAfter, bool[] usedColors)
        {
            for (int step = 1; step <= AvailableColors.Length; step++)
            {
                int candidate = (startAfter + step) % AvailableColors.Length;
                if (usedColors == null || !usedColors[candidate])
                {
                    return candidate;
                }
            }

            return startAfter;
        }

        public void SetReady(bool ready)
        {
            IsReady = ready;
            currentFill = ready ? 1f : 0f;
            RefreshVisuals();
            if (ready)
            {
                AudioManager.Instance?.PlayPlayerReady();
            }
            else
            {
                AudioManager.Instance?.PlayTapJoinSwap();
            }
        }

        public void SetHoldProgress(float normalizedProgress)
        {
            currentFill = Mathf.Clamp01(normalizedProgress);
            if (progressBarFill != null)
            {
                progressBarFill.fillAmount = currentFill;
            }
        }

        public void DrainHoldProgress(float drainSpeed, float deltaTime)
        {
            if (IsReady || currentFill <= 0f)
            {
                return;
            }

            currentFill = Mathf.MoveTowards(currentFill, 0f, drainSpeed * deltaTime);
            if (progressBarFill != null)
            {
                progressBarFill.fillAmount = currentFill;
            }
        }

        public void RefreshVisuals()
        {
            Color slotColor = AvailableColors[colorIndex];

            if (colorIndicator != null)
            {
                colorIndicator.color = IsConnected ? slotColor : CpuBadgeColor;
            }

            if (characterIcon != null)
            {
                characterIcon.color = IsConnected
                    ? Color.Lerp(slotColor, Color.white, 0.25f)
                    : CpuSilhouetteColor;
            }

            if (playerLabel != null)
            {
                playerLabel.text = $"PLAYER {playerNumber}";
            }

            if (roleTag != null)
            {
                roleTag.text = IsConnected ? "PLAYER" : "CPU";
                roleTag.color = IsConnected ? slotColor : new Color(0.80f, 0.78f, 0.72f, 0.85f);
            }

            if (statusText != null)
            {
                if (!IsConnected)
                {
                    statusText.text = "CPU";
                }
                else
                {
                    statusText.text = IsReady ? "READY" : "NOT READY";
                }
            }

            if (statusBoxBackground != null)
            {
                if (!IsConnected)
                {
                    statusBoxBackground.color = CpuStatusBoxColor;
                }
                else
                {
                    statusBoxBackground.color = IsReady ? ReadyStatusBoxColor : NotReadyStatusBoxColor;
                }
            }

            if (progressBarFill != null)
            {
                progressBarFill.color = slotColor;
                progressBarFill.fillAmount = IsReady ? 1f : currentFill;
            }

            if (readyOutline != null)
            {
                readyOutline.enabled = IsReady;
                readyOutline.color = slotColor;
            }
        }
    }
}

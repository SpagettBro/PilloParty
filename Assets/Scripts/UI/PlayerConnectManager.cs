using System;
using PilloParty.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PilloParty.UI
{
    [Serializable]
    public struct PlayerLineupEntry
    {
        public int slotIndex;
        public string colorName;
        public Color color;
        public bool isCPU;
    }

    /// <summary>
    /// Manages 4-slot Pillo lobby connection, unique color assignment,
    /// 3s hold-to-ready, and a cancellable 3.0s countdown to load BoardGamePlaceholder.
    /// </summary>
    public class PlayerConnectManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerSlotUI[] slots = new PlayerSlotUI[4];
        [SerializeField] private GameObject allReadyBanner;
        [SerializeField] private TextMeshProUGUI allReadyBannerText;
        [SerializeField] private StartToLobbyController startToLobbyController;

        [Header("Timing")]
        [SerializeField] private float tapMaxDuration = 0.35f;
        [SerializeField] private float holdReadyDuration = 3.0f;
        [SerializeField] private float progressDrainSpeed = 2.5f;
        [SerializeField] private float startCountdownDuration = 3.0f;

        private readonly bool[] externalHeld = new bool[4];
        private readonly bool[] wasHeld = new bool[4];
        private readonly float[] pressTimers = new float[4];
        private readonly bool[] holdCompleted = new bool[4];

        private bool isCountingDownToStart;
        private float startCountdownTimer;
        private int lastDisplayedSecond = -1;
        private bool matchStarted;

        public void Configure(
            PlayerSlotUI[] slotRefs,
            GameObject readyBanner,
            TextMeshProUGUI readyBannerText,
            StartToLobbyController controller)
        {
            slots = slotRefs;
            allReadyBanner = readyBanner;
            allReadyBannerText = readyBannerText;
            startToLobbyController = controller;
        }

        /// <summary>
        /// Public entry point for the Pillo SDK to drive slot input without rewriting UI logic.
        /// </summary>
        public void SetSlotInputHeld(int slotIndex, bool isHeld)
        {
            if (slotIndex < 0 || slotIndex >= 4)
            {
                return;
            }

            externalHeld[slotIndex] = isHeld;
        }

        private void Awake()
        {
            if (allReadyBanner != null && allReadyBannerText == null)
            {
                allReadyBannerText = allReadyBanner.GetComponentInChildren<TextMeshProUGUI>(true);
            }
        }

        private void OnEnable()
        {
            matchStarted = false;
            ResetCountdown();

            for (int i = 0; i < 4; i++)
            {
                externalHeld[i] = false;
                wasHeld[i] = false;
                pressTimers[i] = 0f;
                holdCompleted[i] = false;
            }

            UpdateLobbyStatus();
        }

        private void OnDisable()
        {
            for (int i = 0; i < 4; i++)
            {
                externalHeld[i] = false;
                wasHeld[i] = false;
                pressTimers[i] = 0f;
                holdCompleted[i] = false;
            }
        }

        private void Update()
        {
            if (matchStarted || slots == null)
            {
                return;
            }

            Keyboard keyboard = Keyboard.current;
            bool anySlotCharging = false;

            for (int i = 0; i < slots.Length && i < 4; i++)
            {
                PlayerSlotUI slot = slots[i];
                if (slot == null)
                {
                    continue;
                }

                bool keyboardHeld = false;
                if (keyboard != null)
                {
                    KeyControl key = GetSlotKey(keyboard, i);
                    keyboardHeld = key != null && key.isPressed;
                }

                bool isHeldNow = keyboardHeld || externalHeld[i];

                if (isHeldNow && !wasHeld[i])
                {
                    pressTimers[i] = 0f;
                    holdCompleted[i] = false;
                }

                if (isHeldNow)
                {
                    pressTimers[i] += Time.deltaTime;

                    if (!slot.IsReady && !holdCompleted[i])
                    {
                        anySlotCharging = true;
                        float normalized = Mathf.Clamp01(pressTimers[i] / holdReadyDuration);
                        slot.SetHoldProgress(normalized);

                        if (pressTimers[i] >= holdReadyDuration)
                        {
                            holdCompleted[i] = true;
                            if (!slot.IsConnected)
                            {
                                slot.JoinAsHuman(GetUsedColorsByHumans(excludeSlotIndex: i));
                            }
                            slot.SetReady(true);
                            ReassignCpuUnusedColors();
                            UpdateLobbyStatus();
                        }
                    }
                }
                else
                {
                    if (wasHeld[i] && !holdCompleted[i] && pressTimers[i] < tapMaxDuration)
                    {
                        HandleQuickTap(i, slot);
                    }

                    if (!slot.IsReady)
                    {
                        slot.DrainHoldProgress(progressDrainSpeed, Time.deltaTime);
                    }

                    pressTimers[i] = 0f;
                    holdCompleted[i] = false;
                }

                wasHeld[i] = isHeldNow;
            }

            if (anySlotCharging)
            {
                AudioManager.Instance?.StartHoldCharge();
            }
            else
            {
                AudioManager.Instance?.StopHoldCharge();
            }

            if (isCountingDownToStart)
            {
                startCountdownTimer += Time.deltaTime;
                UpdateCountdownBannerText();

                if (startCountdownTimer >= startCountdownDuration)
                {
                    TriggerMatchStart();
                }
            }
        }

        private void HandleQuickTap(int slotIndex, PlayerSlotUI slot)
        {
            bool[] usedColors = GetUsedColorsByHumans(excludeSlotIndex: slotIndex);

            if (!slot.IsConnected)
            {
                slot.JoinAsHuman(usedColors);
            }
            else if (slot.IsReady)
            {
                // Single-button Pillo input: tapping while READY unlocks back to NOT READY
                slot.SetReady(false);
            }
            else
            {
                slot.CycleColor(usedColors);
            }

            ReassignCpuUnusedColors();
            UpdateLobbyStatus();
        }

        private bool[] GetUsedColorsByHumans(int excludeSlotIndex)
        {
            bool[] used = new bool[PlayerSlotUI.AvailableColors.Length];
            for (int i = 0; i < slots.Length && i < 4; i++)
            {
                if (i == excludeSlotIndex || slots[i] == null)
                {
                    continue;
                }

                if (slots[i].IsConnected)
                {
                    used[slots[i].ColorIndex] = true;
                }
            }

            return used;
        }

        private void ReassignCpuUnusedColors()
        {
            bool[] used = GetUsedColorsByHumans(excludeSlotIndex: -1);
            for (int i = 0; i < slots.Length && i < 4; i++)
            {
                if (slots[i] == null || slots[i].IsConnected)
                {
                    continue;
                }

                for (int c = 0; c < used.Length; c++)
                {
                    if (!used[c])
                    {
                        used[c] = true;
                        slots[i].SetColorIndex(c);
                        break;
                    }
                }
            }
        }

        private void UpdateLobbyStatus()
        {
            int humanCount = 0;
            int readyCount = 0;

            for (int i = 0; i < slots.Length && i < 4; i++)
            {
                if (slots[i] != null && slots[i].IsConnected)
                {
                    humanCount++;
                    if (slots[i].IsReady)
                    {
                        readyCount++;
                    }
                }
            }

            bool allReady = humanCount >= 1 && readyCount == humanCount;

            if (allReady)
            {
                if (!isCountingDownToStart)
                {
                    isCountingDownToStart = true;
                    startCountdownTimer = 0f;
                    lastDisplayedSecond = -1;
                    UpdateCountdownBannerText();
                }
            }
            else
            {
                ResetCountdown();
            }

            if (allReadyBanner != null)
            {
                allReadyBanner.SetActive(allReady);
            }
        }

        private void ResetCountdown()
        {
            isCountingDownToStart = false;
            startCountdownTimer = 0f;
            lastDisplayedSecond = -1;
        }

        private void UpdateCountdownBannerText()
        {
            float remaining = Mathf.Max(0.01f, startCountdownDuration - startCountdownTimer);
            int displaySeconds = Mathf.Clamp(Mathf.CeilToInt(remaining), 1, Mathf.CeilToInt(startCountdownDuration));

            if (displaySeconds != lastDisplayedSecond)
            {
                lastDisplayedSecond = displaySeconds;

                if (allReadyBannerText != null)
                {
                    allReadyBannerText.text = $"ALL READY! STARTING IN {displaySeconds}...\n(TAP PILLO TO CANCEL)";
                }

                AudioManager.Instance?.PlayTapJoinSwap();
            }
        }

        private void TriggerMatchStart()
        {
            matchStarted = true;
            ResetCountdown();
            AudioManager.Instance?.PlayAllReadyStart();

            PlayerLineupEntry[] lineup = new PlayerLineupEntry[4];
            for (int i = 0; i < 4; i++)
            {
                PlayerSlotUI slot = i < slots.Length ? slots[i] : null;
                lineup[i] = new PlayerLineupEntry
                {
                    slotIndex = i,
                    colorName = slot != null ? slot.ColorName : PlayerSlotUI.ColorNames[i],
                    color = slot != null ? slot.CurrentColor : PlayerSlotUI.AvailableColors[i],
                    isCPU = slot == null || slot.IsCPU
                };

                Debug.Log($"[Lobby Lineup] Slot {lineup[i].slotIndex + 1}: Color={lineup[i].colorName}, isCPU={lineup[i].isCPU}");
            }

            if (startToLobbyController != null)
            {
                startToLobbyController.StartMatch(lineup);
            }
        }

        private static KeyControl GetSlotKey(Keyboard keyboard, int index)
        {
            switch (index)
            {
                case 0: return keyboard.digit1Key;
                case 1: return keyboard.digit2Key;
                case 2: return keyboard.digit3Key;
                case 3: return keyboard.digit4Key;
                default: return null;
            }
        }
    }
}

using UnityEngine;

namespace PilloParty.Audio
{
    /// <summary>
    /// Centralized audio manager for Game Start and lobby SFX/BGM.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource chargeSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Clips")]
        [SerializeField] private AudioClip bgmCozyMeadow;
        [SerializeField] private AudioClip sfxSignDrop;
        [SerializeField] private AudioClip sfxTapJoinSwap;
        [SerializeField] private AudioClip sfxHoldCharge;
        [SerializeField] private AudioClip sfxPlayerReady;
        [SerializeField] private AudioClip sfxAllReadyStart;

        public void Configure(
            AudioSource bgm,
            AudioSource charge,
            AudioSource sfx,
            AudioClip bgmClip,
            AudioClip signDrop,
            AudioClip tapJoinSwap,
            AudioClip holdCharge,
            AudioClip playerReady,
            AudioClip allReadyStart)
        {
            bgmSource = bgm;
            chargeSource = charge;
            sfxSource = sfx;
            bgmCozyMeadow = bgmClip;
            sfxSignDrop = signDrop;
            sfxTapJoinSwap = tapJoinSwap;
            sfxHoldCharge = holdCharge;
            sfxPlayerReady = playerReady;
            sfxAllReadyStart = allReadyStart;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        private void Start()
        {
            if (bgmSource != null && bgmCozyMeadow != null)
            {
                bgmSource.clip = bgmCozyMeadow;
                bgmSource.loop = true;
                if (!bgmSource.isPlaying)
                {
                    bgmSource.Play();
                }
            }
        }

        public void PlaySignDrop()
        {
            PlayOneShot(sfxSignDrop, 0.85f);
        }

        public void PlayTapJoinSwap()
        {
            PlayOneShot(sfxTapJoinSwap, 0.85f);
        }

        public void PlayPlayerReady()
        {
            PlayOneShot(sfxPlayerReady, 0.9f);
        }

        public void PlayAllReadyStart()
        {
            PlayOneShot(sfxAllReadyStart, 0.95f);
        }

        public void StartHoldCharge()
        {
            if (chargeSource == null || sfxHoldCharge == null || chargeSource.isPlaying)
            {
                return;
            }

            chargeSource.clip = sfxHoldCharge;
            chargeSource.loop = false;
            chargeSource.Play();
        }

        public void StopHoldCharge()
        {
            if (chargeSource != null && chargeSource.isPlaying)
            {
                chargeSource.Stop();
            }
        }

        private void PlayOneShot(AudioClip clip, float volume)
        {
            if (sfxSource != null && clip != null)
            {
                sfxSource.PlayOneShot(clip, volume);
            }
        }
    }
}

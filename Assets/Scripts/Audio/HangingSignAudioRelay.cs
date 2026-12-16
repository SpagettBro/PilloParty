using UnityEngine;
using PilloParty.Audio;

namespace PilloParty.Audio
{
    /// <summary>
    /// Plays the sign drop thud when HangingSign lands at the bottom of its drop animation.
    /// </summary>
    public class HangingSignAudioRelay : MonoBehaviour
    {
        [SerializeField] private float impactDelay = 0.65f;

        private void OnEnable()
        {
            CancelInvoke(nameof(PlayImpact));
            Invoke(nameof(PlayImpact), impactDelay);
        }

        private void OnDisable()
        {
            CancelInvoke(nameof(PlayImpact));
        }

        private void PlayImpact()
        {
            AudioManager.Instance?.PlaySignDrop();
        }
    }
}

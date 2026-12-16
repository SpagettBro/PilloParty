using UnityEngine;

namespace PilloParty.Visuals
{
    /// <summary>
    /// Glides birds across the upper sky or flutters butterflies near lower bushes.
    /// </summary>
    public class SkyGlider : MonoBehaviour
    {
        [SerializeField] private float horizontalSpeed = 65f;
        [SerializeField] private float bobAmplitude = 12f;
        [SerializeField] private float bobFrequency = 2.2f;
        [SerializeField] private float minX = -1150f;
        [SerializeField] private float maxX = 1150f;
        [SerializeField] private float phaseOffset;

        private RectTransform rectTransform;
        private float baseY;

        public void Configure(float speedX, float amplitudeY, float freqY, float leftX, float rightX, float phase)
        {
            horizontalSpeed = speedX;
            bobAmplitude = amplitudeY;
            bobFrequency = freqY;
            minX = leftX;
            maxX = rightX;
            phaseOffset = phase;
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                baseY = rectTransform.anchoredPosition.y;
            }
        }

        private void Update()
        {
            if (rectTransform == null)
            {
                return;
            }

            Vector2 pos = rectTransform.anchoredPosition;
            pos.x += horizontalSpeed * Time.deltaTime;
            if (horizontalSpeed > 0f && pos.x > maxX)
            {
                pos.x = minX;
            }
            else if (horizontalSpeed < 0f && pos.x < minX)
            {
                pos.x = maxX;
            }

            pos.y = baseY + Mathf.Sin(Time.time * bobFrequency + phaseOffset) * bobAmplitude;
            rectTransform.anchoredPosition = pos;
        }
    }
}

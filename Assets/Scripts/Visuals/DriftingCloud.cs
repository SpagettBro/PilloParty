using UnityEngine;

namespace PilloParty.Visuals
{
    /// <summary>
    /// Smoothly drifts a UI cloud horizontally across the sky and wraps seamlessly.
    /// </summary>
    public class DriftingCloud : MonoBehaviour
    {
        [SerializeField] private float speed = 24f;
        [SerializeField] private float leftBound = -1250f;
        [SerializeField] private float rightBound = 1250f;

        private RectTransform rectTransform;

        public void Configure(float driftSpeed, float minX, float maxX)
        {
            speed = driftSpeed;
            leftBound = minX;
            rightBound = maxX;
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
        }

        private void Update()
        {
            if (rectTransform == null)
            {
                return;
            }

            Vector2 pos = rectTransform.anchoredPosition;
            pos.x += speed * Time.deltaTime;
            if (speed > 0f && pos.x > rightBound)
            {
                pos.x = leftBound;
            }
            else if (speed < 0f && pos.x < leftBound)
            {
                pos.x = rightBound;
            }

            rectTransform.anchoredPosition = pos;
        }
    }
}

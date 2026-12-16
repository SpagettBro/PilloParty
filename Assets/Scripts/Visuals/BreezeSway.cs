using UnityEngine;

namespace PilloParty.Visuals
{
    /// <summary>
    /// Applies a gentle sine-wave Z-rotation sway (-2.5 to +2.5 degrees) to meadow foliage.
    /// </summary>
    public class BreezeSway : MonoBehaviour
    {
        [SerializeField] private float maxAngle = 2.5f;
        [SerializeField] private float frequency = 1.2f;
        [SerializeField] private float phaseOffset;

        private RectTransform rectTransform;
        private float baseZ;

        public void Configure(float angle, float freq, float phase)
        {
            maxAngle = angle;
            frequency = freq;
            phaseOffset = phase;
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            baseZ = rectTransform != null ? rectTransform.localEulerAngles.z : transform.localEulerAngles.z;
        }

        private void Update()
        {
            float sway = Mathf.Sin(Time.time * frequency + phaseOffset) * maxAngle;
            if (rectTransform != null)
            {
                Vector3 euler = rectTransform.localEulerAngles;
                euler.z = baseZ + sway;
                rectTransform.localEulerAngles = euler;
            }
            else
            {
                Vector3 euler = transform.localEulerAngles;
                euler.z = baseZ + sway;
                transform.localEulerAngles = euler;
            }
        }
    }
}

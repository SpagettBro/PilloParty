using UnityEngine;
using UnityEngine.UI;

namespace PilloParty.Visuals
{
    /// <summary>
    /// Gently animates soft floating pollen/firefly UI dots across the meadow.
    /// </summary>
    public class AmbientFloatingParticles : MonoBehaviour
    {
        [SerializeField] private RectTransform[] particles;
        [SerializeField] private float driftSpeedY = 14f;
        [SerializeField] private float swayAmplitudeX = 18f;
        [SerializeField] private float minY = -480f;
        [SerializeField] private float maxY = 260f;

        private float[] baseX;
        private float[] speeds;
        private float[] phases;

        public void SetParticles(RectTransform[] particleRects)
        {
            particles = particleRects;
            CacheInitialData();
        }

        private void Awake()
        {
            CacheInitialData();
        }

        private void CacheInitialData()
        {
            if (particles == null)
            {
                return;
            }

            baseX = new float[particles.Length];
            speeds = new float[particles.Length];
            phases = new float[particles.Length];

            for (int i = 0; i < particles.Length; i++)
            {
                if (particles[i] != null)
                {
                    baseX[i] = particles[i].anchoredPosition.x;
                }
                speeds[i] = driftSpeedY * (0.7f + (i % 4) * 0.2f);
                phases[i] = i * 1.15f;
            }
        }

        private void Update()
        {
            if (particles == null || baseX == null)
            {
                return;
            }

            for (int i = 0; i < particles.Length; i++)
            {
                RectTransform rt = particles[i];
                if (rt == null)
                {
                    continue;
                }

                Vector2 pos = rt.anchoredPosition;
                pos.y += speeds[i] * Time.deltaTime;
                if (pos.y > maxY)
                {
                    pos.y = minY;
                }

                pos.x = baseX[i] + Mathf.Sin(Time.time * 0.9f + phases[i]) * swayAmplitudeX;
                rt.anchoredPosition = pos;
            }
        }
    }
}

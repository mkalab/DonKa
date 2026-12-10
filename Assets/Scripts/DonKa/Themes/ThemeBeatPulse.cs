using UnityEngine;

namespace DonKa
{
    public class ThemeBeatPulse : MonoBehaviour
    {
        [SerializeField, Range(0f, 0.3f)] private float strength = 0.03f;

        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        private void Update()
        {
            BeatClock clock = BeatClock.Instance;
            if (clock == null) return;

            float k = 1f - clock.Phase(1f);
            transform.localScale = _baseScale * (1f + strength * k * k);
        }
    }
}
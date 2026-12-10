using UnityEngine;

namespace DonKa
{
    public class KiaiToggle : MonoBehaviour
    {
        [SerializeField] private GameObject[] activeDuringKiai;
        [SerializeField] private GameObject[] activeOutsideKiai;
        [SerializeField] private OneShotEffect[] onKiaiStart;
        [SerializeField] private OneShotEffect[] onKiaiEnd;

        private void OnEnable()
        {
            BeatClock clock = BeatClock.Instance;
            if (clock == null)
            {
                Debug.LogError("[KiaiToggle] No BeatClock exists in the scene.", this);
                return;
            }

            clock.KiaiChanged += OnKiaiChanged;
            Apply(clock.IsKiai, false);
        }

        private void OnDisable()
        {
            if (BeatClock.Instance != null) BeatClock.Instance.KiaiChanged -= OnKiaiChanged;
        }

        private void OnKiaiChanged(bool kiai)
        {
            Apply(kiai, true);
        }

        private void Apply(bool kiai, bool playEffect)
        {
            SetAll(activeDuringKiai, kiai);
            SetAll(activeOutsideKiai, !kiai);

            if (!playEffect) return;

            OneShotEffect[] effects = kiai ? onKiaiStart : onKiaiEnd;
            for(int i = 0; i < effects.Length; i++)
            {
                if (effects[i] == null) continue;
                effects[i].Play();
            }
        }

        private void SetAll(GameObject[] targets, bool active)
        {
            for (int i = 0; i < targets.Length; i++)
            {
                if (targets[i] == null || targets[i] == gameObject) continue;   // tự tắt mình thì script ngừng chạy
                targets[i].SetActive(active);
            }
        }
    }
}
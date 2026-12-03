using UnityEngine;

namespace DonKa
{
    /// Bật/tắt các object (lửa quanh vòng judgment, lớp nền, đèn...) theo kiai,
    /// kèm hiệu ứng một lượt khi vào hoặc ra kiai.
    /// Script đặt trên object LUÔN BẬT; các object được bật/tắt phải là object KHÁC.
    public class KiaiToggle : MonoBehaviour
    {
        [SerializeField] private GameObject[] activeDuringKiai;
        [SerializeField] private GameObject[] activeOutsideKiai;
        [SerializeField] private OneShotEffect onKiaiStart;
        [SerializeField] private OneShotEffect onKiaiEnd;

        private void OnEnable()
        {
            BeatClock clock = BeatClock.Instance;
            if (clock == null)
            {
                Debug.LogError("[KiaiToggle] Scene chưa có BeatClock.", this);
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

            OneShotEffect effect = kiai ? onKiaiStart : onKiaiEnd;
            if (effect != null) effect.Play();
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
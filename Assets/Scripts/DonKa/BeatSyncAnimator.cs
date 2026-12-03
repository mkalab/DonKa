using UnityEngine;

namespace DonKa
{
    /// Cho một Animator (linh vật, nền, vật trang trí) chạy theo nhịp bài hát:
    /// đoạn nhạc chậm thì animation chậm, đoạn nhanh thì nhanh, đổi BPM thì đổi theo.
    /// Kiai (tùy chọn): chuyển sang state riêng, vẫn bám nhịp.
    [RequireComponent(typeof(Animator))]
    public class BeatSyncAnimator : MonoBehaviour
    {
        [SerializeField] private string stateName;
        [Tooltip("Số beat cho một vòng lặp của clip")]
        [SerializeField, Min(0.25f)] private float loopBeats = 1f;

        [Header("Kiai (tùy chọn)")]
        [Tooltip("Để trống = kiai không đổi animation")]
        [SerializeField] private string kiaiStateName;
        [SerializeField, Min(0.25f)] private float kiaiLoopBeats = 1f;

        private Animator _animator;
        private int _normalHash;
        private int _kiaiHash;
        private int _hash;
        private float _loop;
        private bool _ready;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _normalHash = AnimHashes.Get(stateName);
            _kiaiHash = AnimHashes.Get(kiaiStateName);
        }

        private void OnEnable()
        {
            _ready = false;
            if (BeatClock.Instance != null) BeatClock.Instance.KiaiChanged += OnKiaiChanged;
        }

        private void OnDisable()
        {
            if (BeatClock.Instance != null) BeatClock.Instance.KiaiChanged -= OnKiaiChanged;
            if (_animator != null) _animator.speed = 1f;
        }

        private void Update()
        {
            if (!_ready && !TryInit()) return;

            _animator.Play(_hash, 0, BeatClock.Instance.Phase(_loop));
        }

        // Kiểm tra state ở frame đầu của Update, khi Animator đã khởi tạo xong (OnEnable chưa chắc)
        private bool TryInit()
        {
            if (BeatClock.Instance == null)
            {
                Debug.LogError("[BeatSyncAnimator] Scene chưa có BeatClock.", this);
                enabled = false;
                return false;
            }

            if (!_animator.HasState(0, _normalHash))
            {
                Debug.LogWarning($"[BeatSyncAnimator] Controller của '{name}' không có state '{stateName}'.", this);
                enabled = false;
                return false;
            }

            if (_kiaiHash != 0 && !_animator.HasState(0, _kiaiHash))
            {
                Debug.LogWarning($"[BeatSyncAnimator] Controller của '{name}' không có state kiai '{kiaiStateName}'.", this);
                _kiaiHash = 0;
            }

            _animator.speed = 0f;
            _ready = true;
            Select(BeatClock.Instance.IsKiai);
            return true;
        }

        private void OnKiaiChanged(bool kiai)
        {
            if (_ready) Select(kiai);
        }

        private void Select(bool kiai)
        {
            bool useKiai = kiai && _kiaiHash != 0;
            _hash = useKiai ? _kiaiHash : _normalHash;
            _loop = useKiai ? kiaiLoopBeats : loopBeats;

            _animator.Play(_hash, 0, BeatClock.Instance.Phase(_loop));
            _animator.Update(0f);
        }
    }
}
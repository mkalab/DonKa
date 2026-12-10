using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Animator))]
    public class BeatSyncAnimator : MonoBehaviour
    {
        [SerializeField] private string stateName;
        [SerializeField, Min(0.25f)] private float loopBeats = 1f;
        [SerializeField] private string kiaiStateName;
        [SerializeField, Min(0.25f)] private float kiaiLoopBeats = 1f;
        [SerializeField] private string markStateName;
        [SerializeField, Min(0)] private int markEveryBeats = 4;
        [SerializeField, Min(0.25f)] private float markDurationBeats = 1f;
        [SerializeField] private bool markDuringKiai;

        private Animator _animator;
        private int _normalHash;
        private int _kiaiHash;
        private int _markHash;
        private int _hash;
        private float _loop;
        private bool _ready;
        private bool _marking;
           private int _markStartBeat;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _normalHash = AnimHashes.Get(stateName);
            _kiaiHash = AnimHashes.Get(kiaiStateName);
            _markHash = AnimHashes.Get(markStateName);
        }

        private void OnEnable()
        {
            _ready = false;
            _marking = false;
            if (BeatClock.Instance == null) return;
            BeatClock.Instance.KiaiChanged += OnKiaiChanged;
            BeatClock.Instance.OnBeat += OnBeat;
        }

        private void OnDisable()
        {
            if (BeatClock.Instance != null)
            {
                BeatClock.Instance.KiaiChanged -= OnKiaiChanged;
                BeatClock.Instance.OnBeat -= OnBeat;
            }
            if (_animator != null) _animator.speed = 1f;
        }

        private void Update()
        {
            if (!_ready && !TryInit()) return;

            if (_marking)
            {
                float t = (float)((BeatClock.Instance.Beat - _markStartBeat) / markDurationBeats);
                if (t < 1f)
                {
                    _animator.Play(_markHash, 0, t);
                    return;
                }
                _marking = false;
            }

            _animator.Play(_hash, 0, BeatClock.Instance.Phase(_loop));
        }

        private bool TryInit()
        {
            if (BeatClock.Instance == null)
            {
                Debug.LogError("[BeatSyncAnimator] No BeatClock exists in the scene.", this);
                enabled = false;
                return false;
            }

            if (!_animator.HasState(0, _normalHash))
            {
                Debug.LogWarning($"[BeatSyncAnimator] The controller on '{name}' has no state named '{stateName}'.", this);
                enabled = false;
                return false;
            }

            if (_kiaiHash != 0 && !_animator.HasState(0, _kiaiHash))
            {
                Debug.LogWarning($"[BeatSyncAnimator] The controller on '{name}' has no kiai state named '{kiaiStateName}'.", this);
                _kiaiHash = 0;
            }

            if (_markHash != 0 && !_animator.HasState(0, _markHash))
            {
                Debug.LogWarning($"[BeatSyncAnimator] The controller on '{name}' has no mark state named '{markStateName}'.", this);
                _markHash = 0;
            }

            _animator.speed = 0f;
            _ready = true;
            Select(BeatClock.Instance.IsKiai);
            return true;
        }

        public void Configure(RuntimeAnimatorController controller, float newLoopBeats, float newKiaiLoopBeats)
        {
            if (_animator == null) _animator = GetComponent<Animator>();

            if (controller != null) _animator.runtimeAnimatorController = controller;
            if (newLoopBeats > 0f) loopBeats = newLoopBeats;
            if (newKiaiLoopBeats > 0f) kiaiLoopBeats = newKiaiLoopBeats;
            _ready = false;   // Update kế tiếp chạy lại TryInit để kiểm tra state trên controller mới
        }

        private void OnKiaiChanged(bool kiai)
        {
            if (_ready) Select(kiai);
        }

        private void OnBeat(int beat)
        {
            if (!_ready || _markHash == 0 || markEveryBeats <= 0) return;
            if (beat % markEveryBeats != 0) return;
            if (BeatClock.Instance.IsKiai && !markDuringKiai) return;

            _marking = true;
            _markStartBeat = beat;   // neo theo số beat nguyên, không theo thời điểm nhận event, nên không trôi
        }

        private void Select(bool kiai)
        {
            _marking = false;
            bool useKiai = kiai && _kiaiHash != 0;
            _hash = useKiai ? _kiaiHash : _normalHash;
            _loop = useKiai ? kiaiLoopBeats : loopBeats;

            _animator.Play(_hash, 0, BeatClock.Instance.Phase(_loop));
            _animator.Update(0f);
        }
    }
}
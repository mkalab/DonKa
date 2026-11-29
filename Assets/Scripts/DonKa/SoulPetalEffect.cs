using UnityEngine;

namespace DonKa
{
    public class SoulPetalEffect : MonoBehaviour
    {
        [SerializeField] private NoteFlyEffect flyEffect;
        [SerializeField] private string stateName;
        [SerializeField, Range(0f, 1f)] private float retriggerAt;
        [SerializeField] private SpriteRenderer spriteRenderer;

        private Animator _animator;
        private int _stateHash;
        private bool _playing;
        private bool _warned;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            _stateHash = AnimHashes.Get(stateName);

            spriteRenderer.enabled = false;
        }

        private void OnEnable()
        {
            flyEffect.Arrived += OnArrived;
        }

        private void OnDisable()
        {
            flyEffect.Arrived -= OnArrived;
        }

        private void Update()
        {
            if (!_playing) return;

            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            if (info.shortNameHash != _stateHash || info.normalizedTime < 1f) return;

            _playing = false;
            spriteRenderer.enabled = false;
        }

        private void OnArrived()
        {
            if (!_animator.HasState(0, _stateHash))
            {
                if (!_warned) Debug.LogWarning($"[SoulPetalEffect] Controller của '{name}' không có state '{stateName}'.", this);
                _warned = true;
                return;
            }

            // Đang chạy mà có note tới tiếp thì nhảy tới retriggerAt thay vì về frame đầu,
            // để chuỗi note dồn dập không giữ cánh hoa mãi ở đoạn đầu nhỏ xíu
            float start = _playing ? retriggerAt : 0f;

            spriteRenderer.enabled = true;
            _animator.Play(_stateHash, 0, start);
            _animator.Update(0f);
            _playing = true;
        }
    }
}
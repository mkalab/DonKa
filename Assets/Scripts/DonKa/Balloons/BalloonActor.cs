using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public class BalloonActor : BalloonPart
    {
        [SerializeField] private string blowState;
        [SerializeField] private string popState;
        [SerializeField] private string failState;
        [SerializeField] private bool hideWhenDone = true;

        private Animator _animator;
        private SpriteRenderer _spriteRenderer;
        private int _blowHash;
        private int _popHash;
        private int _failHash;
        private int _currentHash;
        private float _lastProgress;
        private bool _scrubbing;
        private bool _oneShot;

        public override bool IsDone => !_oneShot || IsStateFinished();

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            _blowHash = ToHash(blowState);
            _popHash = ToHash(popState);
            _failHash = ToHash(failState);

            _spriteRenderer.enabled = false;
        }

        private void Update()
        {
            if (!_oneShot || !hideWhenDone || !IsStateFinished()) return;

            _oneShot = false;
            _spriteRenderer.enabled = false;
        }

        public override void BeginBlow(float progress)
        {
            _lastProgress = progress;
            Enter(_blowHash, blowState, true, progress);
        }

        public override void SetProgress(float progress)
        {
            if (!_scrubbing) return;

            _lastProgress = progress;
            _animator.Play(_currentHash, 0, progress);
        }

        public override void Succeed()
        {
            if (_popHash != 0) Enter(_popHash, popState, false, 0f);
            else Enter(_blowHash, blowState, false, _lastProgress);
        }

        public override void Fail()
        {
            Enter(_failHash, failState, false, 0f);
        }

        public override void Hide()
        {
            _scrubbing = false;
            _oneShot = false;
            _spriteRenderer.enabled = false;

            // Rebind đưa Animator về state mặc định, để lần balloon sau không bắt đầu từ frame cuối của lần trước
            _animator.Rebind();
            _animator.speed = 1f;
        }

        private static int ToHash(string stateName)
        {
            return AnimHashes.Get(stateName);
        }

        private bool IsStateFinished()
        {
            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == _currentHash && info.normalizedTime >= 1f;
        }

        private void Enter(int hash, string stateName, bool scrub, float progress)
        {
            _scrubbing = false;
            _oneShot = false;

            if (hash == 0)
            {
                _spriteRenderer.enabled = false;
                return;
            }

            if (!_animator.HasState(0, hash))
            {
                Debug.LogWarning($"[BalloonActor] The controller on '{name}' has no state named '{stateName}'.", this);
                _spriteRenderer.enabled = false;
                return;
            }

            _spriteRenderer.enabled = true;
            _currentHash = hash;
            _scrubbing = scrub;
            _oneShot = !scrub;

            // speed = 0 để chỉ code (SetProgress) quyết định thời gian; Update(0f) để frame đầu đã đúng sprite
            _animator.speed = scrub ? 0f : 1f;
            _animator.Play(hash, 0, progress);
            _animator.Update(0f);
        }
    }
}
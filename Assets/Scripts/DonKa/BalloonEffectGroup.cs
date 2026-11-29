using UnityEngine;

namespace DonKa
{
    public class BalloonEffectGroup : MonoBehaviour
    {
        [SerializeField] private bool showOnSuccess = true;
        [SerializeField] private bool showOnFail;
        [SerializeField] private float delaySeconds;
        [SerializeField] private float maxSeconds = 1.5f;

        private Animator[] _animators;
        private bool _playing;
        private bool _pending;
        private float _startTime;

        public bool IsDone
        {
            get
            {
                if (!_playing) return true;
                if (_pending) return false;
                if (Time.time - _startTime >= maxSeconds) return true;

                for (int i = 0; i < _animators.Length; i++)
                {
                    if (!_animators[i].isActiveAndEnabled) continue;
                    if (_animators[i].GetCurrentAnimatorStateInfo(0).normalizedTime < 1f) return false;
                }
                return true;
            }
        }

        public void Play(bool popped)
        {
            if (popped ? !showOnSuccess : !showOnFail) return;

            if (_animators == null) _animators = GetComponentsInChildren<Animator>(true);

            _playing = true;
            _pending = true;

            // Nhóm đang tắt nên không tự đếm được: BalloonSequence gọi Tick() mỗi frame để bật đúng lúc
            _startTime = Time.time + delaySeconds;
            Tick();
        }

        public void Tick()
        {
            if (!_pending || Time.time < _startTime) return;

            _pending = false;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            _playing = false;
            _pending = false;
            gameObject.SetActive(false);
        }
    }
}
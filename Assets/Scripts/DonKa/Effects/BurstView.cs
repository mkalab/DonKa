using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Animator))]
    public class BurstView : MonoBehaviour
    {
        private Animator _animator;
        private int _hash;
        private float _age;

        void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public bool Play(int stateHash)
        {
            if (!_animator.HasState(0, stateHash)) return false;

            _hash = stateHash;
            _age = 0f;
            _animator.Play(stateHash, 0, 0f);
            _animator.Update(0f);   
            return true;
        }

        /// Gọi mỗi frame. true khi animation đã chạy hết một lượt (hoặc quá thời gian an toàn).
        public bool Tick(float deltaTime, float maxLifetime)
        {
            _age += deltaTime;
            if (_age >= maxLifetime) return true;

            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == _hash && info.normalizedTime >= 1f;
        }
    }
}
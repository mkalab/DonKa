using Unity.VisualScripting;
using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Animator))]
    public class NoteFlyView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer visual;
        

        private Animator _animator;
        private int _hash;
        private float _age;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public bool Play(Sprite sprite, int stateHash, Vector3 startPosition)
        {
            if (!_animator.HasState(0, stateHash)) return false;

            visual.sprite = sprite;
            _hash = stateHash;
            _age = 0f;

            transform.position = startPosition;
            _animator.Play(stateHash, 0, 0f);
            _animator.Update(0f);

            // Dời gốc để frame đầu của clip nằm đúng startPosition, dù clip được vẽ theo tọa độ tương đối hay tuyệt đối
            //Vector3 offset = startPosition - visual.transform.position;
            //offset.z = 0f;
            //transform.position += offset;
            return true;
        }

        public bool Tick(float deltaTime, float maxLifetime)
        {
            _age += deltaTime;
            if (_age >= maxLifetime) return true;

            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == _hash && info.normalizedTime >= 1f;
        }
    }
}
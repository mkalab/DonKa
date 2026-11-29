using System;
using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    public enum DonchanAnimation
    {
        Idle,
        Jump,
        BalloonSpitting,
    }

    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public class Donchan : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public DonchanAnimation anim;
            public string stateName;
        }

        [SerializeField] private Entry[] animations;

        private readonly Dictionary<DonchanAnimation, string> _stateNames = new Dictionary<DonchanAnimation, string>();
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            for (int i = 0; i < animations.Length; i++)
            {
                _stateNames[animations[i].anim] = animations[i].stateName;
            }

            _spriteRenderer.enabled = false;
        }

        public void Show()
        {
            _spriteRenderer.enabled = true;
        }

        public void Hide()
        {
            _spriteRenderer.enabled = false;

            // Rebind đưa Animator về state mặc định, để lần hiện sau không bắt đầu từ frame cuối của animation trước
            _animator.Rebind();
        }

        public bool Play(DonchanAnimation anim)
        {
            if (!TryGetHash(anim, out int hash)) return false;

            _animator.Play(hash, 0, 0f);
            _animator.Update(0f);
            return true;
        }

        public bool HasFinished(DonchanAnimation anim)
        {
            if (!_stateNames.TryGetValue(anim, out string stateName)) return true;

            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == AnimHashes.Get(stateName) && info.normalizedTime >= 1f;
        }

        private bool TryGetHash(DonchanAnimation anim, out int hash)
        {
            hash = 0;

            if (!_stateNames.TryGetValue(anim, out string stateName))
            {
                Debug.LogWarning($"[Donchan] '{name}' chưa khai báo state cho {anim}.", this);
                return false;
            }

            hash = AnimHashes.Get(stateName);
            if (_animator.HasState(0, hash)) return true;

            Debug.LogWarning($"[Donchan] Controller của '{name}' không có state '{stateName}'.", this);
            return false;
        }
    }
}
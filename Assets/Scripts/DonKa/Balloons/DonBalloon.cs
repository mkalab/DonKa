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
    public class DonBalloon : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public DonchanAnimation anim;
            public string stateName;
            public bool syncToBeat;
            [Min(0.25f)] public float loopBeats;
        }

        [SerializeField] private Entry[] animations;
        public event Action OnJumpStateFinished;
        public event Action<DonchanAnimation> OnOneShotAnimationFinished;
        public event Action<string> Marked;

        private readonly Dictionary<DonchanAnimation, string> _stateNames = new Dictionary<DonchanAnimation, string>();
        private readonly Dictionary<DonchanAnimation, Entry> _entries = new Dictionary<DonchanAnimation, Entry>();
        private int _syncHash;
        private float _syncLoopBeats;
        private DonchanAnimation? _monitoredAnimation;
        private Animator _animator;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            for (int i = 0; i < animations.Length; i++)
            {
                _stateNames[animations[i].anim] = animations[i].stateName;
                _entries[animations[i].anim] = animations[i];
            }

            _spriteRenderer.enabled = false;
            
        }

        private void Update()
        {
            if (_syncHash != 0)
                _animator.Play(_syncHash, 0, BeatClock.Instance.Phase(_syncLoopBeats));

            NotifyMonitoredAnimationFinished();
        }

        public void Show()
        {
            _spriteRenderer.enabled = true;
        }

        public void Hide()
        {
            _spriteRenderer.enabled = false;
            _animator.Rebind();
            _syncHash = 0;
            _animator.speed = 1f;
            _monitoredAnimation = null;
        }

        public bool Play(DonchanAnimation anim)
        {
            if (!TryGetHash(anim, out int hash)) return false;

            // _animator.Play(hash, 0, 0f);
            Entry entry = _entries[anim];
            bool synced = entry.syncToBeat;
            _syncHash = synced ? hash : 0;
            _syncLoopBeats = entry.loopBeats > 0f ? entry.loopBeats : 1f;
            _monitoredAnimation = anim == DonchanAnimation.Jump || anim == DonchanAnimation.BalloonSpitting
                ? anim
                : (DonchanAnimation?)null;

            _animator.speed = synced ? 0f : 1f;
            _animator.Play(hash, 0, synced ? BeatClock.Instance.Phase(_syncLoopBeats) : 0f);
            _animator.Update(0f);
            return true;
        }

        public bool HasFinished(DonchanAnimation anim)
        {
            bool finished = IsStateFinished(anim);
            if (finished && _monitoredAnimation == anim)
                NotifyMonitoredAnimationFinished();
            return finished;
        }

        private bool IsStateFinished(DonchanAnimation anim)
        {
            if (!_stateNames.TryGetValue(anim, out string stateName)) return true;
            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == AnimHashes.Get(stateName) && info.normalizedTime >= 1f;
        }

        private void NotifyMonitoredAnimationFinished()
        {
            if (!_monitoredAnimation.HasValue || !IsStateFinished(_monitoredAnimation.Value)) return;

            DonchanAnimation finishedAnimation = _monitoredAnimation.Value;
            _monitoredAnimation = null;

            if (finishedAnimation == DonchanAnimation.Jump)
                OnJumpStateFinished?.Invoke();
            OnOneShotAnimationFinished?.Invoke(finishedAnimation);
        }

        private bool TryGetHash(DonchanAnimation anim, out int hash)
        {
            hash = 0;

            if (!_stateNames.TryGetValue(anim, out string stateName))
            {
                Debug.LogWarning($"[DonBalloon] No state is configured for {anim} on '{name}'.", this);
                return false;
            }

            hash = AnimHashes.Get(stateName);
            if (_animator.HasState(0, hash)) return true;

            Debug.LogWarning($"[DonBalloon] The controller on '{name}' has no state named '{stateName}'.", this);
            return false;
        }

        public void Mark(string key)
        {
            Marked?.Invoke(key);
        }
    }
}
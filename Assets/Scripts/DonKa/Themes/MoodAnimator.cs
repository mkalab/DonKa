using System;
using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Animator))]
    public class MoodAnimator : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            public NoteMood mood;
            public string stateName;
            [Tooltip("Tick nếu state này phải tự chạy theo thời gian riêng. Mặc định: do pha toàn cục điều khiển.")]
            public bool freeRun;
        }

        struct Resolved
        {
            public int hash;
            public bool freeRun;
        }

        [SerializeField] Entry[] states;

        private Animator _animator;
        private readonly Dictionary<NoteMood, Resolved> table = new Dictionary<NoteMood, Resolved>();

        private int _currentHash;
        private bool _currentSynced;

        void Awake()
        {
            _animator = GetComponent<Animator>();

            for (int i = 0; i < states.Length; i++)
            {
                table[states[i].mood] = new Resolved
                {
                    hash = AnimHashes.Get(states[i].stateName),
                    freeRun = states[i].freeRun
                };
            }

            if (!table.ContainsKey(NoteMood.Idle))
                Debug.LogError($"[MoodAnimator] Prefab '{name}' is missing the Idle mood; all prefabs must include it.", this);
        }

        public void Apply(NoteMood mood)
        {
            _currentHash = 0;
            _currentSynced = false;

            if (!TryResolve(mood, out Resolved r)) return;

            if (!_animator.HasState(0, r.hash))
            {
                Debug.LogWarning($"[MoodAnimator] The controller on '{name}' has no state for mood {mood}.", this);
                return;
            }

            _currentHash = r.hash;
            _currentSynced = !r.freeRun;

            // Đồng bộ: speed = 0 để CHỈ code (SetPhase) quyết định thời gian của animation
            _animator.speed = _currentSynced ? 0f : 1f;
            _animator.Play(r.hash, 0, 0f);
            _animator.Update(0f);   // áp dụng ngay, để frame đầu tiên được vẽ ra đã đúng sprite
        }

        /// phase: 0..1, cùng một giá trị cho mọi note trong một frame.
        public void SetPhase(float phase)
        {
            if (!_currentSynced) return;
            _animator.Play(_currentHash, 0, phase);
        }

        bool TryResolve(NoteMood mood, out Resolved r)
        {
            NoteMood m = mood;
            for (int i = 0; i < 4; i++)   // chuỗi dự phòng ngắn; giới hạn để không bao giờ lặp vô hạn
            {
                if (table.TryGetValue(m, out r)) return true;
                if (!Fallback(m, out m)) break;
            }

            r = default;
            return false;
        }

        // Angry rơi về Normal chứ không về Smile: hai biểu cảm trái ngược nhau.
        static bool Fallback(NoteMood mood, out NoteMood next)
        {
            switch (mood)
            {
                case NoteMood.BigSmile: next = NoteMood.Smile; return true;
                case NoteMood.Smile:
                case NoteMood.Angry: next = NoteMood.Idle; return true;
                default: next = NoteMood.Idle; return false;
            }
        }
    }
}
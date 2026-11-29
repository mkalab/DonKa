using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DonKa
{
    public class HitBurst : MonoBehaviour
    {
        [Serializable]
        public struct StateNames
        {
            public string small;
            public string big;
        }

        [SerializeField] private JudgementSystem judgement;
        [SerializeField] private SpriteRenderer anchor;

        [SerializeField] private BurstView prefab;
        [SerializeField] private StateNames good;
        [SerializeField] private StateNames ok;
        [SerializeField] private StateNames bad;
        [SerializeField] private float maxLifetime = 2f;

        struct Hashes
        {
            public int small, big;   
        }

        private Hashes _goodHashes, _okHashes, _badHashes;
        private ObjectPool<BurstView> _pool;
        private readonly List<BurstView> _active = new List<BurstView>();

        void Awake()
        {
            _goodHashes = ToHashes(good);
            _okHashes = ToHashes(ok);
            _badHashes = ToHashes(bad);

            _pool = new ObjectPool<BurstView>(
                createFunc: () => Instantiate(prefab, transform),
                actionOnGet: view => view.gameObject.SetActive(true),
                actionOnRelease: view => view.gameObject.SetActive(false),
                actionOnDestroy: view => Destroy(view.gameObject),
                defaultCapacity: 8);
        }

        static Hashes ToHashes(StateNames names)
        {
            return new Hashes
            {
                small = AnimHashes.Get(names.small),
                big = AnimHashes.Get(names.big)
            };
        }

        void OnEnable() 
        { 
            judgement.OnNoteHit += OnNoteHit; 
        }
        void OnDisable() 
        { 
            judgement.OnNoteHit -= OnNoteHit; 
        }

        void OnNoteHit(Judgement j, NoteType type)
        {
            Hashes h;
            switch (j)
            {
                case Judgement.Good: h = _goodHashes; break;
                case Judgement.Ok: h = _okHashes; break;
                case Judgement.Bad: h = _badHashes; break;
                default: return;
            }

            bool big = type == NoteType.BigDon || type == NoteType.BigKa;
            int hash = big ? h.big : h.small;
            if (hash == 0) return;

            BurstView view = _pool.Get();

            Bounds b = anchor.bounds;   // tâm nhìn thấy của vòng, không phụ thuộc pivot
            view.transform.position = new Vector3(b.center.x, b.center.y, anchor.transform.position.z);

            if (!view.Play(hash))
            {
                Debug.LogWarning($"[HitBurst] Controller của prefab không có state cho {j} ({(big ? "big" : "small")})", this);
                _pool.Release(view);
                return;
            }

            _active.Add(view);
        }

        void Update()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (_active[i].Tick(Time.deltaTime, maxLifetime))
                {
                    _pool.Release(_active[i]);
                    _active.RemoveAt(i);
                }
            }
        }
    }
}
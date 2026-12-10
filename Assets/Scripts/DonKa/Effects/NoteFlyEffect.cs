using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DonKa
{
    public class NoteFlyEffect : MonoBehaviour
    {
        public enum BalloonTrigger
        {
            EveryHit,
            OnPop,
            Never
        }

        [Serializable]
        public struct NoteSprites
        {
            public Sprite don;
            public Sprite ka;
            public Sprite bigDon;
            public Sprite bigKa;
        }

        [SerializeField] private SpriteRenderer anchor;
        [SerializeField] private NoteFlyView prefab;
        [SerializeField] private NoteSprites sprites;
        [SerializeField] private string stateName;
        [SerializeField] private bool flyOnBad;
        [SerializeField] private BalloonTrigger balloonTrigger = BalloonTrigger.EveryHit;
        [SerializeField] private float maxLifetime = 2f;

        public event Action Arrived;
        public event Action BigLaunched;   

        private readonly List<NoteFlyView> _active = new List<NoteFlyView>();
        private ObjectPool<NoteFlyView> _pool;
        private int _stateHash;

        private void Awake()
        {
            _stateHash = AnimHashes.Get(stateName);

            _pool = new ObjectPool<NoteFlyView>(
                createFunc: () => Instantiate(prefab, transform),
                actionOnGet: view => view.gameObject.SetActive(true),
                actionOnRelease: view => view.gameObject.SetActive(false),
                actionOnDestroy: view => Destroy(view.gameObject),
                defaultCapacity: 16);
        }

        private void OnEnable()
        {
            JudgementSystem.Instance.OnNoteHit += OnNoteHit;
            JudgementSystem.Instance.OnLongHit += OnLongHit;
            JudgementSystem.Instance.OnBalloonEnd += OnBalloonEnd;
        }

        private void OnDisable()
        {
            if (JudgementSystem.Instance != null)
            {
                JudgementSystem.Instance.OnNoteHit -= OnNoteHit;
                JudgementSystem.Instance.OnLongHit -= OnLongHit;
                JudgementSystem.Instance.OnBalloonEnd -= OnBalloonEnd;
            }
        }

        private void Update()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                if (!_active[i].Tick(Time.deltaTime, maxLifetime)) continue;

                Arrived?.Invoke();
                _pool.Release(_active[i]);
                _active.RemoveAt(i);
            }
        }

        private void OnNoteHit(Judgement result, NoteType type)
        {
            if (result == Judgement.Bad && !flyOnBad) return;

            Spawn(SpriteFor(type));
        }

        private void OnLongHit(DrumInput drum, NoteType type)
        {
            if (type == NoteType.Balloon)
            {
                if (balloonTrigger == BalloonTrigger.EveryHit) Spawn(sprites.bigDon);
                return;
            }

            Spawn(drum == DrumInput.Don ? sprites.don : sprites.ka);
        }

        private void OnBalloonEnd(bool popped)
        {
            // if (popped && balloonTrigger == BalloonTrigger.OnPop) Spawn(sprites.bigDon);
        }

        private Sprite SpriteFor(NoteType type)
        {
            switch (type)
            {
                case NoteType.Don: return sprites.don;
                case NoteType.Ka: return sprites.ka;
                case NoteType.BigDon: return sprites.bigDon;
                case NoteType.BigKa: return sprites.bigKa;
                default: return null;
            }
        }

        private void Spawn(Sprite sprite)
        {
            if (sprite == null) return;

            NoteFlyView view = _pool.Get();

            if (!view.Play(sprite, _stateHash, transform.position))
            {
                Debug.LogWarning($"[NoteFlyEffect] The prefab controller has no state named '{stateName}'.", this);
                _pool.Release(view);
                return;
            }

            _active.Add(view);

            if (sprite == sprites.bigDon || sprite == sprites.bigKa) BigLaunched?.Invoke();
        }
    }
}
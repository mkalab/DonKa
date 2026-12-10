using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    [RequireComponent(typeof(Animator))]
    public class BalloonSparkleEffect : MonoBehaviour
    {
        [SerializeField] private string stateName;
        [SerializeField, Min(0f)] private float delaySeconds = 0.05f;
        [SerializeField] private float maxSeconds = 1f;
        [SerializeField] private NoteFlyEffect noteFly;

        private readonly Queue<float> _pending = new Queue<float>();
        private Animator _animator;
        private SpriteRenderer[] _renderers;
        private int _stateHash;
        private bool _playing;
        private float _playStart;
        private SpriteLoopHelper[] _loops;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _renderers = GetComponentsInChildren<SpriteRenderer>(true);
            _stateHash = AnimHashes.Get(stateName);

            if (noteFly == null)
            {
                Debug.LogError("[BalloonSparkleEffect] NoteFlyEffect is not assigned.", this);
                enabled = false;
                return;
            }

            if (_stateHash != 0 && !_animator.HasState(0, _stateHash))
                Debug.LogWarning($"[BalloonSparkleEffect] The controller on '{name}' has no state named '{stateName}' (state names are case-sensitive).", this);

            SetVisible(false);  
            _loops = GetComponentsInChildren<SpriteLoopHelper>(true);
        }

        private void OnEnable()
        {
            JudgementSystem.Instance.OnNoteHit += OnNoteHit;
            noteFly.BigLaunched += OnBigLaunched;
        }

        private void OnDisable()
        {
            if (noteFly != null) noteFly.BigLaunched -= OnBigLaunched;
            if (JudgementSystem.Instance != null)
                JudgementSystem.Instance.OnNoteHit -= OnNoteHit;
                

            _pending.Clear();
        }

        private void Update()
        {
            while (_pending.Count > 0 && Time.time >= _pending.Peek())
            {
                _pending.Dequeue();
                Play();
            }

            if (_playing && IsFinished()) Stop();
        }

        private void OnNoteHit(Judgement result, NoteType type)
        {
            if (type != NoteType.BigDon && type != NoteType.BigKa) return;

            _pending.Enqueue(Time.time + delaySeconds);
        }

        private void Play()
        {
            SetVisible(true);
            for (int i = 0; i < _loops.Length; i++) _loops[i].Restart();

            if (_stateHash != 0 && _animator.HasState(0, _stateHash))
                _animator.Play(_stateHash, 0, 0f);   
            else
                _animator.Rebind();                  

            _animator.Update(0f);   
            _playing = true;
            _playStart = Time.time;
        }

        private bool IsFinished()
        {
            if (Time.time - _playStart >= maxSeconds) return true;
            return _animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f;
        }

        private void Stop()
        {
            _playing = false;
            SetVisible(false);
        }

        private void SetVisible(bool visible)
        {
            for (int i = 0; i < _renderers.Length; i++) _renderers[i].enabled = visible;
        }

        private void OnBigLaunched()
        {
            _pending.Enqueue(Time.time + delaySeconds);
        }
    }
}
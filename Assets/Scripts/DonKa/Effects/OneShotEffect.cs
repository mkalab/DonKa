using System;
using UnityEngine;

namespace DonKa
{
    public class OneShotEffect : MonoBehaviour
    {

        [SerializeField] private GameObject visual;
        [SerializeField, Min(0f)] private float delaySeconds;
        [SerializeField, Min(0.01f)] private float maxSeconds = 1.5f;
        [SerializeField] private bool hideWhenDone = true;

        [SerializeField] private string stateName;
        [SerializeField, Range(0f, 1f)] private float retriggerAt;

        public event Action Finished;

        private enum State { Idle, Waiting, Showing }

        private State _state;
        private Animator[] _animators;
        private int _stateHash;
        private bool _warned;
        private float _showAt;       

        public bool IsDone => _state == State.Idle;

        private void Awake()
        {
            if (visual == null || visual.transform == transform)
            {
                Debug.LogError("[OneShotEffect] Assign 'visual' to a CHILD object, not the object containing this script.", this);
                enabled = false;
                return;
            }

            _stateHash = AnimHashes.Get(stateName);
            visual.SetActive(false);
        }

        private void OnDisable()
        {
            if (_state != State.Idle) Stop();
        }

        public void Play()
        {
            if (!enabled) return;

            if (_state == State.Showing && _stateHash != 0 && retriggerAt > 0f)
            {
                PlayState(retriggerAt);
                _showAt = Time.time;   // gia hạn maxSeconds
                return;
            }

            Stop();   

            _showAt = Time.time + delaySeconds;
            _state = State.Waiting;
            if (delaySeconds <= 0f) Show();
        }

        public void Stop()
        {
            _state = State.Idle;
            if (visual != null) visual.SetActive(false);
        }

        private void Update()
        {
            if (_state == State.Waiting && Time.time >= _showAt) Show();
            if (_state == State.Showing && ShouldFinish()) Finish();
        }

        private void Show()
        {
            if (_animators == null) _animators = visual.GetComponentsInChildren<Animator>(true);

            visual.SetActive(true);  
            if (_stateHash != 0) PlayState(0f);

            _state = State.Showing;
            _showAt = Time.time;
        }

        private void PlayState(float normalizedTime)
        {
            bool found = false;

            for (int i = 0; i < _animators.Length; i++)
            {
                Animator a = _animators[i];
                if (!a.isActiveAndEnabled || !a.HasState(0, _stateHash)) continue;

                found = true;
                a.Play(_stateHash, 0, normalizedTime);
                a.Update(0f);  
            }

            if (!found && !_warned)
            {
                _warned = true;
                Debug.LogWarning($"[OneShotEffect] No Animator under '{visual.name}' has a state named '{stateName}'.", this);
            }
        }

        private bool ShouldFinish()
        {
            if (Time.time - _showAt >= maxSeconds) return true;

            bool any = false;
            for (int i = 0; i < _animators.Length; i++)
            {
                Animator a = _animators[i];
                if (!a.isActiveAndEnabled) continue;

                any = true;
                AnimatorStateInfo info = a.GetCurrentAnimatorStateInfo(0);

                if (_stateHash != 0 && a.HasState(0, _stateHash) && info.shortNameHash != _stateHash) return false;
                if (info.normalizedTime < 1f) return false;
            }
            return any;
        }

        private void Finish()
        {
            _state = State.Idle;
            if (hideWhenDone) visual.SetActive(false);
            Finished?.Invoke();
        }
    }
}
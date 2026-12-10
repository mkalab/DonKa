using TMPro;
using UnityEngine;

namespace DonKa
{
    public class DrumrollCounter : MonoBehaviour
    {
        [SerializeField] private GameObject root;
        [SerializeField] private TMP_Text countTexts;
        [SerializeField] private int firstDigitSpriteIndex;
        [SerializeField] private string showState;
        //[SerializeField] private string hitState;
        [SerializeField] private string hideState;
        [SerializeField] private float lingerSeconds = 0.5f;
        [SerializeField] private float maxHideSeconds = 2f;
        [SerializeField] private Transform popTarget;
        [SerializeField] private float popDuration = 0.12f;
        [SerializeField] private AnimationCurve popCurve = AnimationCurve.EaseInOut(0f, 1.3f, 1f, 1f);
        [SerializeField, Range(0f, 3f)] private float popStrength = 1f;

        private Animator _animator;

        private enum Phase
        {
            Hidden,
            Counting,
            Lingering,
            Hiding
        }

        private SpriteDigitTextHelper _digitText;
        private Phase _phase;
        private int _showHash;
        private int _hitHash;
        private int _hideHash;
        private float _timer;
        private bool _warned;
        private TextPopAnimationHelper _textPopAnimation;
        private bool _isShowed = false;

        private void Awake()
        {
            _digitText = new SpriteDigitTextHelper(countTexts, firstDigitSpriteIndex);

            _showHash = ToHash(showState);
            //_hitHash = ToHash(hitState);
            _hideHash = ToHash(hideState);

            if (popTarget != null)
                _textPopAnimation = new TextPopAnimationHelper(popTarget, popDuration, popCurve, popStrength);

            root.SetActive(false);
            _isShowed = false;
            _animator = root.GetComponentInParent<Animator>();
            if (_animator == null)
                Debug.LogError("[DrumrollCounter] No Animator was found on the root or its parents.", this);
        }

        private void OnEnable()
        {
            JudgementSystem.Instance.OnDrumrollHit += OnHit;
            JudgementSystem.Instance.OnDrumrollEnd += OnEnd;
        }

        private void OnDisable()
        {
            JudgementSystem.Instance.OnDrumrollHit -= OnHit;
            JudgementSystem.Instance.OnDrumrollEnd -= OnEnd;
        }

        private void Update()
        {
            if (_textPopAnimation != null)
                _textPopAnimation.Tick(Time.deltaTime);

            if (_phase != Phase.Hidden && !root.activeSelf)
            {
                Debug.LogWarning($"[DrumrollCounter] The root was disabled externally during phase={_phase}.", this);
                Deactivate();
                return;
            }

            switch (_phase)
            {
                case Phase.Lingering:
                    _timer += Time.deltaTime;
                    if (_timer < lingerSeconds) return;

                    if (!Play(_hideHash, hideState))
                    {
                        Deactivate();
                        return;
                    }

                    _phase = Phase.Hiding;
                    _timer = 0f;
                    break;

                case Phase.Hiding:
                    _timer += Time.deltaTime;
                    if (_timer >= maxHideSeconds || IsFinished(_hideHash))
                    {
                        Debug.Log($"[DrumrollCounter] Hide finished after {_timer:F2}s " +
                                  $"({(_timer >= maxHideSeconds ? "hết maxHideSeconds" : "clip chạy xong")})", this);
                        Deactivate();
                    }
                    break;
            }
        }

        private void OnHit(int hits)
        {
            _phase = Phase.Counting;
            root.SetActive(true);

            if(!_isShowed)
            {
                Play(_showHash, showState);
                _isShowed = true;
            }

            SetCount(hits);
            StartPop();

            //if (_phase == Phase.Counting)
            //{
            //    Play(_hitHash, hitState);
            //    return;
            //}

        }

        private void OnEnd(int hits)
        {
            if (_phase != Phase.Counting) return;

            SetCount(hits);
            _phase = Phase.Lingering;
            _timer = 0f;
            _isShowed = false;
        }

        private void SetCount(int hits)
        {
            _digitText.SetValue(hits);
        }

        private void StartPop()
        {
            if (_textPopAnimation != null)
                _textPopAnimation.Play();
        }

        private void Deactivate()
        {
            _phase = Phase.Hidden;
            if (_textPopAnimation != null)
                _textPopAnimation.Reset();
            root.SetActive(false);
        }

        private static int ToHash(string stateName)
        {
            return string.IsNullOrEmpty(stateName) ? 0 : Animator.StringToHash(stateName);
        }

        private bool IsFinished(int hash)
        {
            AnimatorStateInfo info = _animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == hash && info.normalizedTime >= 1f;
        }

        private bool Play(int hash, string stateName)
        {
            if (hash == 0 || _animator == null) 
            {
                Debug.Log("[DrumrollCounter] State '" + stateName + "' is missing or the Animator is null.", this);
                return false;
            }

            if (!_animator.HasState(0, hash))
            {
                Debug.LogWarning($"[DrumrollCounter] The controller has no state named '{stateName}'.", this);
                return false;
            }

            _animator.Play(hash, 0, 0f);
            _animator.Update(0f);
            return true;
        }
    }
}
using System.Text;
using TMPro;
using UnityEngine;

namespace DonKa
{
    public class DrumrollCounter : MonoBehaviour
    {
        [SerializeField] private JudgementSystem judgement;
        [SerializeField] private GameObject root;
        [SerializeField] private Animator animator;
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

        private enum Phase
        {
            Hidden,
            Counting,
            Lingering,
            Hiding
        }

        private readonly StringBuilder _builder = new StringBuilder();
        private readonly string[] _digitTags = new string[10];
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
            for (int i = 0; i < _digitTags.Length; i++)
            {
                _digitTags[i] = $"<sprite index={firstDigitSpriteIndex + i}>";
            }

            _showHash = ToHash(showState);
            //_hitHash = ToHash(hitState);
            _hideHash = ToHash(hideState);

            if (popTarget != null)
                _textPopAnimation = new TextPopAnimationHelper(popTarget, popDuration, popCurve);

            root.SetActive(false);
            _isShowed = false;
        }

        private void OnEnable()
        {
            judgement.OnDrumrollHit += OnHit;
            judgement.OnDrumrollEnd += OnEnd;
        }

        private void OnDisable()
        {
            judgement.OnDrumrollHit -= OnHit;
            judgement.OnDrumrollEnd -= OnEnd;
        }

        private void Update()
        {
            if (_textPopAnimation != null)
                _textPopAnimation.Tick(Time.deltaTime);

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
                    if (_timer >= maxHideSeconds || IsFinished(_hideHash)) Deactivate();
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
            _builder.Clear();
            AppendDigits(hits);
            countTexts.SetText(_builder);
        }

        private void AppendDigits(int value)
        {
            if (value >= 10) AppendDigits(value / 10);
            _builder.Append(_digitTags[value % 10]);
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
            AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
            return info.shortNameHash == hash && info.normalizedTime >= 1f;
        }

        private bool Play(int hash, string stateName)
        {
            if (hash == 0 || animator == null) return false;

            if (!animator.HasState(0, hash))
            {
                if (!_warned) Debug.LogWarning($"[DrumrollCounter] Controller không có state '{stateName}'.", this);
                _warned = true;
                return false;
            }

            animator.Play(hash, 0, 0f);
            animator.Update(0f);
            return true;
        }
    }
}
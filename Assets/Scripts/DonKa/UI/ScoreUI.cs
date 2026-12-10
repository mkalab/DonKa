using TMPro;
using UnityEngine;

namespace DonKa
{
    public class ScoreUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text comboText;
        [SerializeField] private TMP_Text judgementText;
        [SerializeField] private int firstDigitSpriteIndex;
        [SerializeField] private float popDuration = 0.12f;
        [SerializeField] private AnimationCurve popCurve = AnimationCurve.EaseInOut(0f, 1.3f, 1f, 1f);
        [SerializeField, Range(0f, 3f)] private float popStrength = 1f;

        private Scores _scores;
        private SpriteDigitTextHelper _scoreDigitText;
        private SpriteDigitTextHelper _comboDigitText;
        private TextPopAnimationHelper _scorePopAnimation;
        private TextPopAnimationHelper _comboPopAnimation;
        private int _lastScore;
        private int _lastCombo;
        private bool _hasRefreshed;

        void Awake()
        {
            _scores = new Scores(JudgementSystem.Instance.Config);
            _scoreDigitText = new SpriteDigitTextHelper(scoreText, firstDigitSpriteIndex);
            _comboDigitText = new SpriteDigitTextHelper(comboText, firstDigitSpriteIndex);
            _scorePopAnimation = new TextPopAnimationHelper(scoreText.transform, popDuration, popCurve, popStrength);
            _comboPopAnimation = new TextPopAnimationHelper(comboText.transform, popDuration, popCurve, popStrength);
        }

        void OnEnable()
        {
            JudgementSystem.Instance.OnJudged += OnJudged;
            JudgementSystem.Instance.OnBonusScore += OnBonusScore;
            Refresh();
        }

        void OnDisable()
        {
            JudgementSystem.Instance.OnJudged -= OnJudged;
            JudgementSystem.Instance.OnBonusScore -= OnBonusScore;
            _scorePopAnimation.Reset();
            _comboPopAnimation.Reset();
        }

        void Update()
        {
            _scorePopAnimation.Tick(Time.deltaTime);
            _comboPopAnimation.Tick(Time.deltaTime);
        }

        void OnJudged(Judgement j, double deltaMs)
        {
            _scores.Apply(j);
            Debug.Log($"Judged: {_scores.GoodCount + _scores.OkCount + _scores.BadCount + _scores.MissCount}");
            Refresh();

            //judgementText.text = j == Judgement.Miss ? "Miss" : $"{j} ({deltaMs:+0;-0;0} ms)";
        }

        void OnBonusScore(int points)
        {
            _scores.AddBonus(points);
            Refresh();
        }

        void Refresh()
        {
            if (_hasRefreshed && _lastScore != _scores.Score)
                _scorePopAnimation.Play();
            if (_hasRefreshed && _lastCombo != _scores.Combo && _scores.Combo > 0)
                _comboPopAnimation.Play();

            _scoreDigitText.SetValue(_scores.Score);
            if (_scores.Combo > 0)
                _comboDigitText.SetValue(_scores.Combo);
            else
                comboText.text = string.Empty;
            _lastScore = _scores.Score;
            _lastCombo = _scores.Combo;
            _hasRefreshed = true;
        }
    }
}
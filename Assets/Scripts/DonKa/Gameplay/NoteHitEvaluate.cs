using UnityEngine;

namespace DonKa
{
    public class NoteHitEvaluate : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private Sprite good;
        [SerializeField] private Sprite ok;
        [SerializeField] private Sprite bad;
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private float riseDistance = 0.3f;

        [SerializeField]
        private AnimationCurve rise = new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 7.5f),
            new Keyframe(0.4f, 1f, 0f, 0f),
            new Keyframe(1f, 1f, 0f, 0f));

        [SerializeField]
        private AnimationCurve alpha = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, 0f),
            new Keyframe(0.5f, 1f, 0f, -4f),
            new Keyframe(1f, 0f, 0f, 0f));

        private Vector3 _basePosition;
        private float _elapsed;
        private bool _playing;

        private void Awake()
        {
            if (targetRenderer == null)
                targetRenderer = GetComponent<SpriteRenderer>();

            if (targetRenderer != null)
            {
                _basePosition = targetRenderer.transform.localPosition;
                Apply(0f, 0f);
            }
        }

        private void OnEnable()
        {
            if (JudgementSystem.Instance != null)
                JudgementSystem.Instance.OnJudged += OnJudged;
        }

        private void OnDisable()
        {
            if (JudgementSystem.Instance != null)
                JudgementSystem.Instance.OnJudged -= OnJudged;
        }

        private void Update()
        {
            if (!_playing || targetRenderer == null) return;

            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, duration));
            Apply(alpha.Evaluate(t), rise.Evaluate(t));

            if (t >= 1f) _playing = false;
        }

        private void OnJudged(Judgement result, double deltaMs)
        {
            if (targetRenderer == null) return;

            switch (result)
            {
                case Judgement.Good:
                    targetRenderer.sprite = good;
                    break;
                case Judgement.Ok:
                    targetRenderer.sprite = ok;
                    break;
                default:
                    targetRenderer.sprite = bad;
                    break;
            }

            _elapsed = 0f;
            _playing = true;
            Apply(alpha.Evaluate(0f), rise.Evaluate(0f));
        }

        private void Apply(float alphaValue, float riseValue)
        {
            Color color = targetRenderer.color;
            color.a = alphaValue;
            targetRenderer.color = color;
            targetRenderer.transform.localPosition = _basePosition + Vector3.up * (riseDistance * riseValue);
        }
    }
}

using UnityEngine;

namespace DonKa
{
    public sealed class TextPopAnimationHelper
    {
        private readonly Transform _target;
        private readonly float _duration;
        private readonly AnimationCurve _curve;
        private readonly Vector3 _baseScale;
        private float _elapsed;
        private bool _playing;

        public TextPopAnimationHelper(Transform target, float duration, AnimationCurve curve)
        {
            _target = target;
            _duration = duration;
            _curve = curve;
            _baseScale = target.localScale;
        }

        public void Play()
        {
            _elapsed = 0f;
            _playing = true;
            _target.localScale = _baseScale * _curve.Evaluate(0f);
        }

        public void Tick(float deltaTime)
        {
            if (!_playing) return;

            _elapsed += deltaTime;
            float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, _duration));
            _target.localScale = _baseScale * _curve.Evaluate(t);

            if (t >= 1f) _playing = false;
        }

        public void Reset()
        {
            _playing = false;
            _target.localScale = _baseScale;
        }
    }
}

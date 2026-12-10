using UnityEngine;

namespace DonKa
{
    public sealed class TextPopAnimationHelper
    {
        private readonly Transform _target;
        private readonly float _duration;
        private readonly AnimationCurve _curve;
        private readonly float _strength;
        private readonly Vector3 _baseScale;
        private float _elapsed;
        private bool _playing;

        public TextPopAnimationHelper(Transform target, float duration, AnimationCurve curve, float strength)
        {
            _target = target;
            _duration = duration;
            _curve = curve;
            _strength = strength;
            _baseScale = target.localScale;
        }

        public void Play()
        {
            _elapsed = 0f;
            _playing = true;
            ApplyScale(0f);
        }

        public void Tick(float deltaTime)
        {
            if (!_playing) return;

            _elapsed += deltaTime;
            float t = Mathf.Clamp01(_elapsed / Mathf.Max(0.01f, _duration));
            ApplyScale(t);

            if (t >= 1f) _playing = false;
        }

        private void ApplyScale(float t)
        {
            float curveScale = _curve.Evaluate(t);
            float scale = Mathf.LerpUnclamped(1f, curveScale, _strength);
            _target.localScale = _baseScale * scale;
        }

        public void Reset()
        {
            _playing = false;
            _target.localScale = _baseScale;
        }
    }
}

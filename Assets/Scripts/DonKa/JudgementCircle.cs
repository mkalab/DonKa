using System;
using UnityEngine;

namespace DonKa
{
    public class JudgementCircle : MonoBehaviour
    {
        [Serializable]
        public struct HitSprites
        {
            public Sprite small;
            public Sprite big;
        }

        [SerializeField] private JudgementSystem judgement;
        [SerializeField] private SpriteRenderer flash;
        [SerializeField] private HitSprites good;   
        [SerializeField] private HitSprites ok;     
        //[SerializeField] private HitSprites bad;    
        [SerializeField] private float duration = 0.25f;

        [SerializeField] private
        AnimationCurve alpha = new AnimationCurve(
            new Keyframe(0f, 0f),
            new Keyframe(0.15f, 1f),
            new Keyframe(1f, 0f));
        [SerializeField, Range(0f, 1f)] private float retriggerAt = 0.15f;

        private float _elapsed;
        private bool _playing;

        void Awake() { SetAlpha(0f); }

        void OnEnable() { judgement.OnNoteHit += OnNoteHit; }
        void OnDisable() { judgement.OnNoteHit -= OnNoteHit; }

        void OnNoteHit(Judgement j, NoteType type)
        {
            HitSprites set;
            switch (j)
            {
                case Judgement.Good: set = good; break;
                case Judgement.Ok: set = ok; break;
                //case Judgement.Bad: set = bad; break;
                default: return;
            }

            bool big = type == NoteType.BigDon || type == NoteType.BigKa;
            Sprite sprite = big ? set.big : set.small;
            if (sprite == null) return;

            flash.sprite = sprite;

            // Đang hiện thì giữ độ sáng, không tụt về 0 rồi tăng lại
            _elapsed = _playing ? retriggerAt * duration : 0f;
            _playing = true;
            SetAlpha(alpha.Evaluate(_elapsed / duration));
        }

        void Update()
        {
            if (!_playing) return;

            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / duration);
            SetAlpha(alpha.Evaluate(t));

            if (t >= 1f)
            {
                _playing = false;
                SetAlpha(0f);
            }
        }

        void SetAlpha(float a)
        {
            Color c = flash.color;
            c.a = a;
            flash.color = c;
        }
    }
}
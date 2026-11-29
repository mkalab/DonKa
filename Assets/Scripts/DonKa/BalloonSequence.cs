using TMPro;
using UnityEngine;

namespace DonKa
{
    public class BalloonSequence : MonoBehaviour
    {
        [SerializeField] private JudgementSystem judgement;
        [SerializeField] private BalloonPart[] actors;
        [SerializeField] private GameObject bubbleCountText;
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private AnimationCurve progressCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField] private float smoothSpeed = 6f;
        [SerializeField] private float maxFinishSeconds = 5f;
        [SerializeField] private BalloonEffectGroup[] effects;
        [SerializeField, Range(0f, 1f)] private float preBurstProgress = 0.94f;
        enum Phase 
        { 
            Hidden, Blowing, Finishing 
        }
        private Phase _phase;
        private float _target, _shown, _finishAge;

        private void Start()
        {
            HideAll();
        }

        void OnEnable()
        {
            judgement.OnBalloonStart += OnStart;
            judgement.OnBalloonHit += OnHit;
            judgement.OnBalloonEnd += OnEnd;
        }

        void OnDisable()
        {
            judgement.OnBalloonStart -= OnStart;
            judgement.OnBalloonHit -= OnHit;
            judgement.OnBalloonEnd -= OnEnd;
        }

        void OnStart(NoteData data)
        {
            HideAll();   

            _phase = Phase.Blowing;
            _target = 0f;
            _shown = 0f;

            float p = ToClipProgress(0f);
            for (int i = 0; i < actors.Length; i++) actors[i].BeginBlow(p);

            if (bubbleCountText != null) bubbleCountText.SetActive(true);
            SetRemaining(data.hitCount, data.hitCount);
        }

        void OnHit(int hits, int required)
        {
            if (_phase != Phase.Blowing) return;

            _target = required > 0 ? Mathf.Clamp01(hits / (float)required) : 1f;
            SetRemaining(hits, required);
        }

        void OnEnd(bool popped)
        {
            if (_phase != Phase.Blowing) return;

            _phase = Phase.Finishing;
            _finishAge = 0f;

            for(int i = 0; i < effects.Length; i++)
            {
                effects[i].Play(popped);
            }

            if (bubbleCountText != null) bubbleCountText.SetActive(false);

            if (popped)
            {
                float full = ToClipProgress(1f);
                for (int i = 0; i < actors.Length; i++)
                {
                    actors[i].SetProgress(full);
                }
            }

            for (int i = 0; i < actors.Length; i++)
            {
                if (popped) actors[i].Succeed();
                else actors[i].Fail();
            }

            if (remainingText != null) remainingText.text = string.Empty;
        }

        void Update()
        {
            if (_phase == Phase.Blowing)
            {
                _shown = smoothSpeed > 0f
                    ? Mathf.MoveTowards(_shown, _target, smoothSpeed * Time.deltaTime)
                    : _target;

                float p = ToClipProgress(_shown);
                for (int i = 0; i < actors.Length; i++) actors[i].SetProgress(p);
            }
            else if (_phase == Phase.Finishing)
            {
                _finishAge += Time.deltaTime;
                for (int i = 0; i < effects.Length; i++) effects[i].Tick();
                if (_finishAge >= maxFinishSeconds || AllDone()) HideAll();
            }
        }

        bool AllDone()
        {
            for (int i = 0; i < actors.Length; i++)
            {
                if (!actors[i].IsDone) return false;
            }

            for (int i = 0; i < effects.Length; i++)
            {
                if (!effects[i].IsDone) return false;
            }
            return true;
        }

        void HideAll()
        {
            _phase = Phase.Hidden;
            for (int i = 0; i < actors.Length; i++) actors[i].Hide();
            if (bubbleCountText != null) bubbleCountText.SetActive(false);

            for (int i = 0; i < effects.Length; i++)
            {   
                effects[i].Hide();
            }

        }

        void SetRemaining(int hits, int required)
        {
            if (remainingText != null)
                remainingText.SetText("{0}", Mathf.Max(0, required - hits));
        }
        float ToClipProgress(float shown)
        {
            return progressCurve.Evaluate(shown) * preBurstProgress;
        }

    }
}
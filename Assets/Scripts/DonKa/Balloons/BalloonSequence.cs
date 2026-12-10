using TMPro;
using UnityEngine;

namespace DonKa
{
    public class BalloonSequence : MonoBehaviour
    {
        [SerializeField] private BalloonPart[] actors;
        [SerializeField] private GameObject bubbleCountText;
        [SerializeField] private TMP_Text remainingText;
        [SerializeField] private float remainingPopDuration = 0.12f;
        [SerializeField] private AnimationCurve remainingPopCurve = AnimationCurve.EaseInOut(0f, 1.3f, 1f, 1f);
        [SerializeField, Range(0f, 3f)] private float remainingPopStrength = 1f;
        [SerializeField] private AnimationCurve progressCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        [SerializeField] private float smoothSpeed = 6f;
        [SerializeField] private float maxFinishSeconds = 5f;
        [SerializeField] private BalloonEffectGroup[] effects;
        [SerializeField] private int effectsStage = -1;
        [SerializeField, Range(0f, 1f)] private float preBurstProgress = 0.94f;

        enum Phase
        {
            Hidden, Blowing, Finishing
        }

        private Phase _phase;
        private float _target, _shown, _finishAge;
        private int _stage;
        private bool _staging;
        private bool _effectsPlayed;
        private TextPopAnimationHelper _remainingPop;

        private void Awake()
        {
            if (remainingText != null)
                _remainingPop = new TextPopAnimationHelper(
                    remainingText.transform,
                    remainingPopDuration,
                    remainingPopCurve,
                    remainingPopStrength);
        }

        private void Start()
        {
            HideAll();
        }

        void OnEnable()
        {
            JudgementSystem.Instance.OnBalloonStart += OnStart;
            JudgementSystem.Instance.OnBalloonHit += OnHit;
            JudgementSystem.Instance.OnBalloonEnd += OnEnd;
        }

        void OnDisable()
        {
            JudgementSystem.Instance.OnBalloonStart -= OnStart;
            JudgementSystem.Instance.OnBalloonHit -= OnHit;
            JudgementSystem.Instance.OnBalloonEnd -= OnEnd;
            if (_remainingPop != null) _remainingPop.Reset();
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
            if (_remainingPop != null) _remainingPop.Play();
        }

        void OnEnd(bool popped)
        {
            if (_phase != Phase.Blowing) return;

            _phase = Phase.Finishing;
            _finishAge = 0f;

            if (bubbleCountText != null) bubbleCountText.SetActive(false);
            if (remainingText != null) remainingText.text = string.Empty;

            if (!popped)
            {
                _staging = false;
                _effectsPlayed = true;
                for (int i = 0; i < effects.Length; i++) effects[i].Play(false);
                for (int i = 0; i < actors.Length; i++) actors[i].Fail();
                return;
            }

            float full = ToClipProgress(1f);
            for (int i = 0; i < actors.Length; i++) actors[i].SetProgress(full);

            _effectsPlayed = false;
            _staging = true;
            _stage = MinStage();
            StartStage(_stage);
        }

        // Giai đoạn nhỏ chạy trước; xong hết mới sang giai đoạn kế
        void StartStage(int stage)
        {
            for (int i = 0; i < actors.Length; i++)
            {
                if (actors[i].SucceedStage == stage) actors[i].Succeed();
            }

            bool last = NextStage(stage) < 0;

            if (!_effectsPlayed && (last || (effectsStage >= 0 && stage >= effectsStage)))
            {
                _effectsPlayed = true;
                for (int i = 0; i < effects.Length; i++) effects[i].Play(true);
            }

            if (last) _staging = false;
        }

        bool StageDone(int stage)
        {
            for (int i = 0; i < actors.Length; i++)
            {
                if (actors[i].SucceedStage == stage && !actors[i].IsDone) return false;
            }
            return true;
        }

        int MinStage()
        {
            int min = int.MaxValue;
            for (int i = 0; i < actors.Length; i++) min = Mathf.Min(min, actors[i].SucceedStage);
            return actors.Length > 0 ? min : 0;
        }

        int NextStage(int after)
        {
            int next = int.MaxValue;
            for (int i = 0; i < actors.Length; i++)
            {
                int s = actors[i].SucceedStage;
                if (s > after && s < next) next = s;
            }
            return next == int.MaxValue ? -1 : next;
        }

        void Update()
        {
            if (_remainingPop != null) _remainingPop.Tick(Time.deltaTime);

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

                if (_staging && StageDone(_stage))
                {
                    _stage = NextStage(_stage);
                    StartStage(_stage);
                }

                if (_finishAge >= maxFinishSeconds || (!_staging && AllDone())) HideAll();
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
            _staging = false;

            for (int i = 0; i < actors.Length; i++) actors[i].Hide();
            if (bubbleCountText != null) bubbleCountText.SetActive(false);

            for (int i = 0; i < effects.Length; i++) effects[i].Hide();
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
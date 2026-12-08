using System;
using UnityEngine;

namespace DonKa
{
    public class AutoPlayer : MonoBehaviour
    {
        [SerializeField] private SongClock clock;
        [SerializeField] private NoteManager notes;
        [SerializeField] private InputHandler input;
        [SerializeField] private bool autoPlay = true;
        [SerializeField] KeyCode toggleKey = KeyCode.F1;

        [SerializeField] private float hitOffsetMs = 0f;

        [Tooltip("Khoảng cách giữa 2 lần đập trong drumroll (ms).")]
        [SerializeField] private float drumrollIntervalMs = 60f;

        private int _index;               // note tiếp theo cần xử lý
        private int _rollIndex = -1;      // note dài đang được đập
        private int _rollHits;
        bool _wasPlaying;

        // Thống kê
        private int _good, _ok, _bad, _miss;
        private double _deltaSum, _deltaAbsMax;
        private int _deltaCount;
        private int _loggedProblems;

        void OnEnable() { JudgementSystem.Instance.OnJudged += OnJudged; }
        void OnDisable() { JudgementSystem.Instance.OnJudged -= OnJudged; }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                autoPlay = !autoPlay;
                if (autoPlay && clock.IsPlaying) SkipPast(clock.SongTimeMs - hitOffsetMs);
            }

            if (!clock.IsPlaying) { _wasPlaying = false; return; }
            if (!_wasPlaying) { _wasPlaying = true; ResetRun(); }

            if (!autoPlay) return;

            ChartDataSO chart = notes.Chart;
            if (chart == null) return;

            double time = clock.SongTimeMs - hitOffsetMs;
            var list = chart.notes;

            while (_index < list.Count)
            {
                NoteData n = list[_index];
                if (time < n.timeMs) break;

                // Note thường: gõ 1 lần, Don/BigDon -> Don, Ka/BigKa -> Ka
                if (n.type < NoteType.Drumroll)
                {
                    bool don = n.type == NoteType.Don || n.type == NoteType.BigDon;
                    input.Simulate(don ? DrumInput.Don : DrumInput.Ka);
                    if(n.type == NoteType.BigDon || n.type == NoteType.BigKa)
                        input.Simulate(don ? DrumInput.Don : DrumInput.Ka);
                    _index++;
                    continue;
                }

                // Note dài: gõ lặp lại trong [timeMs, endTimeMs]
                if (time > n.endTimeMs) { _index++; continue; }

                if (_rollIndex != _index) { _rollIndex = _index; _rollHits = 0; }

                bool balloon = n.type == NoteType.Balloon;

                // Balloon: chia đều đúng hitCount lần trong thời lượng để nổ trước khi hết giờ
                double interval = balloon
                    ? (n.endTimeMs - n.timeMs) / (double)Math.Max(1, n.hitCount)
                    : drumrollIntervalMs;
                interval = Math.Max(1.0, interval);

                while (time >= n.timeMs + _rollHits * interval &&
                       time <= n.endTimeMs &&
                       (!balloon || _rollHits < n.hitCount))
                {
                    input.Simulate(_rollHits % 2 == 0 ? DrumInput.Don : DrumInput.Ka);
                    _rollHits++;
                }

                break;   // chờ khung hình sau, hoặc chờ note dài này hết giờ
            }
        }

        void ResetRun()
        {
            _index = 0;
            _rollIndex = -1;
            _rollHits = 0;

            _good = _ok = _bad = _miss = 0;
            _deltaSum = _deltaAbsMax = 0;
            _deltaCount = 0;
            _loggedProblems = 0;
        }

        // Bật lại giữa chừng: bỏ qua những note đã trôi qua để không gõ dồn một loạt
        void SkipPast(double time)
        {
            ChartDataSO chart = notes.Chart;
            if (chart == null) return;

            var list = chart.notes;
            while (_index < list.Count)
            {
                NoteData n = list[_index];
                double end = n.type < NoteType.Drumroll ? n.timeMs : n.endTimeMs;
                if (end >= time) break;
                _index++;
            }
            _rollIndex = -1;
        }

        void OnJudged(Judgement j, double deltaMs)
        {
            switch (j)
            {
                case Judgement.Good: _good++; break;
                case Judgement.Ok: _ok++; break;
                case Judgement.Bad: _bad++; break;
                default: _miss++; break;
            }

            if (j != Judgement.Miss)
            {
                _deltaSum += deltaMs;
                _deltaCount++;
                _deltaAbsMax = Math.Max(_deltaAbsMax, Math.Abs(deltaMs));
            }

            // Bot chơi mà vẫn có Ok/Bad/Miss nghĩa là có chỗ lệch: ghi lại vài lần đầu để dễ truy
            if (autoPlay && j != Judgement.Good && _loggedProblems < 20)
            {
                _loggedProblems++;
                Debug.Log($"[AutoPlay] {j} (Δ={deltaMs:+0.0;-0.0;0.0} ms) tại songTime={clock.SongTimeMs:0} ms", this);
            }
        }

        void OnGUI()
        {
            double mean = _deltaCount > 0 ? _deltaSum / _deltaCount : 0;

            GUI.Label(new Rect(10, 55, 800, 25),
                $"AutoPlay {(autoPlay ? "BẬT" : "TẮT")} (phím {toggleKey}) | đánh lệch {hitOffsetMs:+0;-0;0} ms");
            GUI.Label(new Rect(10, 75, 800, 25),
                $"Good {_good} | Ok {_ok} | Bad {_bad} | Miss {_miss} | Δ trung bình {mean:+0.0;-0.0;0.0} ms | Δ lớn nhất {_deltaAbsMax:0} ms");
        }
    }
}
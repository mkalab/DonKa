using System;
using UnityEngine;

namespace DonKa
{
    public class AutoPlayer : MonoBehaviour
    {
        [SerializeField] SongClock clock;
        [SerializeField] NoteManager notes;
        [SerializeField] InputHandler input;
        [SerializeField] JudgementSystem judgement;

        [Header("Cài đặt")]
        [SerializeField] bool autoPlay = true;
        [SerializeField] KeyCode toggleKey = KeyCode.F1;

        [SerializeField] float hitOffsetMs = 0f;

        [Tooltip("Khoảng cách giữa 2 lần đập trong drumroll (ms).")]
        [SerializeField] float drumrollIntervalMs = 60f;

        int index;               // note tiếp theo cần xử lý
        int rollIndex = -1;      // note dài đang được đập
        int rollHits;
        bool wasPlaying;

        // Thống kê
        int good, ok, bad, miss;
        double deltaSum, deltaAbsMax;
        int deltaCount;
        int loggedProblems;

        void OnEnable() { judgement.OnJudged += OnJudged; }
        void OnDisable() { judgement.OnJudged -= OnJudged; }

        void Update()
        {
            if (Input.GetKeyDown(toggleKey))
            {
                autoPlay = !autoPlay;
                if (autoPlay && clock.IsPlaying) SkipPast(clock.SongTimeMs - hitOffsetMs);
            }

            if (!clock.IsPlaying) { wasPlaying = false; return; }
            if (!wasPlaying) { wasPlaying = true; ResetRun(); }

            if (!autoPlay) return;

            ChartData chart = notes.Chart;
            if (chart == null) return;

            double time = clock.SongTimeMs - hitOffsetMs;
            var list = chart.notes;

            while (index < list.Count)
            {
                NoteData n = list[index];
                if (time < n.timeMs) break;

                // Note thường: gõ 1 lần, Don/BigDon -> Don, Ka/BigKa -> Ka
                if (n.type < NoteType.Drumroll)
                {
                    bool don = n.type == NoteType.Don || n.type == NoteType.BigDon;
                    input.Simulate(don ? DrumInput.Don : DrumInput.Ka);
                    if(n.type == NoteType.BigDon || n.type == NoteType.BigKa)
                        input.Simulate(don ? DrumInput.Don : DrumInput.Ka);
                    index++;
                    continue;
                }

                // Note dài: gõ lặp lại trong [timeMs, endTimeMs]
                if (time > n.endTimeMs) { index++; continue; }

                if (rollIndex != index) { rollIndex = index; rollHits = 0; }

                bool balloon = n.type == NoteType.Balloon;

                // Balloon: chia đều đúng hitCount lần trong thời lượng để nổ trước khi hết giờ
                double interval = balloon
                    ? (n.endTimeMs - n.timeMs) / (double)Math.Max(1, n.hitCount)
                    : drumrollIntervalMs;
                interval = Math.Max(1.0, interval);

                while (time >= n.timeMs + rollHits * interval &&
                       time <= n.endTimeMs &&
                       (!balloon || rollHits < n.hitCount))
                {
                    input.Simulate(rollHits % 2 == 0 ? DrumInput.Don : DrumInput.Ka);
                    rollHits++;
                }

                break;   // chờ khung hình sau, hoặc chờ note dài này hết giờ
            }
        }

        void ResetRun()
        {
            index = 0;
            rollIndex = -1;
            rollHits = 0;

            good = ok = bad = miss = 0;
            deltaSum = deltaAbsMax = 0;
            deltaCount = 0;
            loggedProblems = 0;
        }

        // Bật lại giữa chừng: bỏ qua những note đã trôi qua để không gõ dồn một loạt
        void SkipPast(double time)
        {
            ChartData chart = notes.Chart;
            if (chart == null) return;

            var list = chart.notes;
            while (index < list.Count)
            {
                NoteData n = list[index];
                double end = n.type < NoteType.Drumroll ? n.timeMs : n.endTimeMs;
                if (end >= time) break;
                index++;
            }
            rollIndex = -1;
        }

        void OnJudged(Judgement j, double deltaMs)
        {
            switch (j)
            {
                case Judgement.Good: good++; break;
                case Judgement.Ok: ok++; break;
                case Judgement.Bad: bad++; break;
                default: miss++; break;
            }

            if (j != Judgement.Miss)
            {
                deltaSum += deltaMs;
                deltaCount++;
                deltaAbsMax = Math.Max(deltaAbsMax, Math.Abs(deltaMs));
            }

            // Bot chơi mà vẫn có Ok/Bad/Miss nghĩa là có chỗ lệch: ghi lại vài lần đầu để dễ truy
            if (autoPlay && j != Judgement.Good && loggedProblems < 20)
            {
                loggedProblems++;
                Debug.Log($"[AutoPlay] {j} (Δ={deltaMs:+0.0;-0.0;0.0} ms) tại songTime={clock.SongTimeMs:0} ms", this);
            }
        }

        void OnGUI()
        {
            double mean = deltaCount > 0 ? deltaSum / deltaCount : 0;

            GUI.Label(new Rect(10, 55, 800, 25),
                $"AutoPlay {(autoPlay ? "BẬT" : "TẮT")} (phím {toggleKey}) | đánh lệch {hitOffsetMs:+0;-0;0} ms");
            GUI.Label(new Rect(10, 75, 800, 25),
                $"Good {good} | Ok {ok} | Bad {bad} | Miss {miss} | Δ trung bình {mean:+0.0;-0.0;0.0} ms | Δ lớn nhất {deltaAbsMax:0} ms");
        }
    }
}
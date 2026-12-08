using UnityEngine;

namespace DonKa
{
    /// Mood của note theo đoạn kiai đọc thẳng từ chart (thay cho việc gõ tay các đoạn thời gian của TimedMoodSource).
    public class KiaiMoodSource : NoteMoodSource
    {
        [SerializeField] private NoteMood normalMood = NoteMood.Idle;
        [Tooltip("Mood của note nằm trong đoạn kiai. Đặt bằng Normal Mood nếu muốn kiai không đổi mặt note")]
        [SerializeField] private NoteMood kiaiMood = NoteMood.BigSmile;

        private ChartDataSO _chart;

        public override void Init(ChartDataSO chart)
        {
            _chart = chart;
        }

        public override NoteMood GetMood(NoteData note)
        {
            return _chart != null && _chart.IsKiai(note.timeMs) ? kiaiMood : normalMood;
        }
    }
}
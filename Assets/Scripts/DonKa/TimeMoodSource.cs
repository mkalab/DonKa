using System;
using UnityEngine;

namespace DonKa
{
    /// Nguồn mood đơn giản nhất: khai báo thủ công theo đoạn thời gian trong Inspector.
    /// Dùng để thử animation ngay, trước khi biết luật thật (gauge, combo, ...) là gì.
    public class TimedMoodSource : NoteMoodSource
    {
        [Serializable]
        public struct Section
        {
            public int fromMs;
            public int toMs;       // không bao gồm
            public NoteMood mood;
        }

        [SerializeField] Section[] sections;

        public override NoteMood GetMood(NoteData note)
        {
            for (int i = 0; i < sections.Length; i++)
            {
                if (note.timeMs >= sections[i].fromMs && note.timeMs < sections[i].toMs)
                    return sections[i].mood;
            }
            return NoteMood.Idle;
        }
    }
}
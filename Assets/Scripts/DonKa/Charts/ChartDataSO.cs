using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    public enum NoteType
    {
        Don,
        Ka,
        BigDon,
        BigKa,
        Drumroll,
        Balloon,
        BigDrumroll
    }

    [System.Serializable]
    public struct NoteData
    {
        public int timeMs;
        public NoteType type;
        public int size;
        public int endTimeMs;
        public int hitCount;
    }

    [System.Serializable]
    public struct TimingPoint
    {
        public int timeMs;
        public float beatLengthMs;
    }

    [System.Serializable]
    public struct TimeRangeMs
    {
        public int startMs;
        public int endMs;
    }

    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Chart", fileName = "NewChart")]
    public class ChartDataSO : ScriptableObject
    {
        public AudioClip music;
        
        public string title;
        public string titleUnicode;
        public string artist;
        public string source;   
        public string tags;     
        public ChartGenre genre;
        public BackgroundThemeSO backgroundOverride;
        public Sprite cover;
        public string DisplayTitle => string.IsNullOrEmpty(title) ? name : title;

        public string DifficultyLabel
        {
            get
            {
                int open = name.LastIndexOf('[');
                int close = name.LastIndexOf(']');
                return open >= 0 && close > open ? name.Substring(open + 1, close - open - 1) : string.Empty;
            }
        }

        public List<NoteData> notes = new List<NoteData>();
        public List<TimingPoint> timing = new List<TimingPoint>();  
        public List<TimeRangeMs> kiai = new List<TimeRangeMs>();
        public const float DefaultBeatLengthMs = 500f;   // 120 BPM
        [SerializeField] private string typeTest;
        public float GetBeatLengthAt(int timeMs)
        {
            float beatLength = timing.Count > 0 ? timing[0].beatLengthMs : DefaultBeatLengthMs;
            for (int i = 0; i < timing.Count; i++)
            {
                if (timing[i].timeMs > timeMs) break;
                beatLength = timing[i].beatLengthMs;
            }
            return beatLength;
        }

        public double BeatAt(double timeMs)
        {
            if (timing.Count == 0) return timeMs / DefaultBeatLengthMs;

            double prevTime = timing[0].timeMs;
            double preBeatLength = timing[0].beatLengthMs;
            if (timeMs <= prevTime) return (timeMs - prevTime) / preBeatLength;

            double beats = 0;
            for (int i = 0; i < timing.Count; i++)
            {
                if (timing[i].timeMs >= timeMs) break;
                beats += (timing[i].timeMs - prevTime) / preBeatLength;
                prevTime = timing[i].timeMs;
                preBeatLength = timing[i].beatLengthMs;
            }
            return beats + (timeMs - prevTime) / preBeatLength;
        }

        /// Thời điểm timeMs (ms, tính từ đầu nhạc) có nằm trong một đoạn kiai không.
        public bool IsKiai(double timeMs)
        {
            for (int i = 0; i < kiai.Count; i++)
            {
                if (timeMs >= kiai[i].startMs && timeMs < kiai[i].endMs) return true;
            }
            return false;
        }

        private void OnValidate()
        {
            notes.Sort((a, b) => a.timeMs.CompareTo(b.timeMs));

        }

        [ContextMenu("Fill test pattern (8th notes @120 BPM)")]
        void FillTestPattern()
        {
            notes.Clear();
            for (int i = 0; i < 64; i++)
            {
                //bool ka = (i % 4 == 2) || (i % 4 == 3);
                notes.Add(new NoteData
                {
                    timeMs = 1000 + i * 250,
                    type = (NoteType)System.Enum.Parse(typeof(NoteType), typeTest)
                });
            }
        }
    }
}
using System;
using UnityEngine;

namespace DonKa
{
    [DefaultExecutionOrder(-100)]   
    public class BeatClock : MonoBehaviour
    {
        [SerializeField] private SongClock clock;

        public static BeatClock Instance { get; private set; }

        public double Beat { get; private set; }
        public float BeatLengthMs { get; private set; } = ChartDataSO.DefaultBeatLengthMs;
        public float Bpm => 60000f / BeatLengthMs;

        public bool IsKiai { get; private set; }

        public event Action<int> OnBeat;          
        public event Action<bool> KiaiChanged;    

        private int _lastBeat = int.MinValue;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(this);  
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
            ChartDataSO chart = NoteManager.Instance != null ? NoteManager.Instance.Chart : null;

            if (chart == null || !clock.IsPlaying)
            {
                _lastBeat = int.MinValue;
                SetKiai(false);   
                return;
            }

            double time = clock.SongTimeMs;
            Beat = chart.BeatAt(time);
            BeatLengthMs = chart.GetBeatLengthAt((int)time);

            SetKiai(chart.IsKiai(time));

            int whole = (int)Math.Floor(Beat);
            if (whole == _lastBeat) return;

            _lastBeat = whole;
            OnBeat?.Invoke(whole);
        }

        public float Phase(float loopBeats)
        {
            double loops = Beat / Math.Max(0.01f, loopBeats);
            return (float)(loops - Math.Floor(loops));
        }

        private void SetKiai(bool value)
        {
            if (IsKiai == value) return;

            IsKiai = value;
            KiaiChanged?.Invoke(value);
        }
    }
}
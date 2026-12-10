using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DonKa
{
    public enum Judgement
    {
        Good,
        Ok,
        Bad,
        Miss
    }

    [DefaultExecutionOrder(-100)]

    public class JudgementSystem : MonoBehaviour
    {
        [SerializeField] private SongClock clock;
        //[SerializeField] private NoteManager notes;
        [SerializeField] private InputHandler input;
        [SerializeField] private JudgementConfig config;
        public JudgementConfig Config => config;
        public event Action<Judgement, double> OnJudged;
        public event Action<Judgement, NoteType> OnNoteHit;
        public event Action<DrumInput, NoteType?> OnDrumResolved;
        public event Action<int> OnBonusScore;
        public event Action<NoteData> OnBalloonStart;
        public event Action<int, int> OnBalloonHit;
        public event Action<bool> OnBalloonEnd;
        public event Action<int> OnDrumrollHit;
        public event Action<int> OnDrumrollEnd;
        public event Action<DrumInput, NoteType> OnLongHit;
        private NoteView _activeBalloon;
        private NoteView _activeDrumroll;
        private PendingBigHit? _pendingBigHit;
        private struct PendingBigHit
        {
            public NoteType noteType;
            public Judgement judgement;
            public DrumInput drumInput;
            public double time;
        }
        public static JudgementSystem Instance { get; private set; }

        void OnEnable() 
        { 
            input.DrumHit += OnDrumHit; 
        }
        void OnDisable() 
        {
            input.DrumHit -= OnDrumHit; 
        }

        void Awake()
        {
            if (Instance != null)
            {
                Destroy(this);
                return;
            }
            Instance = this;
        }
        void Update()
        {
            if (!clock.IsPlaying) return;

            double time = clock.SongTimeMs;
            ResolvePendingBigHit(time);

            NoteView noteView;
            while ((noteView = FirstPending()) != null && time - noteView.Data.timeMs > config.badWindowMs)
            {
                noteView.Judged = true;
                OnJudged?.Invoke(Judgement.Miss, time - noteView.Data.timeMs);
            }

            FinishEndedLongNotes(time);
            //UpdateBalloonStart(time);
        }

        // Note dài hết thời lượng: đánh dấu xong để NoteManager thu hồi. Balloon chưa đủ số lần đập thì tính là Miss.
        void FinishEndedLongNotes(double time)
        {
            var activeNotesList = NoteManager.Instance.ActiveNotes;
            for (int i = 0; i < activeNotesList.Count; i++)
            {
                NoteView noteView = activeNotesList[i];
                if (!noteView.IsLong || noteView.Judged || time < noteView.Data.endTimeMs) continue;

                noteView.Judged = true;

                if (noteView == _activeBalloon)
                {
                    _activeBalloon = null;
                    OnBalloonEnd?.Invoke(false);
                }
                else if (noteView == _activeDrumroll)
                {
                    _activeDrumroll = null;
                    OnDrumrollEnd?.Invoke(noteView.HitsDone);
                }
            }
        }

        void OnDrumHit(DrumInput drumInput)
        {
            NoteType? matched = ProcessHit(drumInput);
            OnDrumResolved?.Invoke(drumInput, matched);
        }

        NoteType? ProcessHit(DrumInput drumInput)
        {
            if (!clock.IsPlaying) return null;

            double time = clock.SongTimeMs;
            ResolvePendingBigHit(time);
            if(_pendingBigHit.HasValue && TryCompleteDoubleHit(drumInput, time, out NoteType bigNoteType))
            {
                _pendingBigHit = null;
                return bigNoteType;
            }

            NoteView longNote = CurrentLongNote(time);
            if (longNote != null)
            {
                HitLongNote(longNote, drumInput);
                return null;
            }

            NoteView noteView = FirstPending();
            if (noteView == null) return null;

            double delta = time - noteView.Data.timeMs;
            double abs = Math.Abs(delta);

            if (abs > config.badWindowMs) return null;

            NoteType noteType = noteView.Data.type;
            bool isBig = noteType == NoteType.BigDon || noteType == NoteType.BigKa;
            bool matches = Matches(noteType, drumInput);

            Judgement judgement;
            if (!matches) judgement = Judgement.Bad;
            else if (abs <= config.goodWindowMs) judgement = Judgement.Good;
            else if (abs <= config.okWindowMs) judgement = Judgement.Ok;
            else judgement = Judgement.Bad;

            if (matches) NoteManager.Instance.Release(noteView);
            else noteView.Judged = true;
            OnJudged?.Invoke(judgement, delta);

            if (isBig && matches)
            {
                _pendingBigHit = new PendingBigHit 
                { 
                    noteType = noteType,
                    judgement = judgement, 
                    drumInput = drumInput, 
                    time = time 
                };

                return SmallOf(noteType);
            }

            OnNoteHit?.Invoke(judgement, isBig ? SmallOf(noteType) : noteType);
            return matches ? noteType : (NoteType?)null;
        }

        // Note dài đang diễn ra tại thời điểm time (chưa xong), hoặc null
        NoteView CurrentLongNote(double time)
        {
            var list = NoteManager.Instance.ActiveNotes;
            for (int i = 0; i < list.Count; i++)
            {
                NoteView noteView = list[i];
                if (!noteView.IsLong || noteView.Judged) continue;
                if (time >= noteView.Data.timeMs && time <= noteView.Data.endTimeMs) return noteView;
            }
            return null;
        }

        void HitLongNote(NoteView noteView, DrumInput drumInput)
        {
            if (noteView.IsBalloon) EnsureBalloonStarted(noteView);

            noteView.RegisterHit();
            OnLongHit?.Invoke(drumInput, noteView.Data.type);

            if (noteView.IsBalloon)
            {
                OnBalloonHit?.Invoke(noteView.HitsDone, noteView.Data.hitCount);
            }
            else
            {
                _activeDrumroll = noteView;
                OnDrumrollHit?.Invoke(noteView.HitsDone);
            }

            int points = noteView.Data.type == NoteType.BigDrumroll ? config.rollPoint * 2 : config.rollPoint;
            OnBonusScore?.Invoke(points);

            if (noteView.IsBalloon && noteView.HitsDone >= noteView.Data.hitCount)
            {
                noteView.Judged = true;
                OnBonusScore?.Invoke(config.balloonPoint);
                if (noteView == _activeBalloon) _activeBalloon = null;
                OnBalloonEnd?.Invoke(true);
            }
        }

        // Note THƯỜNG chưa chấm sớm nhất (bỏ qua note dài). Active theo thứ tự thời gian nên chỉ cần quét từ đầu.
        NoteView FirstPending()
        {
            var list = NoteManager.Instance.ActiveNotes;
            for (int i = 0; i < list.Count; i++)
                if (!list[i].Judged && !list[i].IsLong) return list[i];
            return null;
        }

        static bool Matches(NoteType note, DrumInput drum)
        {
            return drum == DrumInput.Don
                ? (note == NoteType.Don || note == NoteType.BigDon)
                : (note == NoteType.Ka || note == NoteType.BigKa);
        }

        //void UpdateBalloonStart(double time)
        //{
        //    if (_activeBalloon != null) return;

        //    var list = notes.ActiveNotes;
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        NoteView n = list[i];
        //        if (!n.IsBalloon || n.Judged) continue;
        //        if (time >= n.Data.timeMs && time <= n.Data.endTimeMs)
        //        {
        //            EnsureBalloonStarted(n);
        //            return;
        //        }
        //    }
        //}

        void EnsureBalloonStarted(NoteView noteView)
        {
            if (_activeBalloon == noteView) return;
            _activeBalloon = noteView;
            OnBalloonStart?.Invoke(noteView.Data);
        }

        private void ResolvePendingBigHit(double time)
        {
            if (!_pendingBigHit.HasValue || time - _pendingBigHit.Value.time < config.doubleHitWindowMs) return;

            PendingBigHit pendingBigHit = _pendingBigHit.Value;
            _pendingBigHit = null;
            OnNoteHit?.Invoke(pendingBigHit.judgement, SmallOf(pendingBigHit.noteType));
        }

        private bool TryCompleteDoubleHit(DrumInput drum, double time, out NoteType bigType)
        {
            bigType = default;

            PendingBigHit pending = _pendingBigHit.Value;
            if (time - pending.time > config.doubleHitWindowMs || drum != pending.drumInput) return false;

            _pendingBigHit = null;
            bigType = pending.noteType;
            OnNoteHit?.Invoke(pending.judgement, pending.noteType);
            return true;
        }

        private static NoteType SmallOf(NoteType type)
        {
            switch (type)
            {
                case NoteType.BigDon: return NoteType.Don;
                case NoteType.BigKa: return NoteType.Ka;
                default: return type;
            }
        }
    }
}
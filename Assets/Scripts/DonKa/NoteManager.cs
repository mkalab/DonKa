using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace DonKa
{
    public class NoteManager : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private SongClock clock;
        [SerializeField] private Transform noteContainer;
        [SerializeField] private SpriteRenderer laneRenderer;
        [SerializeField] private SpriteRenderer hitMarkerRenderer;

        [Header("Skin")]
        [SerializeField] private NoteVisualSet visuals;
        [SerializeField] private NoteMoodSource moodSource;

        [Header("Scroll")]
        [SerializeField] private float approachTimeMs = 1500f;
        [SerializeField] private int longNoteOrder = 2;       // note dài nằm dưới mọi note thường
        [SerializeField] private int hitNoteOrderBase = 3;    // note thường: note sớm hơn nằm trên
        private ChartData _chart;   
        [Header("Label")]
        [SerializeField] private LabelRule labelRule;
        [SerializeField] private LabelVariant[] labels;
        [Header("Animation Sync")]
        [SerializeField] private float animLoopBeats = 1f;

        private readonly List<NoteView> activeNotes = new List<NoteView>();
        private readonly Dictionary<NoteType, ObjectPool<NoteView>> pools = new Dictionary<NoteType, ObjectPool<NoteView>>();
        private int _nextIndex;

        private float _hitX, _spawnX, _de_spawnX;
        private float _laneY, _laneZ;
        private bool _isLayoutCached;

        public IReadOnlyList<NoteView> ActiveNotes => activeNotes;
        public ChartData Chart => _chart;

        void Awake()
        {
            if (visuals == null)
            {
                Debug.LogError("[NoteManager] Chưa gán Note Visual Set.", this);
                return;
            }

            // Mỗi loại note có pool riêng vì prefab (và Animator) khác nhau
            foreach (NoteVisualSet.Entry entry in visuals.entries)
            {
                if (entry.prefab == null) continue;

                NoteView prefab = entry.prefab; 
                pools[entry.type] = new ObjectPool<NoteView>(
                    createFunc: () => Instantiate(prefab, noteContainer),
                    actionOnGet: view => view.gameObject.SetActive(true),
                    actionOnRelease: view => view.gameObject.SetActive(false),
                    actionOnDestroy: view => Destroy(view.gameObject),
                    defaultCapacity: 16);
            }

            foreach (NoteType type in Enum.GetValues(typeof(NoteType)))
            {
                if (!pools.ContainsKey(type))
                    Debug.LogWarning($"[NoteManager] Note Visual Set chưa có prefab cho {type}.", this);
            }
        }

        void Start()
        {
            CacheLayout();
        }

        public void Init(ChartData data)
        {
            _chart = data;
            _nextIndex = 0;
            labels = labelRule != null ? labelRule.Classify(data) : null;
        }

        public void CacheLayout()
        {
            if (laneRenderer == null || hitMarkerRenderer == null) return;

            Bounds lane = laneRenderer.bounds;
            Bounds marker = hitMarkerRenderer.bounds;

            _hitX = marker.center.x;
            _laneY = marker.center.y;
            _laneZ = hitMarkerRenderer.transform.position.z;

            float margin = marker.extents.x;
            _spawnX = lane.max.x + margin;
            _de_spawnX = lane.min.x - margin;

            _isLayoutCached = true;
        }

        void Update()
        {
            if (!clock.IsPlaying) return;
            if (!_isLayoutCached) CacheLayout();

            double time = clock.SongTimeMs;

            for (int i = activeNotes.Count - 1; i >= 0; i--)
            {
                if (activeNotes[i].IsFinished(time, _de_spawnX))
                    Release(activeNotes[i]);
            }

            while (_nextIndex < _chart.notes.Count &&
                   _chart.notes[_nextIndex].timeMs - time <= approachTimeMs)
            {
                Spawn(_chart.notes[_nextIndex], _nextIndex);
                _nextIndex++;
            }

            double loops = _chart.BeatAt(time) / Mathf.Max(0.01f, animLoopBeats);
            float phase = (float)(loops - Math.Floor(loops));
            var ctx = new ScrollContext(time, _hitX, _spawnX, approachTimeMs, _laneY, _laneZ, phase);
            for (int i = 0; i < activeNotes.Count; i++)
            {
                NoteView note = activeNotes[i];
                note.Layout(in ctx);
                note.SetSortingOrder(note.IsLong
                    ? longNoteOrder
                    : hitNoteOrderBase + activeNotes.Count - i);
            }
        }

        void Spawn(NoteData data, int index)
        {
            if (!pools.TryGetValue(data.type, out ObjectPool<NoteView> pool))
            {
                Debug.LogWarning($"[NoteManager] Bỏ qua note {data.type} tại {data.timeMs} ms: chưa có prefab.", this);
                return;
            }

            NoteView view = pool.Get();
            var style = new NoteStyle
            {
                mood = moodSource != null ? moodSource.GetMood(data) : NoteMood.Idle,
                label = labels != null ? labels[index] : LabelVariant.Full
            };
            view.Bind(data, style);
            activeNotes.Add(view);
        }

        public void Release(NoteView view)
        {
            if (!activeNotes.Remove(view)) return;
            pools[view.Data.type].Release(view);
        }
    }
}
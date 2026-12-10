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
        private ChartDataSO _chart;
        [Header("Label")]
        [SerializeField] private LabelRule labelRule;
        [SerializeField] private LabelVariant[] labels;
        [Header("Animation Sync")]
        [SerializeField] private float animLoopBeats = 1f;

        public event Action onNoteSpawn;
        public event Action OnNotesStarted;
        public event Action OnNotesFinished;
        private bool _startToSpawn;
        private bool _notesFinished;

        private readonly List<NoteView> activeNotes = new List<NoteView>();
        private readonly Dictionary<NoteType, ObjectPool<NoteView>> pools = new Dictionary<NoteType, ObjectPool<NoteView>>();
        private int _nextIndex;

        private float _hitX, _spawnX, _de_spawnX;
        private float _laneY, _laneZ;
        private bool _isLayoutCached;
        private Vector2 _balloonStop;
        [SerializeField] private Transform balloonAnchor; 

        public IReadOnlyList<NoteView> ActiveNotes => activeNotes;
        public ChartDataSO Chart => _chart;
        public static NoteManager Instance;

        void Awake()
        {
            if(Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            if (visuals == null)
            {
                Debug.LogError("[NoteManager] Note Visual Set is not assigned.", this);
                return;
            }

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
                    Debug.LogWarning($"[NoteManager] Note Visual Set has no prefab for {type}.", this);
            }

            _startToSpawn = false;
        }

        void Start()
        {
            CacheLayout();
        }

        public bool Init(ChartDataSO data)
        {
            if (data == null)
            {
                Debug.LogError("[NoteManager] Cannot initialize because the chart is null.", this);
                _chart = null;
                labels = null;
                return false;
            }
            if (data.notes == null)
            {
                Debug.LogError($"[NoteManager] Chart '{data.name}' has no note list.", this);
                _chart = null;
                labels = null;
                return false;
            }

            _chart = data;
            _nextIndex = 0;
            _startToSpawn = false;
            _notesFinished = false;
            labels = labelRule != null ? labelRule.Classify(data) : null;
            if (moodSource != null) moodSource.Init(data);
            return true;
        }

        public void CacheLayout()
        {
            if (laneRenderer == null || hitMarkerRenderer == null) return;

            Bounds lane = laneRenderer.bounds;
            Bounds marker = hitMarkerRenderer.bounds;

            _hitX = marker.center.x;
            _laneY = marker.center.y;
            _laneZ = hitMarkerRenderer.transform.position.z;
            
            _balloonStop = balloonAnchor != null
                ? (Vector2)balloonAnchor.position
                : new Vector2(_hitX, _laneY);

            float margin = marker.extents.x;
            _spawnX = lane.max.x + margin;
            _de_spawnX = lane.min.x - margin;

            _isLayoutCached = true;
        }

        void Update()
        {
            if (!clock.IsPlaying || _chart == null) return;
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

            if (!_notesFinished && _nextIndex >= _chart.notes.Count && activeNotes.Count == 0)
            {
                _notesFinished = true;
                OnNotesFinished?.Invoke();
            }

            float phase = BeatClock.Instance.Phase(animLoopBeats);
            var ctx = new ScrollContext(time, _hitX, _spawnX, _balloonStop, approachTimeMs, _laneY, _laneZ, phase);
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
                Debug.LogWarning($"[NoteManager] Skipping {data.type} note at {data.timeMs} ms: no prefab is assigned.", this);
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

            if (!_startToSpawn)
            {
                _startToSpawn = true;
                OnNotesStarted?.Invoke();
            }
            onNoteSpawn?.Invoke();
        }

        public void Release(NoteView view)
        {
            if (!activeNotes.Remove(view)) return;
            pools[view.Data.type].Release(view);
        }
    }
}
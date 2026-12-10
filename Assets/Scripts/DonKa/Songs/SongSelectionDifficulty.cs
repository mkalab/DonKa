using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class SongSelectionDifficulty : MonoBehaviour, IPointerClickHandler, ISubmitHandler, ISelectHandler
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text artistLabel;
        [SerializeField] private TMP_Text noteCountLabel;
        [SerializeField] private TMP_Text difficultyLabel;
        [SerializeField] private Image thumbnail;
        [SerializeField] private GameObject selectedMarker;

        private Button _button;
        private CoverDisplay _cover;

        public ChartDataSO Chart { get; private set; }

        public RectTransform RectTransform => (RectTransform)transform;

        public event Action<SongSelectionDifficulty> Clicked;
        public event Action<SongSelectionDifficulty> DoubleClicked;
        public event Action<SongSelectionDifficulty> Submitted;
        public event Action<SongSelectionDifficulty> Focused;

        private bool _doubleClickPending;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _cover = new CoverDisplay(thumbnail);
            EnsureMarquee(titleLabel);
            EnsureMarquee(artistLabel);
            EnsureMarquee(difficultyLabel);
        }

        private void LateUpdate()
        {
            if (!_doubleClickPending) return;

            _doubleClickPending = false;
            DoubleClicked?.Invoke(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Clicked?.Invoke(this);

            if (eventData.clickCount >= 2)
                _doubleClickPending = true;
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (_button == null || !_button.IsInteractable()) return;

            Submitted?.Invoke(this);
        }

        public void OnSelect(BaseEventData eventData)
        {
            Focused?.Invoke(this);
        }

        public void BindChart(ChartDataSO chart)
        {
            Chart = chart;

            SetText(titleLabel, chart != null ? chart.DisplayTitle : string.Empty);
            SetText(artistLabel, chart != null ? chart.artist : string.Empty);
            SetText(noteCountLabel, chart != null ? $"Notes: {chart.notes.Count}" : string.Empty);
            SetText(difficultyLabel, chart != null ? chart.DifficultyLabel : string.Empty);
            _cover.Show(chart != null ? chart.cover : null);

            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            if (selectedMarker != null) selectedMarker.SetActive(selected);
        }

        private static void EnsureMarquee(TMP_Text label)
        {
            if (label != null && label.GetComponent<TextMarqueeHelper>() == null)
                label.gameObject.AddComponent<TextMarqueeHelper>();
        }

        private static void SetText(TMP_Text label, string text)
        {
            if (label != null) label.text = text;
        }
    }
}
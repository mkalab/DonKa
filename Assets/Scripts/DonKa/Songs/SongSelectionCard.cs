using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class SongSelectionCard : MonoBehaviour, IPointerClickHandler, ISubmitHandler, ISelectHandler
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text artistLabel;
        [SerializeField] private Image thumbnail;
        [SerializeField] private GameObject selectedMarker;

        private Button _button;
        private CoverDisplay _cover;
        public SongSO Song { get; private set; }

        public RectTransform RectTransform => (RectTransform)transform;

        public event Action<SongSelectionCard> Clicked;
        public event Action<SongSelectionCard> DoubleClicked;
        public event Action<SongSelectionCard> Submitted;
        public event Action<SongSelectionCard> Focused;

        private bool _doubleClickPending;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _cover = new CoverDisplay(thumbnail);
            EnsureMarquee(titleLabel);
            EnsureMarquee(artistLabel);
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

        public void BindSong(SongSO song)
        {
            Song = song;

            ChartDataSO representative = song != null ? song.Representative : null;
            SetText(titleLabel, representative != null ? representative.DisplayTitle : string.Empty);
            SetText(artistLabel, representative != null ? representative.artist : string.Empty);
            _cover.Show(representative != null ? representative.cover : null);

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
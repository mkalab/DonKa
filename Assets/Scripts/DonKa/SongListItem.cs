using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    /// Gắn lên object Button của mẫu (prefab) dòng bài hát.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class SongListItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleLabel;
        [SerializeField] private TMP_Text artistLabel;

        [Tooltip("Tùy chọn: bật khi bài này đang được chọn.")]
        [SerializeField] private GameObject selectedMarker;

        private Button _button;

        public ChartDataSO Chart { get; private set; }

        public event Action<SongListItem> Clicked;

        /// Tên hiển thị của chart; chart chưa điền title thì dùng tên asset.
        public static string TitleOf(ChartDataSO chart)
        {
            if (chart == null) return string.Empty;
            return string.IsNullOrEmpty(chart.title) ? chart.name : chart.title;
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (_button != null) _button.onClick.RemoveListener(HandleClick);
        }

        public void Bind(ChartDataSO chart)
        {
            Chart = chart;

            if (titleLabel != null) titleLabel.text = TitleOf(chart);
            if (artistLabel != null) artistLabel.text = chart != null ? chart.artist : string.Empty;

            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            if (selectedMarker != null) selectedMarker.SetActive(selected);
        }

        private void HandleClick()
        {
            Clicked?.Invoke(this);
        }
    }
}
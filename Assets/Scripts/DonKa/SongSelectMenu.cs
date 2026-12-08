using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    public class SongSelectMenu : MonoBehaviour
    {
        [SerializeField] private SongCatalogSO catalog;
        [SerializeField] private SongListItem itemTemplate;
        [SerializeField] private Transform itemContainer;
        [SerializeField] private TMP_Text detailTitle;
        [SerializeField] private TMP_Text detailArtist;
        [SerializeField] private TMP_Text detailNoteCount;

        [SerializeField] private Button playButton;
        [SerializeField] private Button characterButton;
        [SerializeField] private Button backButton;
        [Tooltip("AudioSource riêng của màn này. Để trống = không nghe thử.")]
        [SerializeField] private AudioSource previewSource;
        [SerializeField] private string backSceneName;
        private readonly List<SongListItem> _items = new List<SongListItem>();
        private ChartDataSO _selected;

        private void Start()
        {
            if(!ValidateReferences()) return;

            BuildItems();
            if(_items.Count == 0)
            {
                Debug.LogWarning("[SongSelectMenu] Catalog không có bài nào.", this);
                RefreshDetail();
                return;
            }

            ChartDataSO initial = GameSession.SelectedChart;
            Select(FindItem(initial) != null ? initial : _items[0].Chart);
            FocusSelectedItem();
        }

        private void OnEnable()
        {
            if (playButton != null) playButton.onClick.AddListener(HandlePlayClicked);
            if (characterButton != null) characterButton.onClick.AddListener(HandleCharacterClicked);
            if (backButton != null) backButton.onClick.AddListener(HandleBackClicked);
        }

        private void OnDisable()
        {
            if (playButton != null) playButton.onClick.RemoveListener(HandlePlayClicked);
            if (characterButton != null) characterButton.onClick.RemoveListener(HandleCharacterClicked);
            if (backButton != null) backButton.onClick.RemoveListener(HandleBackClicked);
        }

        private void OnDestroy()
        {
            for(int i = 0; i < _items.Count; i++)
            {
                if (_items[i] != null) _items[i].Clicked -= HandleItemClicked;
            }
            _items.Clear();
        }

        private bool ValidateReferences()
        {
            bool valid = true;

            if (catalog == null)
            {
                Debug.LogError("[SongSelectMenu] Chưa gán Catalog.", this);
                valid = false;
            }
            if (itemTemplate == null)
            {
                Debug.LogError("[SongSelectMenu] Chưa gán Item Template.", this);
                valid = false;
            }
            if (itemContainer == null)
            {
                Debug.LogError("[SongSelectMenu] Chưa gán Item Container.", this);
                valid = false;
            }

            return valid;
        }

        private void BuildItems()
        {
            if(itemTemplate.gameObject.scene.IsValid())
            {
                itemTemplate.gameObject.SetActive(false);
            }

            IReadOnlyList<ChartDataSO> charts = catalog.Charts;
            for(int i = 0; i < charts.Count; i++)
            {
                if(charts[i] == null) continue;

                SongListItem item = Instantiate(itemTemplate, itemContainer, false);
                item.gameObject.SetActive(true);
                item.Bind(charts[i]);
                item.Clicked += HandleItemClicked;
                _items.Add(item);
            }
        }

        private void HandleItemClicked(SongListItem item)
        {
            if (item == _selected)
            {
                StartGame();
            }
            else Select(item.Chart);
        }

        private void Select(ChartDataSO chart)
        {
            if (chart == null) return;

            _selected = chart;
            GameSession.SelectedChart = chart;

            for(int i = 0; i < _items.Count; i++)
            {
                _items[i].SetSelected(_items[i].Chart == chart);
            }
           
            RefreshDetail();
            FocusSelectedItem();
        }
        private void RefreshDetail()
        {
            if (detailTitle != null) detailTitle.text = SongListItem.TitleOf(_selected);
            if (detailArtist != null) detailArtist.text = _selected != null ? _selected.artist : string.Empty;
            if (detailNoteCount != null) detailNoteCount.text = _selected != null ? _selected.notes.Count.ToString() : string.Empty;

            if (playButton != null) playButton.interactable = _selected != null;
        }

        private void PlayPreview(ChartDataSO chart)
        {
            if (previewSource == null) return;

            previewSource.Stop();
            if (chart == null || chart.music == null) return;

            previewSource.clip = chart.music;
            previewSource.loop = true;
            previewSource.Play();
        }

        private SongListItem FindItem(ChartDataSO chart)
        {
            if (chart == null) return null;

            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Chart == chart) return _items[i];
            }
            return null;
        }
        private void FocusSelectedItem()
        {
            if (EventSystem.current == null) return;

            SongListItem focus = FindItem(_selected);
            if (focus != null) EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }

        private void StartGame()
        {
            if (_selected == null) return;

            GameSession.SelectedChart = _selected;
            SceneLoader.Instance.Load(SceneNames.Game);
        }

        private void HandlePlayClicked()
        {
            StartGame();
        }

        private void HandleCharacterClicked()
        {
            SceneLoader.Instance.Load(SceneNames.SelectBackgroundCharacter);
        }

        private void HandleBackClicked()
        {
            if (string.IsNullOrEmpty(backSceneName))
            {
                Debug.LogWarning("[SongSelectMenu] Chưa điền Back Scene Name.", this);
                return;
            }
            SceneLoader.Instance.Load(backSceneName);
        }
    }
}

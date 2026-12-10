using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    public class SongSelectMenu : MonoBehaviour
    {
        [SerializeField] private SongCatalogSO catalog;
        [SerializeField] private SongSelectionCard cardTemplate;
        [Tooltip("Content của Scroll View ")]
        [SerializeField] private Transform cardRoot;
        [SerializeField] private SongCardPreview preview;

        private readonly List<SongSelectionCard> _cards = new List<SongSelectionCard>();
        private SongSO _selected;
        private ScrollRect _scrollRect;

        private void Start()
        {
            if (!ValidateReferences()) return;

            _scrollRect = cardRoot.GetComponentInParent<ScrollRect>();
            if (preview != null) preview.Hide();

            BuildCards();
            if (_cards.Count == 0)
            {
                Debug.LogWarning("[SongSelectMenu] The Song Catalog contains no songs.", this);
                return;
            }

            // Quay lại từ màn chọn độ khó / chọn nhân vật thì giữ bài đã chọn trước đó
            if (FindCard(GameSession.SelectedSong) != null)
                Select(GameSession.SelectedSong);

            FocusSelectedCard();
        }

        private void Update()
        {
            // Bấm vào chỗ trống làm EventSystem mất object được chọn, khi đó phím mũi tên ngừng hoạt động
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || _cards.Count == 0) return;

            if (eventSystem.currentSelectedGameObject == null)
                FocusSelectedCard();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i] == null) continue;

                _cards[i].Clicked -= HandleCardClicked;
                _cards[i].DoubleClicked -= HandleCardDoubleClicked;
                _cards[i].Submitted -= HandleCardSubmitted;
                _cards[i].Focused -= HandleCardFocused;
            }
            _cards.Clear();
        }

        private bool ValidateReferences()
        {
            bool valid = true;

            if (catalog == null)
            {
                Debug.LogError("[SongSelectMenu] Catalog is not assigned.", this);
                valid = false;
            }
            if (cardTemplate == null)
            {
                Debug.LogError("[SongSelectMenu] Card Template is not assigned.", this);
                valid = false;
            }
            if (cardRoot == null)
            {
                Debug.LogError("[SongSelectMenu] Card Root is not assigned.", this);
                valid = false;
            }

            // Preview là một panel nằm sẵn trong scene để bật/tắt, không phải mẫu để nhân bản như Card Template
            if (preview != null && !preview.gameObject.scene.IsValid())
            {
                Debug.LogError("[SongSelectMenu] Preview references a prefab asset. Assign the Song Card Preview instance from the scene Hierarchy.", this);
                preview = null;
            }
            return valid;
        }

        private void BuildCards()
        {
            if (cardTemplate.gameObject.scene.IsValid())
                cardTemplate.gameObject.SetActive(false);

            IReadOnlyList<SongSO> songs = catalog.Songs;
            for (int i = 0; i < songs.Count; i++)
            {
                if (songs[i] == null || songs[i].Representative == null) continue;

                SongSelectionCard card = Instantiate(cardTemplate, cardRoot, false);
                card.gameObject.SetActive(true);
                card.BindSong(songs[i]);
                card.Clicked += HandleCardClicked;
                card.DoubleClicked += HandleCardDoubleClicked;
                card.Submitted += HandleCardSubmitted;
                card.Focused += HandleCardFocused;
                _cards.Add(card);
            }

            ConfigureVerticalNavigation();
        }

        private void ConfigureVerticalNavigation()
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                Button button = _cards[i].GetComponent<Button>();
                Navigation navigation = button.navigation;
                navigation.mode = Navigation.Mode.Vertical;
                button.navigation = navigation;
            }
        }

        private void HandleCardClicked(SongSelectionCard card)
        {
            Select(card.Song);
        }

        // Phím mũi tên (hoặc bấm chuột) đưa focus tới thẻ này: chọn luôn bài đó
        private void HandleCardFocused(SongSelectionCard card)
        {
            if (card.Song == _selected) return;

            Select(card.Song);
        }

        private void HandleCardDoubleClicked(SongSelectionCard card)
        {
            Select(card.Song);
            if (preview != null)
                preview.Show(card.Song != null ? card.Song.Representative : null);
        }

        private void HandleCardSubmitted(SongSelectionCard card)
        {
            if (card == null || card.Song == null) return;

            if (card.Song == _selected)
                SceneLoader.Instance.Load(SceneNames.SelectSongDifficulty);
            else
                Select(card.Song);
        }

        private void Select(SongSO song)
        {
            _selected = song;
            GameSession.SelectedSong = song;

            for (int i = 0; i < _cards.Count; i++)
                _cards[i].SetSelected(_cards[i].Song == song);

            if (preview != null) preview.Hide();

            SongSelectionCard card = FindCard(song);
            if (card != null && _scrollRect != null) _scrollRect.EnsureVisible(card.RectTransform);
        }

        private SongSelectionCard FindCard(SongSO song)
        {
            if (song == null) return null;

            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i].Song == song) return _cards[i];
            }
            return null;
        }

        private void FocusSelectedCard()
        {
            if (EventSystem.current == null || _cards.Count == 0) return;

            SongSelectionCard focus = FindCard(_selected);
            if (focus == null) focus = _cards[0];
            EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }
    }
}
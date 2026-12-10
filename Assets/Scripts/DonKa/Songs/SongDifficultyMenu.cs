using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    public class SongDifficultyMenu : MonoBehaviour
    {
        [SerializeField] private SongSelectionDifficulty cardTemplate;
        [SerializeField] private Transform cardRoot;
        [SerializeField] private SongCardPreview preview;
        [SerializeField] private SongSO editorTestSong;

        private readonly List<SongSelectionDifficulty> _cards = new List<SongSelectionDifficulty>();
        private ChartDataSO _selected;
        private ScrollRect _scrollRect;

        private void Start()
        {
            if (!ValidateReferences()) return;

            _scrollRect = cardRoot.GetComponentInParent<ScrollRect>();
            if (preview != null) preview.Hide();

            SongSO song = GameSession.SelectedSong != null ? GameSession.SelectedSong : editorTestSong;
            if (song == null)
            {
                Debug.LogError("[SongDifficultyMenu] No song is selected. Enter from the SelectSong scene or assign an Editor Test Song.", this);
                return;
            }

            BuildCards(song);
            if (FindCard(GameSession.SelectedChart) != null)
                Select(GameSession.SelectedChart);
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

            if (cardTemplate == null)
            {
                Debug.LogError("[SongDifficultyMenu] Card Template is not assigned.", this);
                valid = false;
            }
            if (cardRoot == null)
            {
                Debug.LogError("[SongDifficultyMenu] Card Root is not assigned.", this);
                valid = false;
            }

            if (preview != null && !preview.gameObject.scene.IsValid())
            {
                Debug.LogError("[SongDifficultyMenu] Preview references a prefab asset. Assign the Song Card Preview instance from the scene Hierarchy.", this);
                preview = null;
            }
            return valid;
        }

        private void BuildCards(SongSO song)
        {
            if (cardTemplate.gameObject.scene.IsValid())
                cardTemplate.gameObject.SetActive(false);

            IReadOnlyList<ChartDataSO> charts = song.Charts;
            for (int i = 0; i < charts.Count; i++)
            {
                if (charts[i] == null) continue;

                SongSelectionDifficulty card = Instantiate(cardTemplate, cardRoot, false);
                card.gameObject.SetActive(true);
                card.BindChart(charts[i]);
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

        private void HandleCardClicked(SongSelectionDifficulty card)
        {
            Select(card.Chart);
        }

        // Phím mũi tên (hoặc bấm chuột) đưa focus tới thẻ này: chọn luôn độ khó đó
        private void HandleCardFocused(SongSelectionDifficulty card)
        {
            if (card.Chart == _selected) return;

            Select(card.Chart);
        }

        private void HandleCardDoubleClicked(SongSelectionDifficulty card)
        {
            Select(card.Chart);
            if (preview != null)
                preview.Show(card.Chart);
        }

        private void HandleCardSubmitted(SongSelectionDifficulty card)
        {
            if (card == null || card.Chart == null) return;

            if (card.Chart == _selected)
                SceneLoader.Instance.Load(SceneNames.SelectBackgroundCharacter);
            else
                Select(card.Chart);
        }

        private void Select(ChartDataSO chart)
        {
            _selected = chart;
            GameSession.SelectedChart = chart;

            for (int i = 0; i < _cards.Count; i++)
                _cards[i].SetSelected(_cards[i].Chart == chart);

            if (preview != null) preview.Hide();

            SongSelectionDifficulty card = FindCard(chart);
            if (card != null && _scrollRect != null) _scrollRect.EnsureVisible(card.RectTransform);
        }

        private SongSelectionDifficulty FindCard(ChartDataSO chart)
        {
            if (chart == null) return null;

            for (int i = 0; i < _cards.Count; i++)
            {
                if (_cards[i].Chart == chart) return _cards[i];
            }
            return null;
        }

        private void FocusSelectedCard()
        {
            if (EventSystem.current == null || _cards.Count == 0) return;

            SongSelectionDifficulty focus = FindCard(_selected);
            if (focus == null) focus = _cards[0];
            EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    /// Màn chọn nhân vật nền (scene SelectBGC). Dựng nút từ catalog, lưu lựa chọn ngay khi bấm.
    /// Gắn lên Panel; Panel nên có Grid/Horizontal Layout Group để tự xếp nút.
    [DisallowMultipleComponent]
    public class BackgroundCharacterSelectMenu : MonoBehaviour
    {
        [Header("Dữ liệu")]
        [SerializeField] private BackgroundCharacterCatalogSO catalog;

        [Header("Giao diện")]
        [Tooltip("Nên là prefab. Nếu kéo object trong scene vào, bản gốc sẽ được ẩn làm mẫu.")]
        [SerializeField] private BackgroundCharacterButton buttonTemplate;
        [SerializeField] private Transform buttonRoot;
        [SerializeField] private Button backButton;

        [Header("Điều hướng")]
        [SerializeField] private string returnSceneName = SceneNames.Game;

        private readonly List<BackgroundCharacterButton> _buttons = new List<BackgroundCharacterButton>();
        private BackgroundCharacterSO _selected;

        private void Start()
        {
            if (!ValidateReferences()) return;

            _selected = catalog.LoadSelected();
            BuildButtons();
            RefreshSelection();
            FocusSelectedButton();
        }

        private void OnEnable()
        {
            if (backButton != null) backButton.onClick.AddListener(HandleBackClicked);
        }

        private void OnDisable()
        {
            if (backButton != null) backButton.onClick.RemoveListener(HandleBackClicked);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _buttons.Count; i++)
            {
                if (_buttons[i] != null) _buttons[i].Clicked -= HandleCharacterClicked;
            }
            _buttons.Clear();
        }

        private bool ValidateReferences()
        {
            bool valid = true;

            if (catalog == null)
            {
                Debug.LogError("[BackgroundCharacterSelectMenu] Chưa gán Catalog.", this);
                valid = false;
            }
            if (buttonTemplate == null)
            {
                Debug.LogError("[BackgroundCharacterSelectMenu] Chưa gán Button Template.", this);
                valid = false;
            }
            if (buttonRoot == null)
            {
                Debug.LogError("[BackgroundCharacterSelectMenu] Chưa gán Button Root.", this);
                valid = false;
            }
            return valid;
        }

        private void BuildButtons()
        {
            if (buttonTemplate.gameObject.scene.IsValid())
                buttonTemplate.gameObject.SetActive(false);

            IReadOnlyList<BackgroundCharacterSO> characters = catalog.Characters;
            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i] == null) continue;

                BackgroundCharacterButton button = Instantiate(buttonTemplate, buttonRoot, false);
                button.gameObject.SetActive(true);
                button.Bind(characters[i]);
                button.Clicked += HandleCharacterClicked;
                _buttons.Add(button);
            }
        }

        private void HandleCharacterClicked(BackgroundCharacterButton button)
        {
            _selected = button.Character;
            catalog.SaveSelected(_selected);
            RefreshSelection();
        }

        private void RefreshSelection()
        {
            for (int i = 0; i < _buttons.Count; i++)
                _buttons[i].SetSelected(_buttons[i].Character == _selected);
        }

        // Cho phép điều khiển bằng bàn phím/tay cầm ngay khi vào màn hình
        private void FocusSelectedButton()
        {
            if (EventSystem.current == null || _buttons.Count == 0) return;

            BackgroundCharacterButton focus = _buttons[0];
            for (int i = 0; i < _buttons.Count; i++)
            {
                if (_buttons[i].Character == _selected)
                {
                    focus = _buttons[i];
                    break;
                }
            }
            EventSystem.current.SetSelectedGameObject(focus.gameObject);
        }

        private void HandleBackClicked()
        {
            SceneLoader.Instance.Load(returnSceneName);
        }
    }
}
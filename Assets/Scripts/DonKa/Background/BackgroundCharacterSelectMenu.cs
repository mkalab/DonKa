using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DonKa
{
    [DisallowMultipleComponent]
    public class BackgroundCharacterSelectMenu : MonoBehaviour
    {
        [SerializeField] private BackgroundCharacterCatalogSO catalog;
        [SerializeField] private BackgroundCharacterButton buttonTemplate;
        [SerializeField] private Transform buttonRoot;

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

        private void Update()
        {
            // Bấm vào chỗ trống làm EventSystem mất object được chọn, khi đó phím mũi tên ngừng hoạt động
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || _buttons.Count == 0) return;

            if (eventSystem.currentSelectedGameObject == null)
                FocusSelectedButton();
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _buttons.Count; i++)
            {
                if (_buttons[i] == null) continue;

                _buttons[i].Selected -= HandleCharacterSelected;
                _buttons[i].Submitted -= HandleCharacterSubmitted;
            }
            _buttons.Clear();
        }

        private bool ValidateReferences()
        {
            bool valid = true;

            if (catalog == null)
            {
                Debug.LogError("[BackgroundCharacterSelectMenu] Catalog is not assigned.", this);
                valid = false;
            }
            if (buttonTemplate == null)
            {
                Debug.LogError("[BackgroundCharacterSelectMenu] Button Template is not assigned.", this);
                valid = false;
            }
            if (buttonRoot == null)
            {
                Debug.LogError("[BackgroundCharacterSelectMenu] Button Root is not assigned.", this);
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
                button.Selected += HandleCharacterSelected;
                button.Submitted += HandleCharacterSubmitted;
                _buttons.Add(button);
            }
        }

        private void HandleCharacterSelected(BackgroundCharacterButton button)
        {
            if (button.Character == _selected) return;   // cũng loại luôn lần focus ban đầu, không ghi đè lựa chọn đã lưu

            _selected = button.Character;
            catalog.SaveSelected(_selected);
            RefreshSelection();
        }

        // Enter trên một nhân vật: chọn (và lưu) nhân vật đó rồi vào game
        private void HandleCharacterSubmitted(BackgroundCharacterButton button)
        {
            HandleCharacterSelected(button);
            SceneLoader.Instance.Load(SceneNames.Game);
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
    }
}
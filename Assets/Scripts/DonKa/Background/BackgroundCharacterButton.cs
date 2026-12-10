using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class BackgroundCharacterButton : MonoBehaviour, ISelectHandler, ISubmitHandler
    {
        [SerializeField] private Image previewImage;
        [SerializeField] private TMP_Text nameLabel;
        [SerializeField] private GameObject selectedMarker;

        private Button _button;

        public BackgroundCharacterSO Character { get; private set; }

        public event Action<BackgroundCharacterButton> Selected;
        public event Action<BackgroundCharacterButton> Submitted;

        private void Reset()
        {
            Transform preview = transform.Find("Donchan");
            if (preview != null) previewImage = preview.GetComponent<Image>();

            Transform label = transform.Find("Name");
            if (label != null) nameLabel = label.GetComponent<TMP_Text>();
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

        public void Bind(BackgroundCharacterSO character)
        {
            Character = character;

            if (previewImage != null)
            {
                previewImage.sprite = character != null ? character.preview : null;
                previewImage.enabled = previewImage.sprite != null;
            }

            if (nameLabel != null)
            {
                nameLabel.text = character == null
                    ? string.Empty
                    : string.IsNullOrEmpty(character.displayName) ? character.name : character.displayName;
            }

            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            if (selectedMarker != null) selectedMarker.SetActive(selected);
        }

        private void HandleClick()
        {
            Selected?.Invoke(this);
        }

        public void OnSelect(BaseEventData eventData)
        {
            Selected?.Invoke(this);
        }

        public void OnSubmit(BaseEventData eventData)
        {
            if (_button == null || !_button.IsInteractable()) return;

            Submitted?.Invoke(this);
        }
    }
}
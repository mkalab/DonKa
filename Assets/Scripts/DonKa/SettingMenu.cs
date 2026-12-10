using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DonKa
{
    public class SettingMenu : MonoBehaviour
    {
        [SerializeField] private GameObject settingMenu;
        [SerializeField] private Button menuButton;

        private void Awake()
        {
            if (menuButton != null)
                menuButton.onClick.AddListener(ToggleMenu);

            Hide();
        }

        private void OnDestroy()
        {
            if (menuButton != null)
                menuButton.onClick.RemoveListener(ToggleMenu);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ToggleMenu();
            }
        }

        public void ToggleMenu()
        {
            if (settingMenu != null)
                settingMenu.SetActive(!settingMenu.activeSelf);

            // Xóa trạng thái focus khỏi nút để tránh bấm Space/Enter vô tình kích hoạt lại
            if (EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(null);
        }

        public void Show()
        {
            if (settingMenu != null)
                settingMenu.SetActive(true);
        }

        public void Hide()
        {
            if (settingMenu != null)
                settingMenu.SetActive(false);
        }
    }
}

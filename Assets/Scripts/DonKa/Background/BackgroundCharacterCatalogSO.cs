using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    /// Danh sách nhân vật nền người dùng có thể chọn, và nơi lưu lựa chọn.
    /// Dùng chung cho scene chọn nhân vật (SelectBGC) và scene gameplay.
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Background Character Catalog", fileName = "BackgroundCharacterCatalog")]
    public class BackgroundCharacterCatalogSO : ScriptableObject
    {
        private const string SelectedIdPrefKey = "DonKa.BackgroundCharacter";

        [SerializeField] private BackgroundCharacterSO defaultCharacter;
        [SerializeField] private BackgroundCharacterSO[] characters = new BackgroundCharacterSO[0];

        public IReadOnlyList<BackgroundCharacterSO> Characters => characters;
        public BackgroundCharacterSO Default => defaultCharacter;

        /// Nhân vật đã lưu; không có thì lấy mặc định, không có mặc định thì lấy phần tử đầu danh sách.
        public BackgroundCharacterSO LoadSelected()
        {
            string id = PlayerPrefs.GetString(SelectedIdPrefKey, string.Empty);
            BackgroundCharacterSO saved = FindById(id);
            if (saved != null) return saved;

            if (defaultCharacter != null) return defaultCharacter;

            for (int i = 0; i < characters.Length; i++)
            {
                if (characters[i] != null) return characters[i];
            }
            return null;
        }

        public void SaveSelected(BackgroundCharacterSO character)
        {
            if (character == null || string.IsNullOrEmpty(character.id))
            {
                Debug.LogWarning("[BackgroundCharacterCatalogSO] Could not save: the character is null or has no ID.", this);
                return;
            }

            PlayerPrefs.SetString(SelectedIdPrefKey, character.id);
            PlayerPrefs.Save();
        }

        public BackgroundCharacterSO FindById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;

            for (int i = 0; i < characters.Length; i++)
            {
                if (characters[i] != null && characters[i].id == id) return characters[i];
            }
            return null;
        }

        // Bắt lỗi cấu hình ngay trong Editor: thiếu Id hoặc trùng Id sẽ làm lưu/đọc lựa chọn sai
        private void OnValidate()
        {
            for (int i = 0; i < characters.Length; i++)
            {
                BackgroundCharacterSO a = characters[i];
                if (a == null) continue;

                if (string.IsNullOrEmpty(a.id))
                    Debug.LogWarning($"[BackgroundCharacterCatalogSO] '{a.name}' has no ID.", this);

                for (int j = i + 1; j < characters.Length; j++)
                {
                    BackgroundCharacterSO b = characters[j];
                    if (b != null && a.id == b.id)
                        Debug.LogWarning($"[BackgroundCharacterCatalogSO] '{a.name}' and '{b.name}' share the duplicate ID '{a.id}'.", this);
                }
            }
        }
    }
}
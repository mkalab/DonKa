using System;
using UnityEngine;

namespace DonKa
{
    /// Việc chọn nằm ở scene SelectBGC; slot chỉ đọc lựa chọn đã lưu trong catalog.
    [DisallowMultipleComponent]
    public class BackgroundCharacterSlot : MonoBehaviour
    {
        [Tooltip("Object rỗng quyết định vị trí/kích thước/thứ tự lớp của nhân vật. Prefab nhân vật được dựng làm con của nó.")]
        [SerializeField] private Transform container;
        [SerializeField] private BackgroundCharacterCatalogSO catalog;
        [SerializeField] private BackgroundCharacterSO testOverride;

        private GameObject _instance;

        public BackgroundCharacterSO Current { get; private set; }

        public event Action<BackgroundCharacterSO> Changed;

        private void Start()
        {
            if (!ValidateReferences()) return;

            Apply(catalog.LoadSelected());
        #if UNITY_EDITOR
            if (testOverride != null) 
            {
                Apply(testOverride);
                return;
            }
        #endif
            Apply(catalog.LoadSelected());
        }

        /// Đổi nhân vật ngay trong game và lưu lại (vd nút đổi nhanh trong menu pause).
        public void Select(BackgroundCharacterSO character)
        {
            if (character == null || !ValidateReferences()) return;

            catalog.SaveSelected(character);
            Apply(character);
        }

        private void Apply(BackgroundCharacterSO character)
        {
            if (character == null)
            {
                Debug.LogWarning("[BackgroundCharacterSlot] The catalog has no characters to create.", this);
                return;
            }

            if (character.prefab == null)
            {
                Debug.LogWarning($"[BackgroundCharacterSlot] No prefab is assigned to character '{character.name}'.", this);
                return;
            }

            if (character == Current && _instance != null) return;

            if (_instance != null)
            {
                _instance.SetActive(false);  
                Destroy(_instance);
            }

            Current = character;
            _instance = Instantiate(character.prefab, container, false);
            Changed?.Invoke(character);
        }

        private bool ValidateReferences()
        {
            if (container == null)
            {
                Debug.LogError("[BackgroundCharacterSlot] Container is not assigned.", this);
                return false;
            }
            if (catalog == null)
            {
                Debug.LogError("[BackgroundCharacterSlot] Character Catalog is not assigned.", this);
                return false;
            }
            return true;
        }
    }
}
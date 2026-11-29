using System;
using UnityEngine;

namespace DonKa
{
    /// Bảng "loại note -> prefab hiển thị". Thêm loại note mới chỉ cần thêm một dòng ở đây.
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Note Visual Set", fileName = "NoteVisualSet")]
    public class NoteVisualSet : ScriptableObject
    {
        [Serializable]
        public struct Entry
        {
            public NoteType type;
            public NoteView prefab;
        }

        public Entry[] entries;
    }
}
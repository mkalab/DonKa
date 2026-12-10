using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{

    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Song", fileName = "NewSong")]
    public class SongSO : ScriptableObject
    {
        [SerializeField] private ChartDataSO[] charts = new ChartDataSO[0];

        public IReadOnlyList<ChartDataSO> Charts => charts;
        public ChartDataSO Representative
        {
            get
            {
                for (int i = 0; i < charts.Length; i++)
                {
                    if (charts[i] != null) return charts[i];
                }
                return null;
            }
        }

        private void OnValidate()
        {
            if (Representative == null)
            {
                Debug.LogWarning($"[SongSO] '{name}' has no charts.", this);
                return;
            }

            for (int i = 0; i < charts.Length; i++)
            {
                if (charts[i] == null)
                    Debug.LogWarning($"[SongSO] Entry {i} in '{name}' is empty.", this);
            }
        }

#if UNITY_EDITOR
        /// Lấy mọi ChartDataSO nằm cùng thư mục với asset này và xếp từ dễ đến khó.
        [ContextMenu("Gom chart trong cùng thư mục")]
        private void CollectChartsInFolder()
        {
            string assetPath = UnityEditor.AssetDatabase.GetAssetPath(this);
            string folder = System.IO.Path.GetDirectoryName(assetPath).Replace('\\', '/');
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:ChartDataSO", new[] { folder });

            List<ChartDataSO> found = new List<ChartDataSO>();
            for (int i = 0; i < guids.Length; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[i]);
                ChartDataSO chart = UnityEditor.AssetDatabase.LoadAssetAtPath<ChartDataSO>(path);
                if (chart != null) found.Add(chart);
            }

            if (found.Count == 0)
            {
                Debug.LogWarning($"[SongSO] No ChartDataSO assets were found in '{folder}'.", this);
                return;
            }

            found.Sort(CompareByDifficulty);

            UnityEditor.Undo.RecordObject(this, "Gom chart trong cùng thư mục");
            charts = found.ToArray();
            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"[SongSO] Collected {found.Count} charts for '{name}' from '{folder}'. Check their order if necessary.", this);
        }

        private static int CompareByDifficulty(ChartDataSO a, ChartDataSO b)
        {
            int byRank = DifficultyRank(a).CompareTo(DifficultyRank(b));
            if (byRank != 0) return byRank;

            int byNotes = a.notes.Count.CompareTo(b.notes.Count);
            return byNotes != 0 ? byNotes : string.CompareOrdinal(a.name, b.name);
        }

        // Thứ tự theo tên độ khó kiểu Taiko; tên lạ xếp cuối rồi so theo số nốt
        private static int DifficultyRank(ChartDataSO chart)
        {
            string label = chart.DifficultyLabel.ToLowerInvariant();

            if (label.Contains("inner oni") || System.Array.IndexOf(label.Split(' '), "ura") >= 0) return 4;
            if (label.Contains("oni")) return 3;
            if (label.Contains("muzukashii") || label.Contains("hard")) return 2;
            if (label.Contains("futsuu") || label.Contains("normal")) return 1;
            if (label.Contains("kantan") || label.Contains("easy")) return 0;
            return 5;
        }
#endif
    }
}
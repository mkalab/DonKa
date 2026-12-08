using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Song Catalog", fileName = "SongCatalog")]
    public class SongCatalogSO : ScriptableObject
    {
        [SerializeField] private ChartDataSO[] charts = new ChartDataSO[0];

        public IReadOnlyList<ChartDataSO> Charts => charts;

        // Bắt lỗi cấu hình ngay trong Editor
        private void OnValidate()
        {
            for (int i = 0; i < charts.Length; i++)
            {
                if (charts[i] == null)
                    Debug.LogWarning($"[SongCatalogSO] Phần tử {i} đang trống.", this);
                else if (charts[i].music == null)
                    Debug.LogWarning($"[SongCatalogSO] Chart '{charts[i].name}' chưa có Music.", this);
            }
        }
    }
}
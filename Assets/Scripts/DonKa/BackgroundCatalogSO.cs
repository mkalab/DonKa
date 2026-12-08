using System;
using System.Collections.Generic;
using UnityEngine;

namespace DonKa
{
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Background Catalog", fileName = "BackgroundCatalog")]
    public class BackgroundCatalogSO : ScriptableObject
    {
        [Serializable]
        public struct SeriesRule
        {
            public string label;
            public string[] keywords;
            public BackgroundThemeSO theme;
        }

        [SerializeField] private BackgroundThemeSO defaultTheme;

        [Tooltip("Series/thương hiệu (vd Pokémon). Đứng trước mùa; khớp đầu tiên thắng. Liệt kê cả biến thể có dấu, không dấu, tiếng Nhật.")]
        [SerializeField] private SeriesRule[] seriesRules = new SeriesRule[0];

        public enum SeasonMode
        {
            Manual,       
            AutoByDate,   
        }
        [SerializeField] private SeasonMode seasonMode = SeasonMode.Manual;
        [Tooltip("Chỉ dùng khi Season Mode = Manual. None = tắt tính năng mùa.")]
        [SerializeField] private Season activeSeason = Season.None;
        [SerializeField] private BackgroundThemeSO[] seasonalThemes = new BackgroundThemeSO[0];

        [NonSerialized] private readonly List<BackgroundThemeSO> _pool = new List<BackgroundThemeSO>();
        [NonSerialized] private Season? _runtimeOverride;

        /// Mùa đang áp dụng: ghi đè lúc chạy (nếu có) > tính từ ngày > gõ tay.
        public Season ActiveSeason
        {
            get
            {
                if (_runtimeOverride.HasValue) return _runtimeOverride.Value;
                return seasonMode == SeasonMode.AutoByDate ? SeasonOf(DateTime.Now) : activeSeason;
            }
        }

        /// Cho UI cài đặt gọi. Chỉ sống trong phiên chạy, không ghi vào asset. Lưu lựa chọn thì làm ở chỗ gọi (PlayerPrefs).
        public void SetSeason(Season season) => _runtimeOverride = season;
        public void ClearSeasonOverride() => _runtimeOverride = null;
        public static Season SeasonOf(DateTime date)
        {
            switch (date.Month)
            {
                case 3: case 4: case 5: return Season.Spring;
                case 6: case 7: case 8: return Season.Summer;
                case 9: case 10: case 11: return Season.Autumn;
                default: return Season.Winter;
            }
        }

        // Thứ tự ưu tiên: ép tay trên ChartDataSO > series > mùa > mặc định
        public BackgroundThemeSO Resolve(ChartDataSO chart, out string reason)
        {
            if (chart == null)
            {
                reason = "chart null";
                return defaultTheme;
            }

            if (chart.backgroundOverride != null)
            {
                reason = "ép tay trên ChartDataSO";
                return chart.backgroundOverride;
            }

            string haystack = string.Concat(chart.source, " ", chart.tags, " ", chart.title, " ", chart.titleUnicode);

            for (int i = 0; i < seriesRules.Length; i++)
            {
                SeriesRule rule = seriesRules[i];
                if (rule.theme == null || !ContainsAny(haystack, rule.keywords)) continue;

                reason = $"series '{rule.label}'";
                return rule.theme;
            }

            BackgroundThemeSO seasonal = PickSeasonal();
            if (seasonal != null)
            {
                reason = $"mùa {ActiveSeason}";
                return seasonal;
            }

            reason = "không khớp gì, dùng mặc định";
            return defaultTheme;
        }

        private BackgroundThemeSO PickSeasonal()
        {
            Season season = ActiveSeason;
            if (season == Season.None) return null;

            _pool.Clear();
            for (int i = 0; i < seasonalThemes.Length; i++)
            {
                BackgroundThemeSO t = seasonalThemes[i];
                if (t != null && t.season == season) _pool.Add(t);
            }

            return _pool.Count > 0 ? _pool[UnityEngine.Random.Range(0, _pool.Count)] : null;
        }

        private static bool ContainsAny(string haystack, string[] keywords)
        {
            if (keywords == null || string.IsNullOrWhiteSpace(haystack)) return false;

            for (int i = 0; i < keywords.Length; i++)
            {
                string keyword = keywords[i];
                if (string.IsNullOrWhiteSpace(keyword)) continue;
                if (haystack.IndexOf(keyword.Trim(), StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }
    }
}
using System;
using UnityEngine;

namespace DonKa
{
    /// Dữ liệu sống xuyên các scene trong một phiên chơi.
    /// SelectSong ghi SelectedSong, SelectSongDifficulty ghi SelectedChart, gameplay scene đọc SelectedChart.
    public static class GameSession
    {
        private static SongSO _selectedSong;
        private static ChartDataSO _selectedChart;

        /// Phát ra khi bài hoặc chart được chọn thay đổi. Nhớ hủy đăng ký ở OnDisable.
        public static event Action SelectionChanged;

        /// Đổi sang bài khác sẽ xóa chart đã chọn, vì chart cũ thuộc bài cũ.
        public static SongSO SelectedSong
        {
            get => _selectedSong;
            set
            {
                if (_selectedSong == value) return;

                _selectedSong = value;
                _selectedChart = null;
                SelectionChanged?.Invoke();
            }
        }

        public static ChartDataSO SelectedChart
        {
            get => _selectedChart;
            set
            {
                if (_selectedChart == value) return;

                _selectedChart = value;
                SelectionChanged?.Invoke();
            }
        }

        // Hỗ trợ tắt Domain Reload khi vào Play Mode: static không được tự reset
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _selectedSong = null;
            _selectedChart = null;
        }
    }
}
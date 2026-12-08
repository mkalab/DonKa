using UnityEngine;

namespace DonKa
{
    public static class GameSession
    {
        public static ChartDataSO SelectedChart { get; set; }

        // Hỗ trợ tắt Domain Reload khi vào Play Mode: static không được tự reset
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SelectedChart = null;
        }
    }
}
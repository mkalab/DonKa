using UnityEngine;

namespace DonKa
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] SongClock clock;
        [SerializeField] NoteManager notes;
        [SerializeField] ChartDataSO chart;
        [SerializeField] private BackgroundThemeHost background;
        private bool _initialized;

        void Start()
        {
            if (clock == null)
            {
                Debug.LogError("[GameController] SongClock is not assigned.", this);
                return;
            }
            if (notes == null)
            {
                Debug.LogError("[GameController] NoteManager is not assigned.", this);
                return;
            }

            if (GameSession.SelectedChart != null)
                chart = GameSession.SelectedChart;

            if (chart == null)
            {
                Debug.LogError("[GameController] No chart is selected. Select a difficulty before entering gameplay or assign a chart for testing.", this);
                return;
            }
            if (chart.notes == null)
            {
                Debug.LogError($"[GameController] Chart '{chart.name}' has no note list.", this);
                return;
            }

            if (!notes.Init(chart)) return;
            clock.Play(chart.music);
            if (background != null) background.Apply(chart);
            _initialized = true;
        }

        void OnGUI()
        {
            if (!_initialized || clock == null || chart == null || chart.notes == null) return;

            GUI.Label(new Rect(10, 10, 500, 30), $"songTime: {clock.SongTimeMs:F0} ms");
            GUI.Label(new Rect(10, 30, 500, 30),
                $"chart: {chart.name} | {chart.notes.Count} notes | music: {(chart.music != null ? chart.music.name : "NULL")}");
        }
    }
}
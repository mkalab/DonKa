using UnityEngine;

namespace DonKa
{
    public class GameController : MonoBehaviour
    {
        [SerializeField] SongClock clock;
        [SerializeField] NoteManager notes;
        [SerializeField] ChartDataSO chart;
        [SerializeField] private BackgroundThemeHost background;

        void Start()
        {
            notes.Init(chart);
            clock.Play(chart.music);
            if (background != null) background.Apply(chart);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 10, 500, 30), $"songTime: {clock.SongTimeMs:F0} ms");
            GUI.Label(new Rect(10, 30, 500, 30),
                $"chart: {chart.name} | {chart.notes.Count} notes | music: {(chart.music != null ? chart.music.name : "NULL")}");
        }
    }
}
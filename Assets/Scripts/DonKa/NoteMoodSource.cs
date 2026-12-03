using UnityEngine;

namespace DonKa
{
    public enum NoteMood
    {
        Idle,     
        Smile,
        BigSmile,
        Angry
    }
    public abstract class NoteMoodSource : MonoBehaviour
    {
        public virtual void Init(ChartData chartData) { }
        public abstract NoteMood GetMood(NoteData note);
    }
}
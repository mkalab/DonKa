using UnityEngine;

namespace DonKa
{
    /// "Biểu cảm" của note. Mỗi prefab tự quyết định mood nào ứng với state Animator nào (xem MoodAnimator).
    /// Thêm giá trị mới ở CUỐI enum để dữ liệu đã lưu không bị đổi nghĩa.
    public enum NoteMood
    {
        Idle,     // mặc định (có thể chỉ là 1 frame tĩnh)
        Smile,
        BigSmile,
        Angry
    }

    /// Nơi DUY NHẤT quyết định note trông thế nào. NoteManager chỉ hỏi, không biết luật bên trong.
    /// Có thể thay bằng nguồn dựa trên soul gauge, combo, GoGoTime, hoặc dữ liệu trong chart.
    public abstract class NoteMoodSource : MonoBehaviour
    {
        public abstract NoteMood GetMood(NoteData note);
    }
}
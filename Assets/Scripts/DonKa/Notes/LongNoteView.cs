namespace DonKa
{
    public abstract class LongNoteView : NoteView
    {
        public override bool IsLong => true;

        public override bool IsFinished(double nowMs, float despawnX)
        {
            // Judged do JudgementSystem đặt khi hết giờ / balloon nổ. Quá hạn 500ms mà chưa ai đặt thì thu hồi luôn.
            return Judged || nowMs > Data.endTimeMs + 500;
        }
    }
}
using UnityEngine;

namespace DonKa
{
    public readonly struct ScrollContext
    {
        public readonly double nowMs;
        public readonly float hitX, spawnX, approachMs, y, z;
        public readonly float animPhase;
        public ScrollContext(double nowMs, float hitX, float spawnX, float approachMs, float y, float z, float animPhase)
        {
            this.nowMs = nowMs;
            this.hitX = hitX;
            this.spawnX = spawnX;
            this.approachMs = approachMs;
            this.y = y;
            this.z = z;
            this.animPhase = animPhase;
        }

        /// noteTime == nowMs thì nằm đúng vạch; càng xa trong tương lai càng về bên phải.
        public float XAt(double noteTimeMs)
        {
            float progress = (float)((noteTimeMs - nowMs) / approachMs);
            return hitX + progress * (spawnX - hitX);
        }
    }

    public abstract class NoteView : MonoBehaviour
    {
        public NoteData Data { get; private set; }
        public bool Judged { get; set; }
        public int HitsDone { get; private set; }

        public virtual bool IsLong => false;
        public virtual bool IsBalloon => false;

        /// Gọi MỖI LẦN lấy note ra từ pool: object được tái sử dụng nên phải đặt lại mọi trạng thái.
        public void Bind(NoteData data, NoteStyle style)
        {
            Data = data;
            Judged = false;
            HitsDone = 0;
            OnBind(style);
        }

        /// Gọi mỗi lần người chơi đập trúng note dài này.
        public void RegisterHit()
        {
            HitsDone++;
            OnHit();
        }

        protected abstract void OnBind(NoteStyle style);
        protected virtual void OnHit() { }

        /// Tự đặt vị trí theo thời gian hiện tại.
        public abstract void Layout(in ScrollContext ctx);

        public abstract void SetSortingOrder(int order);

        /// true khi NoteManager có thể thu hồi note này về pool.
        public abstract bool IsFinished(double nowMs, float despawnX);

        public virtual void SetMood(NoteMood mood) { }
    }
}
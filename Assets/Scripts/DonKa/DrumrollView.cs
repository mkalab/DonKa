using UnityEngine;

namespace DonKa
{
    public class DrumrollView : LongNoteView
    {
        [SerializeField] private SpriteRenderer head;
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private SpriteRenderer tail;
        [SerializeField] private MoodAnimator mood;
        protected override void OnBind(NoteStyle style)
        {
            body.enabled = true;
            tail.enabled = true;
            if (mood != null) mood.Apply(style.mood);
        }

        public override void SetMood(NoteMood m)
        {
            if (mood != null) mood.Apply(m);
        }

        public override void Layout(in ScrollContext ctx)
        {
            if (mood != null) mood.SetPhase(ctx.animPhase);

            float headX = ctx.XAt(Data.timeMs);
            float tailRawX = ctx.XAt(Data.endTimeMs);
            bool showTail = tailRawX <= ctx.spawnX;
            float tailX = Mathf.Max(Mathf.Min(tailRawX, ctx.spawnX), headX);

            transform.position = new Vector3(headX, ctx.y, ctx.z);
            tail.enabled = showTail;
            tail.transform.position = new Vector3(tailX, ctx.y, ctx.z);
            body.transform.position = new Vector3((headX + tailX) * 0.5f, ctx.y, ctx.z);

            if (body.sprite != null)
            {
                // size tính theo đơn vị cục bộ, nên chia cho scale của note để ra đúng chiều dài thế giới
                float parentScaleX = Mathf.Max(0.0001f, Mathf.Abs(transform.lossyScale.x));
                body.size = new Vector2((tailX - headX) / parentScaleX, body.sprite.bounds.size.y);
            }
        }

        public override bool IsFinished(double nowMs, float despawnX)
        {
            return nowMs > Data.endTimeMs && tail.transform.position.x<despawnX;
        }

        public override void SetSortingOrder(int order)
        {
            head.sortingOrder = order;      
            body.sortingOrder = order - 2;
            tail.sortingOrder = order - 1;
        }
    }
}
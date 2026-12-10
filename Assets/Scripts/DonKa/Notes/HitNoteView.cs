using UnityEngine;

namespace DonKa
{
    public class HitNoteView : NoteView
    {
        [SerializeField] private SpriteRenderer sprite;
        [SerializeField] private MoodAnimator mood;
        [SerializeField] private NoteLabelView label;

        protected override void OnBind(NoteStyle style)
        {
            if (mood != null) mood.Apply(style.mood);
            if (label != null) label.Apply(style.label);
        }
        
        public override void SetMood(NoteMood m)
        {
            if (mood != null) mood.Apply(m);
        }

        public override void Layout(in ScrollContext ctx)
        {
            if (mood != null) mood.SetPhase(ctx.animPhase);
            transform.position = new Vector3(ctx.XAt(Data.timeMs), ctx.y, ctx.z);
        }

        public override void SetSortingOrder(int order)
        {
            sprite.sortingOrder = order;
            if (label != null) label.SetSortingOrder(order);
        }

        // Note thường đã chấm (Miss) và trôi hẳn khỏi màn hình
        public override bool IsFinished(double nowMs, float despawnX)
        {
            return Judged && transform.position.x < despawnX;
        }
    }
}
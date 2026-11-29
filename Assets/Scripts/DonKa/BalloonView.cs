using UnityEngine;

namespace DonKa
{
    public class BalloonView : LongNoteView
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private MoodAnimator mood;          

        public override bool IsBalloon => true;

        protected override void OnBind(NoteStyle style)
        {
            if (mood != null) mood.Apply(style.mood);
        }

        protected override void OnHit()
        {
            float t = Mathf.Clamp01(HitsDone / (float)Mathf.Max(1, Data.hitCount));
            spriteRenderer.enabled = false;
        }

        public override void Layout(in ScrollContext ctx)
        {
            if (mood != null) mood.SetPhase(ctx.animPhase);

            float x = ctx.XAt(Data.timeMs);
            if (HitsDone > 0) x = Mathf.Max(ctx.hitX, x);
            transform.position = new Vector3(x, ctx.y, ctx.z);
        }

        public override void SetSortingOrder(int order)
        {
            spriteRenderer.sortingOrder = order;
        }
    }
}
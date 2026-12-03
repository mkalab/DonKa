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
            spriteRenderer.enabled = true;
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

            float p = Mathf.Max(0f, (float)((Data.timeMs - ctx.nowMs) / ctx.approachMs));
            Vector2 stop = ctx.balloonStop;
            float x = stop.x + p * (ctx.spawnX - stop.x);
            float y = Mathf.Lerp(stop.y, ctx.y, Mathf.Clamp01(p));
            // Vector2 pivotToCenter = Vector2.Scale(spriteRenderer.sprite.bounds.center, transform.lossyScale);
            // transform.position = new Vector3(x - pivotToCenter.x, y - pivotToCenter.y, ctx.z);

            transform.position = new Vector3(x, y, ctx.z);
        }

        public override void SetSortingOrder(int order)
        {
            spriteRenderer.sortingOrder = order;
        }
    }
}
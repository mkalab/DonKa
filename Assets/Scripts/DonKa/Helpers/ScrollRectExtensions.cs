using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    public static class ScrollRectExtensions
    {
        /// Cuộn tối thiểu để `target` nằm trọn trong vùng nhìn thấy. Unity không tự cuộn khi chọn bằng bàn phím.
        public static void EnsureVisible(this ScrollRect scroll, RectTransform target)
        {
            if (scroll == null || target == null || scroll.content == null) return;

            Canvas.ForceUpdateCanvases();   // layout có thể chưa được dựng ngay sau khi tạo thẻ

            RectTransform viewport = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, target);
            Rect view = viewport.rect;

            Vector2 shift = Vector2.zero;

            if (scroll.vertical)
            {
                if (bounds.max.y > view.yMax) shift.y = -(bounds.max.y - view.yMax);
                else if (bounds.min.y < view.yMin) shift.y = view.yMin - bounds.min.y;
            }

            if (scroll.horizontal)
            {
                if (bounds.min.x < view.xMin) shift.x = view.xMin - bounds.min.x;
                else if (bounds.max.x > view.xMax) shift.x = -(bounds.max.x - view.xMax);
            }

            if (shift == Vector2.zero) return;

            scroll.velocity = Vector2.zero;
            scroll.content.anchoredPosition += shift;
        }
    }
}
using UnityEngine;

namespace DonKa
{
    /// 7 sprite của trống. Quyết định "đang ở trạng thái nào thì dùng sprite nào" nằm ở đây, không nằm trong code điều khiển.
    [CreateAssetMenu(menuName = "ScriptableObject/DonKa/Drum Skin", fileName = "DrumSkin")]
    public class DrumSkin : ScriptableObject
    {
        public Sprite idle;
        public Sprite leftDon, rightDon;
        public Sprite leftKa, rightKa;
        public Sprite bothDon, bothKa;

        /// leftActive / rightActive: nửa trống đó đang "sáng" (vừa bị đánh).
        public Sprite Resolve(bool leftActive, DrumInput leftDrum,
                              bool rightActive, DrumInput rightDrum,
                              DrumSide lastSide, DrumInput lastDrum)
        {
            if (!leftActive && !rightActive) return idle;

            if (leftActive && rightActive)
            {
                if (leftDrum == DrumInput.Don && rightDrum == DrumInput.Don) return bothDon != null ? bothDon : idle;
                if (leftDrum == DrumInput.Ka && rightDrum == DrumInput.Ka) return bothKa != null ? bothKa : idle;

                // Don một bên, Ka một bên: không có sprite riêng => lấy cú đánh sau cùng
                return Single(lastSide, lastDrum);
            }

            return leftActive ? Single(DrumSide.Left, leftDrum) : Single(DrumSide.Right, rightDrum);
        }

        Sprite Single(DrumSide side, DrumInput drum)
        {
            Sprite s = side == DrumSide.Left
                ? (drum == DrumInput.Don ? leftDon : leftKa)
                : (drum == DrumInput.Don ? rightDon : rightKa);
            return s != null ? s : idle;
        }
    }
}
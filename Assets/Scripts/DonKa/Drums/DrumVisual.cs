using UnityEngine;

namespace DonKa
{
    public enum DrumSide { Left, Right }

    public class DrumVisual : MonoBehaviour
    {
        [SerializeField] InputHandler input;
        [SerializeField] SpriteRenderer drumRenderer;
        [SerializeField] DrumSkin skin;
        [Tooltip("Thời gian (giây) mỗi nửa trống giữ trạng thái 'sáng' sau một cú đánh")]
        [SerializeField] float holdSeconds = 0.08f;

        float leftTimer, rightTimer;
        DrumInput leftDrum, rightDrum;
        DrumSide lastSide;
        DrumInput lastDrum;

        void OnEnable()
        {
            input.DrumPressed += OnPressed;
            Refresh();
        }

        void OnDisable() { input.DrumPressed -= OnPressed; }

        void OnPressed(DrumInput drum, DrumSide side)
        {
            if (side == DrumSide.Left) { leftTimer = holdSeconds; leftDrum = drum; }
            else { rightTimer = holdSeconds; rightDrum = drum; }

            lastSide = side;
            lastDrum = drum;
            Refresh();
        }

        void Update()
        {
            bool changed = false;

            if (leftTimer > 0f)
            {
                leftTimer -= Time.deltaTime;
                if (leftTimer <= 0f) changed = true;
            }
            if (rightTimer > 0f)
            {
                rightTimer -= Time.deltaTime;
                if (rightTimer <= 0f) changed = true;
            }

            if (changed) Refresh();
        }

        void Refresh()
        {
            drumRenderer.sprite = skin.Resolve(
                leftTimer > 0f, leftDrum,
                rightTimer > 0f, rightDrum,
                lastSide, lastDrum);
        }
    }
}
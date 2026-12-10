using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    [RequireComponent(typeof(RawImage))]
    public class ThemeScroll : MonoBehaviour
    {
        [Tooltip("Dương = chạy sang trái. 0.05 = 20 giây một vòng.")]
        [SerializeField] private float speed = 0.05f;

        private RawImage _raw;

        private void Awake() 
        {
            _raw = GetComponent<RawImage>();
        }

        private void Update()
        {
            Texture tex = _raw.texture;
            if (tex == null) return;

            Rect r = _raw.rectTransform.rect;
            float tilesX = r.height > 0f && tex.width > 0
                ? (r.width / r.height) * ((float)tex.height / tex.width)
                : 1f;

            _raw.uvRect = new Rect(Mathf.Repeat(Time.time * speed, 1f), 0f, tilesX, 1f);
        }
    }
}
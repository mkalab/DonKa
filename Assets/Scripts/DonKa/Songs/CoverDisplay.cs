using UnityEngine;
using UnityEngine.UI;

namespace DonKa
{
    internal sealed class CoverDisplay
    {
        private readonly Image _image;
        private readonly Sprite _placeholderSprite;
        private readonly Color _placeholderColor;

        public CoverDisplay(Image image)
        {
            _image = image;
            if (image == null) return;

            _placeholderSprite = image.sprite;
            _placeholderColor = image.color;
        }

        public void Show(Sprite cover)
        {
            if (_image == null) return;

            if (cover != null)
            {
                _image.sprite = cover;
                _image.color = Color.white;
            }
            else
            {
                _image.sprite = _placeholderSprite;
                _image.color = _placeholderColor;
            }
        }
    }
}
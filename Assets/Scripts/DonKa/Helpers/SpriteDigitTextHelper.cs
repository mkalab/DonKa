using System.Text;
using TMPro;

namespace DonKa
{
    public sealed class SpriteDigitTextHelper
    {
        private readonly TMP_Text _text;
        private readonly string[] _digitTags = new string[10];
        private readonly StringBuilder _builder = new StringBuilder();

        public SpriteDigitTextHelper(TMP_Text text, int firstDigitSpriteIndex)
        {
            _text = text;
            for (int i = 0; i < _digitTags.Length; i++)
            {
                _digitTags[i] = $"<sprite index={firstDigitSpriteIndex + i}>";
            }
        }

        public void SetValue(int value)
        {
            _builder.Clear();
            AppendDigits(value);
            _text.SetText(_builder);
        }

        private void AppendDigits(int value)
        {
            long number = value;
            if (number < 0)
            {
                _builder.Append('-');
                number = -number;
            }

            AppendDigits((ulong)number);
        }

        private void AppendDigits(ulong value)
        {
            if (value >= 10) AppendDigits(value / 10);
            _builder.Append(_digitTags[(int)(value % 10)]);
        }
    }
}

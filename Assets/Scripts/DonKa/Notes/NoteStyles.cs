namespace DonKa
{
    public enum LabelVariant
    {
        Full,
        Short
    }

    public struct NoteStyle
    {
        public NoteMood mood;
        public LabelVariant label;
    }
}
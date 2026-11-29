namespace DonKa
{
    public enum LabelVariant
    {
        Full,
        Short
    }

    /// Mọi quyết định về hình thức của note được đưa ra LÚC SPAWN, gói lại ở đây.
    /// Thêm một chiều hiển thị mới = thêm một field, không phải đổi chữ ký của Bind ở mọi lớp view.
    public struct NoteStyle
    {
        public NoteMood mood;
        public LabelVariant label;
    }
}
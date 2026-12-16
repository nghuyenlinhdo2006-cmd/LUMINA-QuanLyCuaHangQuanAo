using System.Globalization;
using System.Text;

namespace LuminaApp.Common
{
    // Tìm kiếm không phân biệt dấu và hoa/thường: "ao thun" khớp "Áo thun", "den" khớp "Đen".
    public static class VanBan
    {
        public static string KhongDau(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var d = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(d.Length);
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                sb.Append(c == 'đ' ? 'd' : c == 'Đ' ? 'D' : c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        // true nếu văn bản chứa từ khóa (bỏ qua dấu, hoa/thường)
        public static bool Khop(string? vanBan, string? tuKhoa) =>
            KhongDau(vanBan).Contains(KhongDau(tuKhoa).Trim(), StringComparison.Ordinal);
    }
}

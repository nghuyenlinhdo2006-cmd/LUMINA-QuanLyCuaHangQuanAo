using System.Security.Cryptography;

namespace LuminaApp.BLL
{
    // Băm và kiểm tra mật khẩu bằng PBKDF2-SHA256 (không lưu mật khẩu gốc).
    // Định dạng lưu trong cột MatKhau: PBKDF2$<số vòng lặp>$<salt base64>$<hash base64>
    // LƯU Ý: không đổi thuật toán, hằng số hay định dạng chuỗi, nếu không mật khẩu cũ sẽ không đăng nhập được.
    public static class MatKhauHelper
    {
        // Giá trị giữ chỗ trong LuminaData.sql: tài khoản chưa có mật khẩu thật
        public const string MatKhauChuaThietLap = "CHUA_THIET_LAP_DANG_NHAP";

        private const string Prefix = "PBKDF2";   // tiền tố nhận diện định dạng
        private const int SaltSize = 16;          // độ dài salt (byte)
        private const int HashSize = 32;          // độ dài hash (byte)
        private const int Iterations = 210_000;   // số vòng lặp PBKDF2

        // Băm mật khẩu với salt ngẫu nhiên mới.
        // Trả về chuỗi: PBKDF2$<số vòng lặp>$<salt base64>$<hash base64>
        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                matKhau, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            string saltBase64 = Convert.ToBase64String(salt);
            string hashBase64 = Convert.ToBase64String(hash);

            return Prefix + "$" + Iterations + "$" + saltBase64 + "$" + hashBase64;
        }

        // Kiểm tra mật khẩu nhập vào có khớp chuỗi đã lưu không.
        // matKhau: mật khẩu người dùng nhập; giaTriDaLuu: chuỗi lưu trong cột MatKhau.
        // Trả về false nếu chuỗi lưu sai định dạng hoặc mật khẩu không khớp.
        public static bool KiemTra(string matKhau, string giaTriDaLuu)
        {
            // Tách chuỗi lưu thành 4 phần: tiền tố, số vòng lặp, salt, hash
            string[] parts = giaTriDaLuu.Split('$');
            if (parts.Length != 4 || parts[0] != Prefix)
            {
                return false;
            }

            int iterations;
            bool docDuocSoVong = int.TryParse(parts[1], out iterations);
            if (!docDuocSoVong || iterations <= 0)
            {
                return false;
            }

            // Giải mã salt và hash từ base64
            byte[] salt;
            byte[] expected;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            // Băm lại mật khẩu nhập vào với cùng salt và số vòng lặp, rồi so sánh
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(
                matKhau, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

            // So sánh thời gian cố định để tránh lộ thông tin qua thời gian xử lý
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}

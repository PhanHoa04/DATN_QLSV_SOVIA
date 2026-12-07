using System;
using System.Security.Cryptography;
using System.Text;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Băm và kiểm tra mật khẩu bằng PBKDF2 (HMAC-SHA256, salt ngẫu nhiên riêng cho từng tài khoản).
    /// Định dạng lưu trong DB: PBKDF2$&lt;số vòng lặp&gt;$&lt;salt base64&gt;$&lt;hash base64&gt; (khoảng 83 ký tự).
    /// Vẫn chấp nhận hash SHA-256 cũ (64 ký tự hex) để tài khoản cũ đăng nhập được,
    /// và báo cho nơi gọi biết cần nâng cấp hash ngay sau khi đăng nhập thành công.
    /// </summary>
    public static class MatKhauHelper
    {
        private const string TienTo = "PBKDF2";
        private const int SoVongLap = 100000;
        /// <summary>
        /// Số vòng lặp cho mật khẩu tạm tạo hàng loạt (tài khoản sinh viên, mật khẩu ban đầu = mã SV).
        /// Băm 100.000 vòng cho hàng trăm tài khoản cùng lúc sẽ làm request rất chậm; mật khẩu tạm buộc phải đổi
        /// ở lần đăng nhập đầu, và hash được nâng cấp lên <see cref="SoVongLap"/> ngay khi đăng nhập thành công.
        /// </summary>
        private const int SoVongLapTam = 1000;
        private const int DoDaiSalt = 16;   // byte
        private const int DoDaiHash = 32;   // byte

        public static string BamMatKhau(string matKhau)
        {
            return Bam(matKhau, SoVongLap);
        }

        /// <summary>Băm mật khẩu tạm (số vòng lặp thấp) – chỉ dùng khi tạo tài khoản hàng loạt.</summary>
        public static string BamMatKhauTam(string matKhau)
        {
            return Bam(matKhau, SoVongLapTam);
        }

        private static string Bam(string matKhau, int soVongLap)
        {
            if (matKhau == null) throw new ArgumentNullException("matKhau");

            byte[] salt = new byte[DoDaiSalt];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = TinhPbkdf2(matKhau, salt, soVongLap);
            return string.Join("$", TienTo, soVongLap.ToString(), Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        /// <summary>
        /// Kiểm tra mật khẩu. <paramref name="canNangCap"/> = true khi mật khẩu đúng nhưng hash đang ở định dạng cũ
        /// (SHA-256 không salt hoặc số vòng lặp thấp hơn hiện tại) → nơi gọi nên lưu lại bằng <see cref="BamMatKhau"/>.
        /// </summary>
        public static bool KiemTra(string matKhau, string hashDaLuu, out bool canNangCap)
        {
            canNangCap = false;
            if (matKhau == null || string.IsNullOrEmpty(hashDaLuu)) return false;

            if (hashDaLuu.StartsWith(TienTo + "$", StringComparison.Ordinal))
            {
                string[] phan = hashDaLuu.Split('$');
                if (phan.Length != 4) return false;

                int soVong;
                if (!int.TryParse(phan[1], out soVong) || soVong <= 0) return false;

                byte[] salt, hashMongDoi;
                try
                {
                    salt = Convert.FromBase64String(phan[2]);
                    hashMongDoi = Convert.FromBase64String(phan[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                byte[] hashThucTe = TinhPbkdf2(matKhau, salt, soVong, hashMongDoi.Length);
                bool dung = SoSanhThoiGianCoDinh(hashThucTe, hashMongDoi);
                canNangCap = dung && soVong < SoVongLap;
                return dung;
            }

            // Định dạng cũ: SHA-256 không salt, 64 ký tự hex.
            if (hashDaLuu.Length == 64)
            {
                byte[] a = Encoding.ASCII.GetBytes(BamSha256Cu(matKhau));
                byte[] b = Encoding.ASCII.GetBytes(hashDaLuu.ToLowerInvariant());
                bool dung = SoSanhThoiGianCoDinh(a, b);
                canNangCap = dung;
                return dung;
            }

            return false;
        }

        /// <summary>Hàm băm cũ (SHA-256 hex, không salt). Chỉ dùng để kiểm tra các hash cũ còn trong DB.</summary>
        private static string BamSha256Cu(string str)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(str));
                var builder = new StringBuilder(bytes.Length * 2);
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static byte[] TinhPbkdf2(string matKhau, byte[] salt, int soVong, int doDai = DoDaiHash)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(matKhau), salt, soVong, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(doDai);
            }
        }

        private static bool SoSanhThoiGianCoDinh(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int khac = 0;
            for (int i = 0; i < a.Length; i++)
            {
                khac |= a[i] ^ b[i];
            }
            return khac == 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>
    /// Kiểm tra và lưu ảnh đại diện upload lên. Chỉ nhận ảnh JPG/PNG/WEBP thật (kiểm tra đuôi file,
    /// Content-Type và chữ ký đầu file), giới hạn dung lượng, tên file do server tự sinh.
    /// </summary>
    public static class AnhDaiDienHelper
    {
        public const string ThuMucSinhVien = "Students";
        public const string ThuMucGiangVien = "Lecturers";

        private const string ThuMucGoc = "~/Content/Uploads/Avatars/";

        private static readonly Dictionary<string, string[]> _contentTypeTheoDuoi = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { ".jpg", new[] { "image/jpeg", "image/pjpeg" } },
            { ".jpeg", new[] { "image/jpeg", "image/pjpeg" } },
            { ".png", new[] { "image/png", "image/x-png" } },
            { ".webp", new[] { "image/webp" } }
        };

        /// <summary>Trả về thông báo lỗi, hoặc null nếu file hợp lệ.</summary>
        public static string KiemTra(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0) return null;

            if (file.ContentLength > HangSo.KichThuocAnhToiDaKB * 1024)
                return "Ảnh đại diện vượt quá " + (HangSo.KichThuocAnhToiDaKB / 1024) + " MB.";

            string duoi = Path.GetExtension(file.FileName ?? "");
            string[] contentTypes;
            if (string.IsNullOrEmpty(duoi) || !_contentTypeTheoDuoi.TryGetValue(duoi, out contentTypes))
                return "Chỉ chấp nhận ảnh .jpg, .jpeg, .png hoặc .webp.";

            if (!contentTypes.Contains((file.ContentType ?? "").ToLowerInvariant()))
                return "Định dạng ảnh không hợp lệ.";

            if (!DungChuKyAnh(file, duoi))
                return "Nội dung tệp không phải là ảnh hợp lệ.";

            return null;
        }

        /// <summary>
        /// Lưu ảnh (đã gọi <see cref="KiemTra"/> trước đó) vào ~/Content/Uploads/Avatars/{thuMuc}/ và trả về đường dẫn web.
        /// </summary>
        public static string Luu(HttpServerUtilityBase server, HttpPostedFileBase file, string thuMuc, string tienTo)
        {
            string duoi = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (duoi == ".jpeg") duoi = ".jpg";

            string thuMucVatLy = server.MapPath(ThuMucGoc + thuMuc + "/");
            if (!Directory.Exists(thuMucVatLy)) Directory.CreateDirectory(thuMucVatLy);

            string tenFile = tienTo + "_" + Guid.NewGuid().ToString("N") + duoi;
            file.InputStream.Position = 0;
            file.SaveAs(Path.Combine(thuMucVatLy, tenFile));
            return "/Content/Uploads/Avatars/" + thuMuc + "/" + tenFile;
        }

        /// <summary>
        /// Xóa ảnh cũ nếu đó là ảnh do người dùng upload (tên bắt đầu bằng SV_/GV_) và không còn bản ghi nào dùng.
        /// Ảnh mẫu dùng chung (sv_male_1.jpg, GV01.jpg…) không bao giờ bị xóa.
        /// </summary>
        public static void XoaAnhCu(HttpServerUtilityBase server, string duongDan, Func<string, bool> conBanGhiKhacDung)
        {
            try
            {
                if (string.IsNullOrEmpty(duongDan) || !duongDan.StartsWith("/Content/Uploads/Avatars/", StringComparison.OrdinalIgnoreCase)) return;
                if (duongDan.Contains("..")) return;

                string tenFile = Path.GetFileName(duongDan);
                if (!(tenFile.StartsWith("SV_", StringComparison.Ordinal) || tenFile.StartsWith("GV_", StringComparison.Ordinal))) return;
                if (conBanGhiKhacDung != null && conBanGhiKhacDung(duongDan)) return;

                string vatLy = server.MapPath("~" + duongDan);
                if (File.Exists(vatLy)) File.Delete(vatLy);
            }
            catch (Exception ex)
            {
                // Không để lỗi xóa file làm hỏng thao tác chính.
                System.Diagnostics.Trace.TraceWarning("Không xóa được ảnh cũ {0}: {1}", duongDan, ex.Message);
            }
        }

        private static bool DungChuKyAnh(HttpPostedFileBase file, string duoi)
        {
            byte[] dau = new byte[12];
            var stream = file.InputStream;
            long viTriCu = stream.CanSeek ? stream.Position : 0;
            int doc = stream.Read(dau, 0, dau.Length);
            if (stream.CanSeek) stream.Position = viTriCu;
            if (doc < 12) return false;

            switch (duoi.ToLowerInvariant())
            {
                case ".jpg":
                case ".jpeg":
                    return dau[0] == 0xFF && dau[1] == 0xD8 && dau[2] == 0xFF;
                case ".png":
                    return dau[0] == 0x89 && dau[1] == 0x50 && dau[2] == 0x4E && dau[3] == 0x47
                        && dau[4] == 0x0D && dau[5] == 0x0A && dau[6] == 0x1A && dau[7] == 0x0A;
                case ".webp":
                    return dau[0] == 'R' && dau[1] == 'I' && dau[2] == 'F' && dau[3] == 'F'
                        && dau[8] == 'W' && dau[9] == 'E' && dau[10] == 'B' && dau[11] == 'P';
                default:
                    return false;
            }
        }
    }
}

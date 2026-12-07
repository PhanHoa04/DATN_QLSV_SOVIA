using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web;
using OfficeOpenXml;

namespace DATN_StudentMangement.Helpers
{
    /// <summary>Các thao tác Excel dùng chung cho xuất/nhập (EPPlus).</summary>
    public static class ExcelHelper
    {
        public const string ContentTypeXlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        /// <summary>Tạo file Excel 1 sheet: dòng 1 là tiêu đề (in đậm), các dòng sau là dữ liệu.</summary>
        public static byte[] TaoFile(string tenSheet, string[] tieuDe, IEnumerable<object[]> cacDong)
        {
            using (var package = new ExcelPackage())
            {
                var ws = package.Workbook.Worksheets.Add(tenSheet);
                for (int i = 0; i < tieuDe.Length; i++)
                {
                    ws.Cells[1, i + 1].Value = tieuDe[i];
                    ws.Cells[1, i + 1].Style.Font.Bold = true;
                }

                int row = 2;
                foreach (var dong in cacDong)
                {
                    for (int c = 0; c < dong.Length; c++)
                    {
                        ws.Cells[row, c + 1].Value = dong[c];
                    }
                    row++;
                }

                if (ws.Dimension != null) ws.Cells[ws.Dimension.Address].AutoFitColumns();
                return package.GetAsByteArray();
            }
        }

        /// <summary>Kiểm tra file upload (đuôi .xlsx, dung lượng). Trả về thông báo lỗi hoặc null.</summary>
        public static string KiemTraFile(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0) return "Vui lòng chọn tệp Excel.";
            if (!string.Equals(Path.GetExtension(file.FileName ?? ""), ".xlsx", StringComparison.OrdinalIgnoreCase))
                return "Chỉ hỗ trợ tệp Excel định dạng .xlsx.";
            if (file.ContentLength > HangSo.KichThuocExcelToiDaKB * 1024)
                return "Tệp Excel vượt quá " + (HangSo.KichThuocExcelToiDaKB / 1024) + " MB.";
            return null;
        }

        /// <summary>
        /// Mở sheet đầu tiên. Trả về null và thông báo lỗi nếu file hỏng, không có sheet hoặc sheet trống.
        /// Nơi gọi phải Dispose <paramref name="package"/>.
        /// </summary>
        public static ExcelWorksheet MoSheetDau(HttpPostedFileBase file, out ExcelPackage package, out string loi)
        {
            package = null;
            loi = null;
            try
            {
                package = new ExcelPackage(file.InputStream);
                var ws = package.Workbook.Worksheets.Count > 0 ? package.Workbook.Worksheets[0] : null;
                if (ws == null || ws.Dimension == null || ws.Dimension.End.Row < 2)
                {
                    loi = "Tệp Excel trống hoặc không có dòng dữ liệu nào (dòng 1 là tiêu đề).";
                    return null;
                }
                return ws;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceWarning("Không đọc được tệp Excel: {0}", ex.Message);
                loi = "Không đọc được tệp Excel. Hãy kiểm tra tệp có đúng định dạng .xlsx không.";
                return null;
            }
        }

        public static string LayChuoi(ExcelWorksheet ws, int row, int col)
        {
            var text = ws.Cells[row, col].Text;
            return text == null ? "" : text.Trim();
        }

        /// <summary>Ô trống → true và giaTri = null. Ô có số hợp lệ (chấp nhận dấu , hoặc .) → true. Còn lại → false.</summary>
        public static bool DocSoThuc(ExcelWorksheet ws, int row, int col, out double? giaTri)
        {
            giaTri = null;
            object v = ws.Cells[row, col].Value;
            if (v == null) return true;
            if (v is double) { giaTri = (double)v; return true; }
            if (v is int) { giaTri = (int)v; return true; }
            if (v is decimal) { giaTri = (double)(decimal)v; return true; }

            string s = LayChuoi(ws, row, col);
            if (s.Length == 0) return true;
            double d;
            if (double.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out d))
            {
                giaTri = d;
                return true;
            }
            return false;
        }

        /// <summary>Ô trống → true, giaTri = null. Số nguyên hợp lệ → true. Còn lại → false.</summary>
        public static bool DocSoNguyen(ExcelWorksheet ws, int row, int col, out int? giaTri)
        {
            giaTri = null;
            double? d;
            if (!DocSoThuc(ws, row, col, out d)) return false;
            if (!d.HasValue) return true;
            if (Math.Abs(d.Value - Math.Round(d.Value)) > 1e-9 || d.Value > int.MaxValue || d.Value < int.MinValue) return false;
            giaTri = (int)Math.Round(d.Value);
            return true;
        }

        private static readonly string[] _dinhDangNgay = { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy", "d-M-yyyy", "yyyy-MM-dd", "yyyy/MM/dd" };

        /// <summary>
        /// Đọc ngày không phụ thuộc culture của server: nhận ô kiểu ngày của Excel, số serial,
        /// hoặc chuỗi dạng dd/MM/yyyy, yyyy-MM-dd. Ô trống → true, giaTri = null.
        /// </summary>
        public static bool DocNgay(ExcelWorksheet ws, int row, int col, out DateTime? giaTri)
        {
            giaTri = null;
            object v = ws.Cells[row, col].Value;
            if (v == null) return true;
            if (v is DateTime) { giaTri = ((DateTime)v).Date; return true; }
            if (v is double)
            {
                try { giaTri = DateTime.FromOADate((double)v).Date; return true; }
                catch (ArgumentException) { return false; }
            }

            string s = v.ToString().Trim();
            if (s.Length == 0) return true;
            DateTime d;
            if (DateTime.TryParseExact(s, _dinhDangNgay, CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
            {
                giaTri = d.Date;
                return true;
            }
            return false;
        }
    }
}

# BỘ 10 CÂU HỎI VẤN ĐÁP BẢO VỆ ĐỒ ÁN TỐT NGHIỆP
## HỆ THỐNG QUẢN LÝ ĐÀO TẠO & ĐIỂM SINH VIÊN SOVIA
*(Kèm câu trả lời chi tiết, chuẩn kỹ thuật dành cho sinh viên bảo vệ trước Hội đồng)*

---

> [!NOTE]
> **Lời khuyên từ Giảng viên hướng dẫn:** 
> Khi trả lời trước Hội đồng, em cần giữ phong thái tự tin, mắt nhìn thẳng thầy cô, trả lời ngắn gọn vào trọng tâm câu hỏi trước, sau đó dẫn chứng bằng dòng code hoặc bảng dữ liệu cụ thể trong dự án để chứng minh mình là người trực tiếp làm ra sản phẩm.

---

### CÂU HỎI 1 (Về Kiến trúc & Luồng hoạt động):
> **Thầy/Cô hỏi:** *"Em hãy trình bày kiến trúc tổng thể của hệ thống? Khi người dùng gửi một yêu cầu (ví dụ: đăng nhập hoặc bấm lưu điểm), luồng dữ liệu (Request/Response) trong ASP.NET MVC được xử lý tuần tự qua những thành phần nào?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Khẳng định:** "Thưa Thầy/Cô, hệ thống của em được xây dựng theo kiến trúc **Mô hình 3 lớp chuẩn MVC (Model - View - Controller)** kết hợp với ORM **Entity Framework 6** trên nền tảng .NET Framework 4.7.2."
* **Luồng đi của dữ liệu (Request - Response):**
  1. **Bước 1 (Client $\rightarrow$ Routing):** Khi người dùng thao tác trên trình duyệt (ví dụ: bấm nút Lưu điểm), một HTTP POST Request được gửi đến web server. Hệ thống định tuyến (`RouteConfig.cs`) sẽ phân tích URL (ví dụ: `/LopHP/CapNhatDiem`) để xác định đúng Controller (`LopHPController`) và Action (`CapNhatDiem`).
  2. **Bước 2 (Controller xử lý nghiệp vụ):** Controller tiếp nhận các tham số gửi lên. Tại đây, Controller thực hiện kiểm tra quyền người dùng (`Session["Quyen"]`), xác thực Token chống CSRF (`[ValidateAntiForgeryToken]`), và tính toán lại điểm tổng kết theo trọng số.
  3. **Bước 3 (Model & Database):** Controller gọi DbContext (`QuanLiSinhVien_SOVIAEntities`) để truy vấn và cập nhật dữ liệu xuống bảng `ChiTietLopHP` trong SQL Server thông qua lệnh `db.SaveChanges()`.
  4. **Bước 4 (View phản hồi):** Sau khi lưu thành công, Controller sử dụng `TempData["ThongBao"]` để lưu thông điệp phản hồi và chuyển hướng (`RedirectToAction`) về View `DanhSachSinhVien`. Trình duyệt nhận mã HTML phản hồi và hiển thị thông báo thành công cho người dùng.

---

### CÂU HỎI 2 (Về Thiết kế CSDL & Khóa ngoại):
> **Thầy/Cô hỏi:** *"Trong CSDL của em, bảng `ChiTietLopHP` đóng vai trò gì? Khóa chính của bảng này là gì? Mối quan hệ giữa 3 bảng `LopHP` - `Sinhvien` - `ChiTietLopHP` là quan hệ gì?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Bản chất quan hệ:** "Thưa Thầy/Cô, trong bài toán đào tạo tín chỉ, một Lớp học phần có nhiều Sinh viên tham gia, và một Sinh viên cũng có thể đăng ký nhiều Lớp học phần khác nhau. Đây là **mối quan hệ Nhiều - Nhiều (N - N)** giữa thực thể `LopHP` và `Sinhvien`."
* **Vai trò bảng trung gian:** "Để chuẩn hóa dữ liệu theo dạng chuẩn 3NF và phá vỡ quan hệ N-N, em đã thiết kế bảng trung gian là **`ChiTietLopHP`**."
* **Thiết kế Khóa chính:** 
  - Khóa chính của bảng `ChiTietLopHP` là **Khóa chính phức hợp (Composite Primary Key)** gồm 2 trường: `(MaLHP, MaSV)`.
  - Thiết kế này mang lại lợi ích kỹ thuật tối quan trọng: **Đảm bảo ở mức ràng buộc CSDL (Database Constraint) không bao giờ có chuyện một sinh viên bị thêm trùng lặp 2 lần vào cùng 1 lớp học phần**.
  - Đồng thời, `MaLHP` là khóa ngoại trỏ tới `LopHP(MaLHP)` có thiết lập `ON DELETE CASCADE` (khi xóa lớp học phần thì toàn bộ điểm chi tiết của lớp đó tự động được thu hồi sạch sẽ để tránh dữ liệu rác), và `MaSV` là khóa ngoại trỏ tới `Sinhvien(MaSV)`.

---

### CÂU HỎI 3 (Về Thuật toán Chống trùng lịch):
> **Thầy/Cô hỏi:** *"Khi xếp lịch lớp học phần hoặc thêm sinh viên vào lớp, hệ thống xử lý bài toán chống trùng lịch dạy của Giảng viên và trùng lịch học của Sinh viên như thế nào?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Chống trùng lịch Giảng viên:** 
  - "Trong hàm `LuuThongTin` của `LopHPController`, trước khi lưu lớp học phần mới, em chạy một truy vấn kiểm tra xung đột:
    $$\text{MaGV} = \text{model.MaGV} \ \wedge \ \text{NamHoc} \ \wedge \ \text{HocKi} \ \wedge \ \text{Thu} \ \wedge \ \text{Buoi} \ \wedge \ \text{TrangThai} \neq \text{'Đã khóa'}$$
  - Nếu tìm thấy bản ghi thỏa mãn, hệ thống lập tức hủy thao tác lưu và thông báo lỗi: *'Giảng viên đã có lịch dạy lớp khác vào Thứ... Buổi... Không thể xếp trùng'*, ngăn chặn hoàn toàn việc một giảng viên phải dạy 2 lớp cùng một lúc."
* **Chống trùng lịch Sinh viên:**
  - "Khi thêm sinh viên vào lớp (`ThemSinhVienVaoLop`), hệ thống kiểm tra xem sinh viên đó đã có lớp học nào khác trong cùng Năm học, cùng Học kỳ, cùng Thứ và cùng Buổi (Sáng/Chiều) hay chưa. Nếu trùng, hệ thống sẽ bỏ qua sinh viên đó và báo cáo số lượng sinh viên bị xung đột lịch học."

---

### CÂU HỎI 4 (Về Cơ chế Đào tạo & Tính điểm Tín chỉ):
> **Thầy/Cô hỏi:** *"Hệ thống của em tính điểm tổng kết như thế nào? Tại sao em không gán cứng trọng số điểm là 20% - 20% - 60% cho toàn bộ các môn?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Lý do thiết kế linh hoạt:** "Thưa Thầy/Cô, trong thực tế đào tạo đại học, mỗi môn học có tính chất khác nhau: môn lý thuyết thuần túy thường có tỷ lệ thi 70%, nhưng môn thực hành / đồ án / bài tập lớn có thể có tỷ lệ thi 50% hoặc đánh giá quá trình 50%. Do đó, em đã thiết kế bảng `Monhoc` có 3 trường cấu hình động: `TyLeTX1`, `TyLeTX2`, `TyLeThi`."
* **Công thức tính điểm tổng kết:**
  $$\text{DiemTongKet} = \left(\text{TX1} \times \frac{\text{TyLeTX1}}{100}\right) + \left(\text{TX2} \times \frac{\text{TyLeTX2}}{100}\right) + \left(\text{Thi} \times \frac{\text{TyLeThi}}{100}\right)$$
  *(Kết quả được làm tròn chính xác đến 2 chữ số thập phân).*
* **Quy đổi điểm chữ:** Hệ thống tự động quy đổi theo thang điểm 4 chuẩn của Bộ GD&ĐT:
  - $\ge 8.5 \rightarrow \mathbf{A}$
  - $8.0 - 8.4 \rightarrow \mathbf{B^+}$
  - $7.0 - 7.9 \rightarrow \mathbf{B}$
  - $6.5 - 6.9 \rightarrow \mathbf{C^+}$
  - $5.5 - 6.4 \rightarrow \mathbf{C}$
  - $5.0 - 5.4 \rightarrow \mathbf{D^+}$
  - $4.0 - 4.9 \rightarrow \mathbf{D}$
  - $< 4.0 \rightarrow \mathbf{F}$ (Không đạt, phải đăng ký học lại).

---

### CÂU HỎI 5 (Về Phân quyền & Kiểm soát truy cập):
> **Thầy/Cô hỏi:** *"Làm sao em đảm bảo được một Giảng viên khi đăng nhập vào hệ thống thì chỉ có thể xem và nhập điểm cho lớp của mình, mà không thể xem trộm hoặc sửa điểm của giảng viên khác?"*

#### ✅ Gợi ý trả lời xuất sắc:
* "Thưa Thầy/Cô, em kiểm soát bảo mật chặt chẽ ở **2 tầng**: Tầng Giao diện (UI) và Tầng Controller (Backend):"
  1. **Tầng Giao diện (Menu & View):** Khi giảng viên đăng nhập, menu bên trái chỉ hiển thị duy nhất mục *Lớp học phần* (ẩn các mục Quản lý Giảng viên, Sinh viên, Môn học, Dashboard).
  2. **Tầng Controller (Bảo mật cốt lõi):**
     - Tại action `Index`: Hệ thống chỉ lọc `query = query.Where(l => l.MaGV == Session["MaGV"])`, giảng viên chỉ thấy danh sách lớp của chính mình.
     - Tại action `DanhSachSinhVien` và `CapNhatDiem`: Em luôn đặt một lớp phòng vệ (Guard Clause):
       ```csharp
       if (Session["Quyen"].ToString() == "GiangVien" && lhp.MaGV != Session["MaGV"].ToString())
       {
           return new HttpStatusCodeResult(403, "Bạn không có quyền truy cập lớp này.");
       }
       ```
     - Ngay cả khi một giảng viên cố tình thay đổi `MaLHP` trên thanh địa chỉ URL của trình duyệt, Controller vẫn sẽ chặn lại và trả về lỗi HTTP 403 Forbidden.

---

### CÂU HỎI 6 (Về Bảo mật Mật khẩu & Phòng chống Tấn công):
> **Thầy/Cô hỏi:** *"Mật khẩu trong hệ thống của em được lưu trữ như thế nào? Em có biện pháp gì để phòng chống SQL Injection và tấn công CSRF?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Mã hóa Mật khẩu:** "Mật khẩu của người dùng không bao giờ lưu dưới dạng văn bản thô (Plain Text). Em sử dụng thuật toán băm mật mã học một chiều **SHA-256** tại hàm `GetSHA256()` trong `HeThongController`. Khi người dùng đăng nhập, mật khẩu nhập vào sẽ được băm thành chuỗi hex 64 ký tự rồi so khớp với giá trị đã băm trong CSDL."
* **Chống SQL Injection:** "Toàn bộ việc truy vấn và thao tác dữ liệu trong dự án được thực hiện thông qua **Entity Framework 6 (LINQ to Entities)**. Entity Framework tự động sử dụng truy vấn có tham số hóa (Parameterized Queries), giúp triệt tiêu hoàn toàn nguy cơ kẻ tấn công chèn các chuỗi SQL độc hại."
* **Chống tấn công CSRF (Cross-Site Request Forgery):** "Ở các form thực hiện thay đổi dữ liệu (Đăng nhập, Lưu môn học, Đổi mật khẩu, Nhập điểm), em đặt `@Html.AntiForgeryToken()` ở View và gắn cờ `[ValidateAntiForgeryToken]` ở Controller để ngăn chặn các trang web giả mạo gửi yêu cầu trái phép nhân danh người dùng."

---

### CÂU HỎI 7 (Về Xử lý File Excel Hàng loạt):
> **Thầy/Cô hỏi:** *"Khi thực hiện Import bảng điểm hoặc danh sách sinh viên từ file Excel, thư viện em dùng là gì? Nếu trong file Excel có ô điểm để trống hoặc nhập sai định dạng thì hệ thống xử lý thế nào?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Thư viện sử dụng:** "Em sử dụng thư viện **EPPlus 8.5.3**, đây là thư viện chuẩn công nghiệp cho .NET để xử lý file định dạng OpenXML (`.xlsx`) với hiệu năng cao mà không yêu cầu máy chủ cài đặt Microsoft Office."
* **Cơ chế xử lý lỗi ngoại lệ khi đọc file:**
  - Em duyệt qua từng dòng bằng vòng lặp và dùng hàm an toàn `double.TryParse(..., NumberStyles.Any, CultureInfo.InvariantCulture, out double diem)`.
  - Nếu một ô điểm bị để trống hoặc người dùng vô tình gõ chữ (ví dụ: gõ nhầm chữ 'A' vào ô điểm), `TryParse` sẽ trả về `false` và hệ thống sẽ tự động gán giá trị mặc định là 0 hoặc giữ nguyên điểm cũ thay vì làm sập ứng dụng (`NullReferenceException`).
  - Điểm sau khi đọc được kiểm tra hợp lệ trong khoảng $[0.0, 10.0]$ trước khi đưa vào tính toán tổng kết.
  - Sau khi hoàn thành, hệ thống hiển thị thông báo tổng kết: *'Cập nhật thành công X sinh viên, bỏ qua Y sinh viên lỗi'* để người dùng nắm rõ.

---

### CÂU HỎI 8 (Về Xử lý Xung đột Số thập phân Văn hóa):
> **Thầy/Cô hỏi:** *"Trong quá trình làm bài toán điểm số trên ASP.NET MVC, em có gặp vấn đề xung đột giữa dấu phẩy (,) và dấu chấm (.) của số thực không? Em đã giải quyết vấn đề đó như thế nào?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Bản chất vấn đề:** "Dạ có ạ! Đây là một bài toán thực tế rất kinh điển. Khi ứng dụng chạy trên Windows tiếng Việt, định dạng văn hóa mặc định (`vi-VN`) sẽ quy ước số thập phân dùng dấu phẩy (ví dụ: `8,5`). Tuy nhiên, thẻ HTML5 chuẩn `<input type="number" step="0.1">` trên trình duyệt Chrome/Edge lại bắt buộc định dạng số theo chuẩn quốc tế dấu chấm (`8.5`). Kết quả là trình duyệt không nhận diện được giá trị, làm ô nhập điểm bị trắng tinh (blank)."
* **Giải pháp kỹ thuật triệt để:**
  - "Để giải quyết dứt điểm, em đã chuẩn hóa dữ liệu khi render ra View bằng cách chỉ định rõ ràng `CultureInfo.InvariantCulture`:
    ```csharp
    item.DiemTX1.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)
    ```
  - Đồng thời cấu hình `Web.config` sử dụng chuẩn `en-US` hoặc invariant cho việc parsing số thực, giúp hệ thống hoạt động đồng nhất, mượt mà trên mọi máy tính và mọi trình duyệt."

---

### CÂU HỎI 9 (Về Tối ưu Trải nghiệm và Quản lý Avatar):
> **Thầy/Cô hỏi:** *"Hệ thống của em quản lý ảnh đại diện (Avatar) của giảng viên và sinh viên như thế nào? Nếu file ảnh bị mất hoặc đường dẫn ảnh bị lỗi thì giao diện có bị vỡ icon không?"*

#### ✅ Gợi ý trả lời xuất sắc:
* **Lưu trữ vật lý:** "Thưa Thầy/Cô, CSDL chỉ lưu đường dẫn tương đối dạng chuỗi (`/Content/Uploads/Avatars/...`), còn toàn bộ file ảnh được lưu trữ trực tiếp trong thư mục dự án trên máy chủ. Em phân loại thành 2 thư mục riêng biệt: `Lecturers/` (chứa 20 ảnh chân dung người lớn, trung niên lịch sự) và `Students/` (chứa 130 ảnh sinh viên trẻ trung, năng động)."
* **Cơ chế chống vỡ ảnh (Resilience):**
  - "Để đảm bảo giao diện luôn luôn hoàn mỹ, ở cả 2 trang danh sách em đều thiết lập cơ chế kiểm tra 2 lớp:
    1. Kiểm tra biến rỗng ở mã nguồn Razor C#: `string.IsNullOrEmpty(item.AnhDaiDien) ? Url.Content("~/Content/Images/default-avatar.png") : ...`
    2. Kiểm tra lỗi tải ảnh phía trình duyệt bằng thuộc tính JavaScript:
       ```html
       onerror="this.onerror=null;this.src='@Url.Content("~/Content/Images/default-avatar.png")';"
       ```
  - Nhờ vậy, ngay cả khi file ảnh trên ổ đĩa bị ai đó vô tình xóa mất, trình duyệt vẫn tự động nạp ảnh mặc định dự phòng mà không bao giờ hiển thị icon ảnh vỡ khó coi."

---

### CÂU HỎI 10 (Về Hướng phát triển Tương lai & Mở rộng):
> **Thầy/Cô hỏi:** *"Nếu sau này nhà trường mở rộng lên quy mô 50.000 sinh viên và muốn xây dựng thêm ứng dụng di động (Mobile App) cho sinh viên tự tra cứu điểm và đăng ký môn học, hệ thống hiện tại của em cần nâng cấp những gì?"*

#### ✅ Gợi ý trả lời xuất sắc:
* "Thưa Thầy/Cô, để nâng cấp hệ thống đáp ứng quy mô lớn và hỗ trợ đa nền tảng, em sẽ định hướng thực hiện 3 cải tiến chiến lược:"
  1. **Xây dựng Tầng RESTful API:** Tách tầng giao diện và chuyển đổi các Controller nghiệp vụ thành **ASP.NET Web API (hoặc .NET 8 Web API)** trả về định dạng JSON, cho phép cả Web Frontend (React/Vue) và Mobile App (Flutter/React Native) cùng dùng chung một backend.
  2. **Chuyển đổi Cơ chế Xác thực:** Thay thế `Session-state` bằng **JWT (JSON Web Token)** kết hợp Refresh Token để quản lý phiên làm việc Stateless, giúp hệ thống dễ dàng mở rộng theo chiều ngang (Scale out qua nhiều server cân bằng tải).
  3. **Tối ưu hóa CSDL & Caching:** Áp dụng kỹ thuật phân trang từ phía máy chủ (**Server-side Pagination**) trên SQL Server thông qua cú pháp `OFFSET ... FETCH NEXT`, đồng thời tích hợp bộ nhớ đệm **Redis Cache** cho các danh mục ít thay đổi (như danh sách môn học, chương trình khung đào tạo) để giảm tải tối đa cho CSDL chính.

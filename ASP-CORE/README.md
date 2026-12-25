# Bài tập cá nhân ASP.NET Core MVC (.NET 10) – Trần Ngọc Vân Nghi 87242020355

- **Họ và tên:** Trần Ngọc Vân Nghi
- **MSSV:** 87242020355
- **Lớp học phần:** 26C3INF50902701 – Phát triển ứng dụng Thương mại điện tử (UEH)
- **Tên dự án:** `87242020355_TranNgocVanNghi`
- **Link Website Public (Somee.com):** http://vannghicine.somee.com
- **Link GitHub Repository:** https://github.com/nghitran2801/PTUDTMDT_VanNghi/tree/main/ASP-CORE

---

## 1. Mục tiêu
Xây dựng hoàn chỉnh ứng dụng Web Thương mại điện tử (**Trần Ngọc Vân Nghi 87242020355** – Cửa hàng Đĩa Phim 4K Blu-ray & Bản quyền Số) bằng **ASP.NET Core MVC (.NET 10)**, kết nối cơ sở dữ liệu **Microsoft SQL Server**, tích hợp **ASP.NET Core Identity**, **Validation tùy chỉnh**, **Upload hình ảnh**, **Giỏ hàng bằng Session**, **Thanh toán lưu hóa đơn** và **Gửi email xác nhận đơn hàng qua Gmail SMTP**, sẵn sàng triển khai (publish) lên hosting **Somee.com**.

---

## 2. Công nghệ sử dụng
- **Framework:** ASP.NET Core MVC trên `.NET 10` (`net10.0`)
- **ORM & CSDL:** Entity Framework Core `10.0.*`, Microsoft SQL Server (LocalDB / Somee MS SQL)
- **Xác thực người dùng:** ASP.NET Core Identity (`Individual Accounts`)
- **Frontend:** Razor Views, Bootstrap 5, jQuery Validation
- **Session & Serialization:** ASP.NET Core Session + `Microsoft.AspNetCore.Mvc.NewtonsoftJson` (`ReferenceLoopHandling.Ignore`)
- **Email:** `System.Net.Mail.SmtpClient` (`smtp.gmail.com:587`, `EnableSsl = true`, UTF-8, HTML)

---

## 3. Chức năng chính
1. **Đăng ký / Đăng nhập / Quản lý tài khoản** bằng ASP.NET Core Identity (`dbo.AspNetUsers`).
2. **Quản lý Thể loại (`Genres`) & Sản phẩm (`Movies`)**: đầy đủ CRUD, tìm kiếm và lọc theo thể loại.
3. **Custom Validation**:
   - `CheckDateGreaterThanTodayAttribute`: kiểm tra ngày phát hành lớn hơn hoặc bằng ngày hiện tại (`DateTime.UtcNow`).
   - `GenreAttribute`: kiểm tra an toàn bằng `int.TryParse` và đối chiếu tồn tại `GenreID` trong bảng `Genres`.
4. **Upload hình ảnh sản phẩm**: lưu file vào `wwwroot/images` bằng tên `Guid`, kiểm tra định dạng hợp lệ (`.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`), tự động dùng ảnh mặc định `/images/no-image.jpg` khi chưa tải ảnh và giữ nguyên ảnh cũ khi chỉnh sửa nếu không chọn ảnh mới.
5. **Giao diện lưới sản phẩm Bootstrap**: hiển thị ảnh bìa, thể loại, đánh giá sao, giá bán và nút **Mua**.
6. **Giỏ hàng bằng Session**: thêm/xóa sản phẩm, tự động tính lại `TongTien`, hiển thị tóm tắt số lượng & tổng tiền (`Summary.cshtml`) luôn hiện trên thanh điều hướng.
7. **Thanh toán (`Checkout`) & Gửi Email xác nhận**: kiểm tra giỏ rỗng, lưu `HoaDon`, `ChiTietHoaDon`, `ShippingDetail` vào SQL Server trước, gửi email HTML (có `WebUtility.HtmlEncode`) và xóa Session `"HoaDon"` sau khi hoàn tất.
8. **Dữ liệu cửa hàng mặc định:** tự động khởi tạo 4 thể loại (*Chính kịch*, *Phiêu lưu*, *Khoa học viễn tưởng*, *Hoạt hình & Gia đình*) và 9 sản phẩm kèm 9 poster điện ảnh riêng (giá >= 5.000 VNĐ, ngày phát hành tương lai 2027) thông qua `DbInitializer`.

---

## 4. Cấu trúc thư mục nộp bài (`ASP-CORE/`)
```text
ASP-CORE/
├── README.md
├── .gitignore
├── Report/
│   ├── BaiTap_CaNhan_ASP_CORE_LMS.docx   # Báo cáo cá nhân nộp LMS
│   └── images/                            # Ảnh chụp màn hình minh chứng
└── SourceCode/
    └── 87242020355_TranNgocVanNghi/
        ├── Controllers/
        │   ├── GenresController.cs
        │   ├── HomeController.cs
        │   └── MoviesController.cs
        ├── Data/
        │   ├── ApplicationDbContext.cs
        │   ├── DbInitializer.cs
        │   └── Migrations/                # InitialCreate, Movie, HoaDon, Shipping
        ├── Extension/
        │   ├── EmailServiceNew.cs
        │   └── SessionExtensions.cs
        ├── Models/
        │   ├── ChiTietHoaDon.cs
        │   ├── Genre.cs
        │   ├── HoaDon.cs
        │   ├── Movie.cs
        │   └── ShippingDetail.cs
        ├── Validation/
        │   ├── CheckDateGreaterThanTodayAttribute.cs
        │   └── GenreAttribute.cs
        ├── Views/
        │   ├── Genres/
        │   ├── Movies/                    # Index, Create, Edit, Details, Delete, AddToCart, Summary, Checkout, CheckoutCompleted
        │   └── Shared/                    # _Layout.cshtml, _LoginPartial.cshtml
        ├── wwwroot/images/                # no-image.jpg + ảnh sản phẩm
        ├── Program.cs
        ├── appsettings.json
        └── appsettings.example.json       # File cấu hình mẫu đã ẩn mật khẩu
```

---

## 5. Cấu hình CSDL & Email

Sao chép hoặc đối chiếu từ `appsettings.example.json` sang `appsettings.json`:

### 5.1. Chuỗi kết nối SQL Server
- **Chạy local (SQL Server LocalDB):**
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=87242020355_TranNgocVanNghi;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
  ```
- **Triển khai Somee.com MS SQL** (bắt buộc thêm `;TrustServerCertificate=True` ở cuối):
  ```json
  "ConnectionStrings": {
    "DefaultConnection": "workstation id=<DB_NAME>.mssql.somee.com;packet size=4096;user id=<SQL_USER>;pwd=<SQL_PASS>;data source=<DB_NAME>.mssql.somee.com;persist security info=False;initial catalog=<DB_NAME>;TrustServerCertificate=True"
  }
  ```

### 5.2. Cấu hình Gmail SMTP (App Password 16 ký tự)
1. Bật **Xác minh 2 bước (2-Step Verification)** tại [myaccount.google.com/security](https://myaccount.google.com/security).
2. Vào mục **App passwords (Mật khẩu ứng dụng)**, tạo mật khẩu mới cho ứng dụng tên `ASP.NET Core Store` để nhận mã **16 ký tự**.
3. Điền vào `appsettings.json` (không commit mật khẩu thật lên GitHub):
   ```json
   "Email": {
     "Address": "your-gmail@gmail.com",
     "AppPassword": "xxxx xxxx xxxx xxxx"
   }
   ```

---

## 6. Hướng dẫn chạy Local
Mở PowerShell tại thư mục dự án `ASP-CORE/SourceCode/87242020355_TranNgocVanNghi`:

```powershell
# 1. Tin cậy chứng chỉ HTTPS local (chạy lần đầu)
dotnet dev-certs https --trust

# 2. Cập nhật CSDL từ các migration đã tạo (InitialCreate, Movie, HoaDon, Shipping)
dotnet ef database update

# 3. Chạy ứng dụng
dotnet run --launch-profile https
```

---

## 7. Hướng dẫn Publish & Triển khai lên Somee.com
1. Đảm bảo `appsettings.json` đã trỏ `DefaultConnection` sang CSDL MS SQL trên Somee (có `;TrustServerCertificate=True`) và đã chạy `dotnet ef database update`.
2. Chạy lệnh publish bản Release:
   ```powershell
   dotnet publish -c Release -o ./publish
   ```
3. Mở thư mục `./publish`, chọn **toàn bộ file & thư mục bên trong** (đảm bảo file `web.config` nằm ở thư mục gốc của file nén, không nén bọc thêm một thư mục `publish/` bên ngoài) và nén thành `publish.zip`.
4. Đăng nhập **Somee.com** -> **Websites** -> chọn website -> **File Manager**:
   - Xóa file mặc định `default.asp`.
   - Bấm **Upload** để tải `publish.zip` lên và chọn **Unzip** ngay tại thư mục gốc website.
5. Truy cập tên miền Somee để kiểm tra toàn bộ chức năng.

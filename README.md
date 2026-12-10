# TỐC HÀNH EXPRESS — Hệ thống Quản lý Giao hàng (WinForms · .NET 8 · SQL Server)

Mô hình 3 lớp, gồm 4 project:

| Project | Vai trò |
|---|---|
| DeliveryManagement.DTO | Enum, model, filter, report |
| DeliveryManagement.DAL | Kết nối CSDL + repository (ADO.NET, truy vấn tham số hóa) |
| DeliveryManagement.BLL | Nghiệp vụ, validate, phân quyền (RBAC), luồng trạng thái, tính phí, đăng ký, tìm bưu cục |
| DeliveryManagement.GUI | Giao diện WinForms (file chạy: TocHanhExpress.exe) |

## Cách chạy
1. Mở SSMS, chạy file **TocHanhExpress.sql** (tự xóa và tạo lại bảng trong CSDL `DeliveryManagementDB`, kèm dữ liệu mẫu).
2. Mở **TocHanhExpress.sln** bằng Visual Studio 2022 (workload ".NET desktop development"), đợi NuGet restore xong.
3. Sửa chuỗi kết nối trong `DeliveryManagement.GUI/appsettings.json` cho đúng tên SQL Server của bạn, ví dụ:
   - `Server=localhost;Database=DeliveryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;`
   - `Server=.\\SQLEXPRESS;Database=DeliveryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;`
   - `Server=(local)\\MSSQLSERVER01;Database=DeliveryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;`
   (trong file JSON phải viết hai dấu gạch chéo `\\`)
4. Chuột phải `DeliveryManagement.GUI` → **Set as Startup Project** → nhấn **F5**.

## Tài khoản mẫu
| Tài khoản | Mật khẩu | Vai trò | Vào giao diện |
|---|---|---|---|
| admin | Admin@123 | Admin | Quản trị (sidebar) |
| dieuphoi1 | Dieuphoi@123 | Điều phối viên | Quản trị (sidebar) |
| tx01, tx02, tx03 | Taixe@123 | Tài xế | Quản trị (sidebar, chỉ thấy đơn của mình) |
| khach01, khach02 | Khach@123 | Khách hàng | Cổng khách hàng |

Hoặc bấm tab **Đăng ký** ở màn hình đầu để tự tạo tài khoản khách hàng mới.

## Giao diện khách hàng (mới)
- **Đăng ký / Đăng nhập** cùng một cửa sổ, đồng bộ giao diện; đăng ký xong được đăng nhập luôn.
- **Trang chủ**: tổng quan đơn hàng, đơn gần đây, tra cứu nhanh mã vận đơn.
- **Đơn hàng của tôi**: danh sách đơn của chính mình, lọc theo mã / trạng thái / ngày, xem chi tiết với thanh tiến trình, tự hủy đơn khi còn "Chờ xác nhận".
- **Tìm bưu cục**: chọn tỉnh + quận/huyện để xem các bưu cục gần nhất (khoảng cách, đang mở/đóng cửa, sơ đồ, mở Google Maps / chỉ đường). Nhân viên cũng dùng được.
- **Hồ sơ của tôi**: sửa thông tin cá nhân, đổi mật khẩu.

## Lưu ý
- Danh sách bưu cục, địa chỉ và số điện thoại trong file SQL là **dữ liệu mẫu minh họa**, không phải địa điểm thật. Thêm bưu cục thật bằng cách INSERT vào bảng `PostOffices` (tọa độ lấy từ Google Maps).
- Khoảng cách là đường chim bay tính từ trung tâm quận/huyện đã chọn; sơ đồ trong ứng dụng là sơ đồ minh họa, không phải bản đồ đường phố.
- Đăng ký chưa xác minh số điện thoại bằng OTP. Vì vậy số điện thoại đã có hồ sơ khách hàng do bưu cục tạo sẽ không được tự liên kết với tài khoản mới.
- Log lỗi: `%LocalAppData%\TocHanhExpress\logs`.

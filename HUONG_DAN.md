# QUẢN LÝ NGÂN HÀNG (SQL Server + ADO.NET) — Phần khung

Ứng dụng C# Windows Forms trên .NET Framework 4.8, gồm đăng nhập, đăng ký, màn hình chính và các màn hình quản lý khách hàng, tài khoản ngân hàng. Các nghiệp vụ ngân hàng khác có thể bổ sung sau (xem mục 4). Dữ liệu tài khoản lưu trong
SQL Server (CSDL `QL_NganHang`) và truy cập bằng ADO.NET.

## 1. Chuẩn bị và chạy

1. Mở **SQL Server Management Studio (SSMS)**, mở `Database/QL_NganHang.sql` và chạy
   (F5). Script tạo CSDL nếu chưa có, bổ sung bảng/thủ tục còn thiếu và giữ nguyên dữ liệu hiện có.
2. Mở `QuanLyNganHang.sln` bằng **Visual Studio 2022** (workload *.NET desktop
   development* + *.NET Framework 4.8 targeting pack*).
3. Kiểm tra chuỗi kết nối `QLConn` trong `QuanLyNganHang/App.config`. Mặc định trỏ tới
   `(localdb)\MSSQLLocalDB` dùng Windows Authentication. Nếu dùng SQL Server khác,
   sửa `Data Source` cho đúng tên instance trong máy.
4. Nhấn **F5**. Nếu kết nối CSDL lỗi, chương trình báo lý do và thoát.
5. Đăng nhập bằng tài khoản mẫu bên dưới.

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | admin123 | Admin |
| nhanvien | nhanvien123 | NhanVien |

Mật khẩu **không lưu dạng rõ**: CSDL chỉ lưu cột `PasswordHash` (SHA-256, 64 ký tự
hex in hoa). Khi đăng nhập, mật khẩu nhập vào được băm rồi so với CSDL bằng câu
lệnh tham số hóa.

## 2. Kiến trúc mã nguồn

| Tầng | Tệp | Vai trò |
|---|---|---|
| Entities | `Entities/TaiKhoan.cs`, `Enums.cs` | Lớp thực thể + `FromRow(DataRow)`, enum `VaiTro` |
| Helpers | `Helpers/MatKhauHelper.cs` | Băm SHA-256 khớp `HASHBYTES('SHA2_256', ..., 2)` |
| Helpers | `Helpers/Validator.cs` | Chuẩn hóa tên, kiểm tra username/mật khẩu/email |
| DAL | `DAL/DatabaseHelper.cs` | `GetConnection`, `ExecuteNonQuery/Scalar`, `GetDataTable`, dịch `SqlException` sang tiếng Việt |
| DAL | `DAL/TaiKhoanDAL.cs`, `QLKH&TKNH/DAL/TKNH.cs` | Truy vấn dữ liệu bằng tham số hoặc stored procedure |
| Forms | `Forms/frmDangNhap.cs`, `frmDangKy.cs`, `frmMain.cs`, `Ui.cs` | Giao diện đăng nhập, đăng ký, màn hình chính |

Chuỗi kết nối nằm trong `App.config` (không viết cứng trong mã). Mọi
`SqlConnection`, `SqlCommand`, `SqlDataAdapter` đặt trong khối `using`.

## 3. Chức năng hiện có

- **CSDL:** `Database/QL_NganHang.sql` tạo/cập nhật bảng và các stored procedure tài khoản ngân hàng; script không xóa CSDL. Bảng `TaiKhoan` có ràng buộc đặt tên rõ
  (`PK_TaiKhoan`, `UQ_TaiKhoan_Username`, `CK_TaiKhoan_Email`, …) và dữ liệu mẫu đăng nhập.
- **ADO.NET:** `App.config` (QLConn, Windows Auth) + tầng DAL tham số hóa.
- **Đăng nhập:** tham số hóa, khóa 30 giây sau 3 lần sai.
- **Đăng ký:** tự sinh mã `TKxxx`, kiểm tra trùng username/email, vai trò luôn `NhanVien`.
- **Quản lý khách hàng và tài khoản ngân hàng:** danh sách, thêm/sửa, khóa/mở khóa; danh sách tự tải khi mở màn hình.
- **Quản trị tài khoản người dùng:** Admin thêm/sửa/xóa tài khoản Admin/Nhân viên và đặt lại mật khẩu; không cho xóa Admin cuối cùng hoặc tự xóa tài khoản đang đăng nhập.
- **Đổi mật khẩu:** mọi vai trò đổi mật khẩu sau khi xác nhận mật khẩu hiện tại; mật khẩu mới tiếp tục được lưu dưới dạng SHA-256.
- **Báo cáo hệ thống:** tổng số khách hàng, số tài khoản, tổng số dư và số lượng/số dư theo loại tài khoản.
- **Sao kê:** lọc giao dịch theo tài khoản, khoảng ngày và dòng tiền vào/ra; khách hàng chỉ xem được tài khoản thuộc về mình.
- **Màn hình chính (MDI):** MenuStrip (Hệ thống, Cửa sổ, Trợ giúp), StatusStrip
  (người dùng, tên CSDL, đồng hồ). Sẵn sàng mở các form nghiệp vụ dạng MDI child.

## 4. Gợi ý các chức năng cần bổ sung

Các nghiệp vụ ngân hàng nên phát triển tiếp (gắn vào MenuStrip của `frmMain` dưới dạng
form MDI child, mỗi nhóm thêm bảng CSDL + lớp DAL tương ứng):

**Danh mục**
- Quản lý **khách hàng** (đã có màn hình cơ bản; có thể bổ sung lọc, phân trang, lịch sử).
- Quản lý **nhân viên** và **chi nhánh / phòng giao dịch**.
- Danh mục **loại tài khoản / sản phẩm** (thanh toán, tiết kiệm, vay).

**Nghiệp vụ**
- **Mở / đóng tài khoản ngân hàng** cho khách hàng (số tài khoản, số dư, trạng thái).
- **Gửi tiền / rút tiền** tại quầy (cập nhật số dư trong `SqlTransaction`).
- **Chuyển khoản** nội bộ (ghi nợ – ghi có trong cùng một giao dịch, đảm bảo ACID).
- **Sổ tiết kiệm** (kỳ hạn, lãi suất, tính lãi, tất toán).
- **Khoản vay** (giải ngân, lịch trả nợ, tính lãi quá hạn).
- **Lịch sử giao dịch** theo tài khoản / khách hàng, có lọc theo ngày.

**Báo cáo & tiện ích**
- Báo cáo **số dư**, **doanh số huy động / cho vay** theo chi nhánh, theo ngày.
- **Sao kê** tài khoản (xuất ra lưới / in / PDF).
- **Phân quyền** chi tiết theo vai trò (Admin, Giao dịch viên, Kế toán…).
- **Đổi mật khẩu**, khóa / mở khóa tài khoản người dùng.
- **Ghi nhật ký (audit log)** các thao tác nhạy cảm.

> Gợi ý kỹ thuật: mọi thao tác làm thay đổi số dư (gửi/rút/chuyển khoản) phải chạy
> trong `SqlTransaction` để đảm bảo toàn vẹn; số tiền dùng `DECIMAL`, không dùng `float`.

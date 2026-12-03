using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.DAL
{
    public class TaiKhoanDAL
    {
        /// <summary>Kiem tra dang nhap bang cau tham so hoa. Tra ve tai khoan hoac null.</summary>
        public TaiKhoan DangNhap(string username, string matKhau)
        {
            const string sql = @"
                SELECT MaTaiKhoan, Username, VaiTro, HoTen, MaKhachHang
                FROM TaiKhoan
                WHERE Username = @u AND PasswordHash = @h";

            DataTable dt = DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@u", SqlDbType.VarChar, username.Trim()),
                DatabaseHelper.ThamSo("@h", SqlDbType.Char,
                    MatKhauHelper.BamSHA256(matKhau)));

            return dt.Rows.Count == 0 ? null : TaiKhoan.FromRow(dt.Rows[0]);
        }

        /// <summary>Username da ton tai (khong phan biet hoa thuong).</summary>
        public bool TrungUsername(string username)
        {
            const string sql =
                "SELECT COUNT(*) FROM TaiKhoan WHERE LOWER(Username) = LOWER(@u)";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@u", SqlDbType.VarChar, username.Trim()));

            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>Email da ton tai (khong phan biet hoa thuong).</summary>
        public bool TrungEmail(string email)
        {
            const string sql =
                "SELECT COUNT(*) FROM TaiKhoan WHERE LOWER(Email) = LOWER(@e)";

            object kq = DatabaseHelper.ExecuteScalar(sql,
                DatabaseHelper.ThamSo("@e", SqlDbType.VarChar, email.Trim()));

            return Convert.ToInt32(kq) > 0;
        }

        /// <summary>Danh sách tài khoản quản trị và nhân viên, không bao gồm khách hàng.</summary>
        public DataTable LayDanhSachNhanVien()
        {
            const string sql = @"
                SELECT MaTaiKhoan, Username, HoTen, GioiTinh, Email, VaiTro, NgayTao
                FROM dbo.TaiKhoan
                WHERE VaiTro IN ('Admin', 'NhanVien')
                ORDER BY CASE VaiTro WHEN 'Admin' THEN 0 ELSE 1 END, HoTen, Username";

            return DatabaseHelper.GetDataTable(sql);
        }

        /// <summary>Tạo tài khoản đăng nhập mới cho quản trị viên hoặc nhân viên.</summary>
        public string ThemNhanVien(string username, string hoTen, bool gioiTinh,
            string email, string vaiTro, string matKhau)
        {
            KiemTraTaiKhoanNhanVien(username, hoTen, email, vaiTro);
            KiemTraMatKhau(matKhau);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        object giaTri = DatabaseHelper.ExecuteScalar(conn, tran,
                            "SELECT MAX(MaTaiKhoan) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)");
                        int so = 0;
                        if (giaTri != null && giaTri != DBNull.Value)
                            int.TryParse(Convert.ToString(giaTri).Substring(2), out so);
                        if (so >= 999)
                            throw new InvalidOperationException("Đã hết mã tài khoản đăng nhập TK001–TK999.");

                        string maTaiKhoan = "TK" + (so + 1).ToString("D3");
                        DatabaseHelper.ExecuteNonQuery(conn, tran, @"
                            INSERT INTO dbo.TaiKhoan
                                (MaTaiKhoan, Username, PasswordHash, VaiTro, HoTen, GioiTinh, Email)
                            VALUES
                                (@ma, @username, @hash, @role, @name, @gender, @email)",
                            DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan),
                            DatabaseHelper.ThamSo("@username", SqlDbType.VarChar, username.Trim()),
                            DatabaseHelper.ThamSo("@hash", SqlDbType.Char, MatKhauHelper.BamSHA256(matKhau)),
                            DatabaseHelper.ThamSo("@role", SqlDbType.VarChar, vaiTro),
                            DatabaseHelper.ThamSo("@name", SqlDbType.NVarChar, hoTen.Trim()),
                            DatabaseHelper.ThamSo("@gender", SqlDbType.Bit, gioiTinh),
                            DatabaseHelper.ThamSo("@email", SqlDbType.VarChar, email.Trim()));

                        tran.Commit();
                        return maTaiKhoan;
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        /// <summary>Cập nhật thông tin và vai trò cho tài khoản nhân viên/quản trị.</summary>
        public void SuaNhanVien(string maTaiKhoan, string username, string hoTen,
            bool gioiTinh, string email, string vaiTro, string maNguoiDangNhap)
        {
            KiemTraTaiKhoanNhanVien(username, hoTen, email, vaiTro);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string vaiTroCu;
                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT VaiTro FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @ma AND VaiTro IN ('Admin', 'NhanVien')", conn, tran))
                        {
                            cmd.Parameters.Add(DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan));
                            object value = cmd.ExecuteScalar();
                            vaiTroCu = value == null || value == DBNull.Value ? null : Convert.ToString(value);
                        }

                        if (vaiTroCu == null)
                            throw new InvalidOperationException("Không tìm thấy tài khoản nhân viên/quản trị.");
                        if (string.Equals(maTaiKhoan, maNguoiDangNhap, StringComparison.OrdinalIgnoreCase)
                            && vaiTroCu != vaiTro)
                            throw new InvalidOperationException("Không thể tự đổi vai trò của tài khoản đang đăng nhập.");
                        if (vaiTroCu == "Admin" && vaiTro != "Admin" && DemAdmin(conn, tran) <= 1)
                            throw new InvalidOperationException("Không thể đổi vai trò của quản trị viên cuối cùng.");

                        int rows = DatabaseHelper.ExecuteNonQuery(conn, tran, @"
                            UPDATE dbo.TaiKhoan
                            SET Username = @username, HoTen = @name, GioiTinh = @gender,
                                Email = @email, VaiTro = @role
                            WHERE MaTaiKhoan = @ma AND VaiTro IN ('Admin', 'NhanVien')",
                            DatabaseHelper.ThamSo("@username", SqlDbType.VarChar, username.Trim()),
                            DatabaseHelper.ThamSo("@name", SqlDbType.NVarChar, hoTen.Trim()),
                            DatabaseHelper.ThamSo("@gender", SqlDbType.Bit, gioiTinh),
                            DatabaseHelper.ThamSo("@email", SqlDbType.VarChar, email.Trim()),
                            DatabaseHelper.ThamSo("@role", SqlDbType.VarChar, vaiTro),
                            DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan));

                        if (rows != 1)
                            throw new InvalidOperationException("Không cập nhật được tài khoản.");
                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        /// <summary>Xóa tài khoản nhân viên/quản trị; chặn tự xóa và xóa admin cuối cùng.</summary>
        public void XoaNhanVien(string maTaiKhoan, string maNguoiDangNhap)
        {
            if (string.Equals(maTaiKhoan, maNguoiDangNhap, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Không thể xóa tài khoản đang đăng nhập.");

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string vaiTro;
                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT VaiTro FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @ma AND VaiTro IN ('Admin', 'NhanVien')", conn, tran))
                        {
                            cmd.Parameters.Add(DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan));
                            object value = cmd.ExecuteScalar();
                            vaiTro = value == null || value == DBNull.Value ? null : Convert.ToString(value);
                        }

                        if (vaiTro == null)
                            throw new InvalidOperationException("Không tìm thấy tài khoản nhân viên/quản trị.");
                        if (vaiTro == "Admin" && DemAdmin(conn, tran) <= 1)
                            throw new InvalidOperationException("Không thể xóa quản trị viên cuối cùng.");

                        int rows = DatabaseHelper.ExecuteNonQuery(conn, tran,
                            "DELETE FROM dbo.TaiKhoan WHERE MaTaiKhoan = @ma AND VaiTro IN ('Admin', 'NhanVien')",
                            DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan));
                        if (rows != 1)
                            throw new InvalidOperationException("Không xóa được tài khoản.");
                        tran.Commit();
                    }
                    catch
                    {
                        try { tran.Rollback(); } catch { }
                        throw;
                    }
                }
            }
        }

        /// <summary>Đặt mật khẩu mới cho tài khoản nhân viên/quản trị.</summary>
        public void DatLaiMatKhau(string maTaiKhoan, string matKhauMoi)
        {
            KiemTraMatKhau(matKhauMoi);
            int rows = DatabaseHelper.ExecuteNonQuery(@"
                UPDATE dbo.TaiKhoan SET PasswordHash = @hash
                WHERE MaTaiKhoan = @ma AND VaiTro IN ('Admin', 'NhanVien')",
                DatabaseHelper.ThamSo("@hash", SqlDbType.Char, MatKhauHelper.BamSHA256(matKhauMoi)),
                DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan));
            if (rows != 1)
                throw new InvalidOperationException("Không tìm thấy tài khoản nhân viên/quản trị.");
        }

        /// <summary>Đổi mật khẩu của chính tài khoản sau khi xác nhận mật khẩu hiện tại.</summary>
        public void DoiMatKhau(string maTaiKhoan, string matKhauCu, string matKhauMoi)
        {
            KiemTraMatKhau(matKhauMoi);
            int rows = DatabaseHelper.ExecuteNonQuery(@"
                UPDATE dbo.TaiKhoan SET PasswordHash = @newHash
                WHERE MaTaiKhoan = @ma AND PasswordHash = @oldHash",
                DatabaseHelper.ThamSo("@newHash", SqlDbType.Char, MatKhauHelper.BamSHA256(matKhauMoi)),
                DatabaseHelper.ThamSo("@ma", SqlDbType.Char, maTaiKhoan),
                DatabaseHelper.ThamSo("@oldHash", SqlDbType.Char, MatKhauHelper.BamSHA256(matKhauCu)));
            if (rows != 1)
                throw new InvalidOperationException("Mật khẩu hiện tại không đúng hoặc tài khoản không tồn tại.");
        }

        private static int DemAdmin(SqlConnection conn, SqlTransaction tran)
        {
            object value = DatabaseHelper.ExecuteScalar(conn, tran,
                "SELECT COUNT(*) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK) WHERE VaiTro = 'Admin'");
            return Convert.ToInt32(value);
        }

        private static void KiemTraTaiKhoanNhanVien(string username, string hoTen,
            string email, string vaiTro)
        {
            username = (username ?? string.Empty).Trim();
            hoTen = (hoTen ?? string.Empty).Trim();
            email = (email ?? string.Empty).Trim();
            if (!Validator.UsernameHopLe(username))
                throw new ArgumentException("Tên đăng nhập cần có 4–30 ký tự chữ, số, dấu chấm hoặc gạch dưới.");
            if (hoTen.Length == 0 || hoTen.Length > 50)
                throw new ArgumentException("Họ tên không được để trống và tối đa 50 ký tự.");
            if (!Validator.EmailHopLe(email))
                throw new ArgumentException("Email không đúng định dạng.");
            if (vaiTro != "Admin" && vaiTro != "NhanVien")
                throw new ArgumentException("Vai trò chỉ được là Admin hoặc Nhân viên.");
        }

        private static void KiemTraMatKhau(string matKhau)
        {
            if (!Validator.MatKhauHopLe(matKhau))
                throw new ArgumentException("Mật khẩu cần có 6–64 ký tự, không chứa dấu chấm phẩy hoặc xuống dòng.");
        }
    }
}

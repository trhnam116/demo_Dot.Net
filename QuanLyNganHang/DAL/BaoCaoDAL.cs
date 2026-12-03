
using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyNganHang.DAL
{
    /// <summary>Các truy vấn tổng hợp và sao kê phục vụ báo cáo.</summary>
    public class BaoCaoDAL
    {
        public DataTable LayTongQuan()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM dbo.KhachHang) AS TongKhachHang,
                    (SELECT COUNT(*) FROM dbo.TaiKhoanNganHang) AS TongTaiKhoan,
                    (SELECT ISNULL(SUM(SoDu), 0) FROM dbo.TaiKhoanNganHang) AS TongSoDu";
            return DatabaseHelper.GetDataTable(sql);
        }

        public DataTable LayTaiKhoanTheoLoai()
        {
            const string sql = @"
                SELECT LoaiTK, COUNT(*) AS SoTaiKhoan,
                       ISNULL(SUM(SoDu), 0) AS TongSoDu
                FROM dbo.TaiKhoanNganHang
                GROUP BY LoaiTK
                ORDER BY LoaiTK";
            return DatabaseHelper.GetDataTable(sql);
        }

        /// <summary>Danh sách tài khoản; maKhachHang khác null sẽ giới hạn đúng chủ sở hữu.</summary>
        public DataTable LayDanhSachTaiKhoan(string maKhachHang)
        {
            const string sql = @"
                SELECT SoTaiKhoan
                FROM dbo.TaiKhoanNganHang
                WHERE (@maKhachHang IS NULL OR MaKhachHang = @maKhachHang)
                ORDER BY SoTaiKhoan";
            return DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@maKhachHang", SqlDbType.Char,
                    string.IsNullOrWhiteSpace(maKhachHang) ? null : maKhachHang.Trim()));
        }

        /// <summary>
        /// Sao kê theo khoảng ngày. Hướng nhận gồm Nạp/Chuyển đến; hướng chi gồm Rút/Chuyển đi.
        /// Nếu truyền mã khách hàng, truy vấn chỉ trả về tài khoản thuộc khách hàng đó.
        /// </summary>
        public DataTable LaySaoKe(string soTaiKhoan, DateTime tuNgay,
            DateTime denNgay, string huong, string maKhachHang)
        {
            if (string.IsNullOrWhiteSpace(soTaiKhoan))
                throw new ArgumentException("Hãy chọn số tài khoản.");
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            if (huong != "TatCa" && huong != "Vao" && huong != "Ra")
                throw new ArgumentException("Hướng giao dịch không hợp lệ.");

            const string sql = @"
                SELECT g.MaGD, g.SoTaiKhoan, g.Loai,
                       CASE g.Loai
                           WHEN 'Nap' THEN N'Nạp tiền'
                           WHEN 'Rut' THEN N'Rút tiền'
                           WHEN 'ChuyenDi' THEN N'Chuyển đi'
                           WHEN 'ChuyenDen' THEN N'Nhận chuyển khoản'
                           ELSE g.Loai
                       END AS LoaiHienThi,
                       CASE WHEN g.Loai IN ('Nap', 'ChuyenDen') THEN N'Tiền vào' ELSE N'Tiền ra' END AS Huong,
                       g.SoTien, g.SoDuSau, g.ThoiGian, g.GhiChu
                FROM dbo.GiaoDich AS g
                WHERE g.SoTaiKhoan = @soTaiKhoan
                  AND g.ThoiGian >= @tuNgay
                  AND g.ThoiGian < DATEADD(DAY, 1, @denNgay)
                  AND (@huong = 'TatCa'
                       OR (@huong = 'Vao' AND g.Loai IN ('Nap', 'ChuyenDen'))
                       OR (@huong = 'Ra' AND g.Loai IN ('Rut', 'ChuyenDi')))
                  AND (@maKhachHang IS NULL OR EXISTS
                       (SELECT 1 FROM dbo.TaiKhoanNganHang AS t
                        WHERE t.SoTaiKhoan = g.SoTaiKhoan AND t.MaKhachHang = @maKhachHang))
                ORDER BY g.ThoiGian, g.MaGD";

            return DatabaseHelper.GetDataTable(sql,
                DatabaseHelper.ThamSo("@soTaiKhoan", SqlDbType.VarChar, soTaiKhoan.Trim()),
                DatabaseHelper.ThamSo("@tuNgay", SqlDbType.DateTime, tuNgay.Date),
                DatabaseHelper.ThamSo("@denNgay", SqlDbType.DateTime, denNgay.Date),
                DatabaseHelper.ThamSo("@huong", SqlDbType.VarChar, huong),
                DatabaseHelper.ThamSo("@maKhachHang", SqlDbType.Char,
                    string.IsNullOrWhiteSpace(maKhachHang) ? null : maKhachHang.Trim()));
        }
    }
}

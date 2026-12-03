using System;
using System.ComponentModel;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.Forms
{
    public partial class frmMain : Form
    {
        private TaiKhoan taiKhoan;

        /// <summary>True khi người dùng chọn Đăng xuất (để Program quay lại màn đăng nhập).</summary>
        public bool DangXuat { get; private set; }

        /// <summary>Hàm dựng không tham số cho trình Designer.</summary>
        public frmMain() { InitializeComponent(); }

        public frmMain(TaiKhoan taiKhoan) : this()
        {
            this.taiKhoan = taiKhoan;

            ToolStripMenuItem mnuDoiMatKhau = new ToolStripMenuItem("Đổi mật khẩu");
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            mnuHeThong.DropDownItems.Add(new ToolStripSeparator());
            mnuHeThong.DropDownItems.Add(mnuDoiMatKhau);

            ToolStripMenuItem mnuQuanTri = new ToolStripMenuItem("Quản trị");
            ToolStripMenuItem mnuQuanLyNguoiDung = new ToolStripMenuItem("Quản lý người dùng");
            ToolStripMenuItem mnuBaoCao = new ToolStripMenuItem("Báo cáo hệ thống");
            mnuQuanLyNguoiDung.Click += mnuQuanLyNguoiDung_Click;
            mnuBaoCao.Click += mnuBaoCao_Click;
            mnuQuanTri.DropDownItems.Add(mnuQuanLyNguoiDung);
            mnuQuanTri.DropDownItems.Add(mnuBaoCao);
            mnuQuanTri.Visible = taiKhoan.LaAdmin;
            menuStrip.Items.Add(mnuQuanTri);

            ToolStripMenuItem mnuSaoKe = new ToolStripMenuItem("Sao kê tài khoản");
            mnuSaoKe.Click += mnuSaoKe_Click;
            menuStrip.Items.Add(mnuSaoKe);

            string hoTen = string.IsNullOrWhiteSpace(taiKhoan.HoTen)
                ? taiKhoan.Username : taiKhoan.HoTen;

            lblUser.Text = taiKhoan.Username + " (" + taiKhoan.VaiTro + ")";
            lblDb.Text = "CSDL: " + DatabaseHelper.TenCSDL;

            // Admin chào theo vai trò; nhân viên/khách chào theo họ tên.
            lblWelcome.Text = taiKhoan.LaAdmin
                ? "Xin chào: Admin"
                : "Xin chào, " + hoTen;

            lblHint.Text = "Vai trò: " + taiKhoan.VaiTro
                + "     •     Tài khoản: " + taiKhoan.Username
                + "     •     Mã TK: " + taiKhoan.MaTaiKhoan;

            // Chỉ Admin/Nhân viên mới được đăng ký khách hàng mới.
            mnuDangKyKH.Visible = !taiKhoan.LaKhachHang;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            clock.Start();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!DangXuat)
            {
                if (MessageBox.Show("Bạn muốn thoát chương trình?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
            base.OnFormClosing(e);
        }

        private void mnuCascade_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.Cascade); }
        private void mnuTileH_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileHorizontal); }
        private void mnuTileV_Click(object sender, EventArgs e) { LayoutMdi(MdiLayout.TileVertical); }

        private void clock_Tick(object sender, EventArgs e)
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void mnuThoat_Click(object sender, EventArgs e) { Close(); }

        private void mnuDangKyKH_Click(object sender, EventArgs e)
        {
            using (var dk = new frmDangKy())
            {
                dk.ShowDialog(this);
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Đăng xuất khỏi tài khoản hiện tại?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            DangXuat = true;
            Close();
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using (var frm = new frmDoiMatKhau(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            using (var frm = new frmQuanLyTaiKhoan(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            using (var frm = new frmBaoCao(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuSaoKe_Click(object sender, EventArgs e)
        {
            using (var frm = new frmSaoKe(taiKhoan))
                frm.ShowDialog(this);
        }

        private void mnuGioiThieu_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "QUẢN LÝ NGÂN HÀNG\nWindows Forms • MDI • SQL Server (ADO.NET)\n\n"
                + "Phần khung: đăng nhập, đăng ký và màn hình chính.\n"
                + "Các nghiệp vụ ngân hàng sẽ được bổ sung sau.\n\n"
                + "Người dùng: " + taiKhoan.HoTen + " (" + taiKhoan.VaiTro + ")",
                "Giới thiệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuHeThong_Click(object sender, EventArgs e)
        {

        }
        private void mnuQuanLyKH_Click(object sender, EventArgs e)
        {
            using (var frm = new QuanLyNganHang.QLKH_TKNH.Forms.frmQuanLyKH())
            {
                frm.StartPosition = FormStartPosition.Manual;
                frm.Bounds = this.Bounds;
                frm.ShowDialog(this);
            }
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
        private void mnuQuanLyTKNH_Click(object sender, EventArgs e)
        {
            using (var frm = new QuanLyNganHang.QLKH_TKNH.Forms.frmQuanLyTKNH())
            {
                frm.StartPosition = FormStartPosition.Manual;
                frm.Bounds = this.Bounds;
                frm.ShowDialog(this);
            }
        }

        private void nạpTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmNapTien f = new frmNapTien();
            f.ShowDialog();
        }

        private void rútTiềnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRutTien f = new frmRutTien();
            f.ShowDialog();
        }

        private void chuyểnKhoảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChuyenKhoan f = new frmChuyenKhoan();
            f.ShowDialog();
        }

        private void lịchSửGiaoDịchToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLichSuGiaoDich f = new frmLichSuGiaoDich();
            f.ShowDialog();
        }
    }
}

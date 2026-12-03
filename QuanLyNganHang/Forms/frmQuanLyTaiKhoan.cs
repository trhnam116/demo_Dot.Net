using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.Forms
{
    /// <summary>Quản lý tài khoản đăng nhập của quản trị viên và nhân viên.</summary>
    public sealed class frmQuanLyTaiKhoan : Form
    {
        private readonly TaiKhoan nguoiDangNhap;
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();
        private readonly DataGridView dgvTaiKhoan = new DataGridView();

        public frmQuanLyTaiKhoan() : this(null) { }

        public frmQuanLyTaiKhoan(TaiKhoan taiKhoan)
        {
            nguoiDangNhap = taiKhoan;
            DungGiaoDien();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (nguoiDangNhap == null || !nguoiDangNhap.LaAdmin)
            {
                Ui.Warn("Chỉ quản trị viên mới được quản lý tài khoản nhân viên.");
                Close();
                return;
            }
            TaiDanhSach();
        }

        private void DungGiaoDien()
        {
            Text = "Quản lý tài khoản người dùng";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 520);
            ClientSize = new Size(1080, 650);
            Font = new Font("Segoe UI", 10F);

            Label tieuDe = new Label
            {
                Text = "QUẢN LÝ TÀI KHOẢN NHÂN VIÊN",
                Dock = DockStyle.Top,
                Height = 58,
                Padding = new Padding(18, 12, 0, 0),
                BackColor = Color.FromArgb(0, 90, 158),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            };

            FlowLayoutPanel thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 56,
                Padding = new Padding(12, 8, 0, 4),
                BackColor = Color.WhiteSmoke,
                WrapContents = false
            };
            thanhNut.Controls.Add(TaoNut("Thêm tài khoản", ThemTaiKhoan));
            thanhNut.Controls.Add(TaoNut("Sửa thông tin", SuaTaiKhoan));
            thanhNut.Controls.Add(TaoNut("Đặt lại mật khẩu", DatLaiMatKhau));
            thanhNut.Controls.Add(TaoNut("Xóa tài khoản", XoaTaiKhoan));
            thanhNut.Controls.Add(TaoNut("Tải lại", delegate { TaiDanhSach(); }));

            dgvTaiKhoan.Dock = DockStyle.Fill;
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToDeleteRows = false;
            dgvTaiKhoan.RowHeadersVisible = false;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.MultiSelect = false;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.BackgroundColor = Color.White;
            dgvTaiKhoan.EnableHeadersVisualStyles = false;
            dgvTaiKhoan.ColumnHeadersHeight = 36;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 90, 158);
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTaiKhoan.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTaiKhoan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 246, 252);
            dgvTaiKhoan.CellFormatting += dgvTaiKhoan_CellFormatting;

            Controls.Add(dgvTaiKhoan);
            Controls.Add(thanhNut);
            Controls.Add(tieuDe);
        }

        private static Button TaoNut(string text, EventHandler click)
        {
            Button button = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 36,
                FlatStyle = FlatStyle.System,
                Margin = new Padding(0, 0, 8, 0)
            };
            button.Click += click;
            return button;
        }

        private void TaiDanhSach()
        {
            try
            {
                dgvTaiKhoan.DataSource = dal.LayDanhSachNhanVien();
                if (dgvTaiKhoan.Columns.Count == 0) return;
                dgvTaiKhoan.Columns["MaTaiKhoan"].HeaderText = "Mã tài khoản";
                dgvTaiKhoan.Columns["MaTaiKhoan"].FillWeight = 65;
                dgvTaiKhoan.Columns["Username"].HeaderText = "Tên đăng nhập";
                dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ tên";
                dgvTaiKhoan.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvTaiKhoan.Columns["GioiTinh"].FillWeight = 58;
                dgvTaiKhoan.Columns["Email"].HeaderText = "Email";
                dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
                dgvTaiKhoan.Columns["VaiTro"].FillWeight = 65;
                dgvTaiKhoan.Columns["NgayTao"].HeaderText = "Ngày tạo";
                dgvTaiKhoan.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvTaiKhoan.Columns["NgayTao"].FillWeight = 90;
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private DataRowView DongDangChon()
        {
            return dgvTaiKhoan.CurrentRow == null
                ? null : dgvTaiKhoan.CurrentRow.DataBoundItem as DataRowView;
        }

        private void ThemTaiKhoan(object sender, EventArgs e)
        {
            using (var form = new StaffEditorDialog())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string ma = dal.ThemNhanVien(form.Username, form.HoTen,
                        form.GioiTinh, form.Email, form.VaiTro, form.MatKhau);
                    TaiDanhSach();
                    Ui.Info("Đã tạo tài khoản " + ma + ".");
                }
                catch (Exception ex) { Ui.Error(ex); }
            }
        }

        private void SuaTaiKhoan(object sender, EventArgs e)
        {
            DataRowView dong = DongDangChon();
            if (dong == null) { Ui.Warn("Hãy chọn tài khoản cần sửa."); return; }

            string ma = Convert.ToString(dong["MaTaiKhoan"]).Trim();
            using (var form = new StaffEditorDialog(
                Convert.ToString(dong["Username"]),
                Convert.ToString(dong["HoTen"]),
                Convert.ToBoolean(dong["GioiTinh"]),
                Convert.ToString(dong["Email"]),
                Convert.ToString(dong["VaiTro"])))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    dal.SuaNhanVien(ma, form.Username, form.HoTen,
                        form.GioiTinh, form.Email, form.VaiTro, nguoiDangNhap.MaTaiKhoan);
                    TaiDanhSach();
                    Ui.Info("Đã cập nhật tài khoản.");
                }
                catch (Exception ex) { Ui.Error(ex); }
            }
        }

        private void DatLaiMatKhau(object sender, EventArgs e)
        {
            DataRowView dong = DongDangChon();
            if (dong == null) { Ui.Warn("Hãy chọn tài khoản cần đặt lại mật khẩu."); return; }

            using (var form = new NewPasswordDialog("Đặt lại mật khẩu"))
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    dal.DatLaiMatKhau(Convert.ToString(dong["MaTaiKhoan"]).Trim(), form.MatKhau);
                    Ui.Info("Đã đặt lại mật khẩu cho tài khoản.");
                }
                catch (Exception ex) { Ui.Error(ex); }
            }
        }

        private void XoaTaiKhoan(object sender, EventArgs e)
        {
            DataRowView dong = DongDangChon();
            if (dong == null) { Ui.Warn("Hãy chọn tài khoản cần xóa."); return; }

            string ma = Convert.ToString(dong["MaTaiKhoan"]).Trim();
            string ten = Convert.ToString(dong["Username"]);
            if (!Ui.Confirm("Xóa tài khoản đăng nhập '" + ten + "' (" + ma + ")?")) return;
            try
            {
                dal.XoaNhanVien(ma, nguoiDangNhap.MaTaiKhoan);
                TaiDanhSach();
                Ui.Info("Đã xóa tài khoản.");
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            string cot = dgvTaiKhoan.Columns[e.ColumnIndex].Name;
            if (cot == "GioiTinh")
            {
                e.Value = Convert.ToBoolean(e.Value) ? "Nam" : "Nữ";
                e.FormattingApplied = true;
            }
            else if (cot == "VaiTro")
            {
                e.Value = Convert.ToString(e.Value) == "Admin" ? "Quản trị" : "Nhân viên";
                e.FormattingApplied = true;
            }
        }
    }

    internal sealed class StaffEditorDialog : Form
    {
        private readonly TextBox txtUsername = new TextBox();
        private readonly TextBox txtHoTen = new TextBox();
        private readonly TextBox txtEmail = new TextBox();
        private readonly TextBox txtMatKhau = new TextBox();
        private readonly ComboBox cboGioiTinh = new ComboBox();
        private readonly ComboBox cboVaiTro = new ComboBox();

        public string Username { get { return txtUsername.Text.Trim(); } }
        public string HoTen { get { return Validator.ChuanHoaTen(txtHoTen.Text); } }
        public string Email { get { return txtEmail.Text.Trim(); } }
        public string MatKhau { get { return txtMatKhau.Text; } }
        public bool GioiTinh { get { return Convert.ToBoolean(cboGioiTinh.SelectedValue); } }
        public string VaiTro { get { return Convert.ToString(cboVaiTro.SelectedValue); } }

        public StaffEditorDialog() : this(null, null, true, null, "NhanVien") { }

        public StaffEditorDialog(string username, string hoTen, bool gioiTinh,
            string email, string vaiTro)
        {
            bool laThemMoi = username == null;
            Text = laThemMoi ? "Thêm tài khoản nhân viên" : "Sửa tài khoản nhân viên";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(470, laThemMoi ? 340 : 300);
            Font = new Font("Segoe UI", 10F);

            txtUsername.MaxLength = 30;
            txtHoTen.MaxLength = 50;
            txtEmail.MaxLength = 100;
            txtMatKhau.MaxLength = 64;
            txtMatKhau.PasswordChar = '●';
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.DataSource = TaoDanhMuc(new object[,] { { true, "Nam" }, { false, "Nữ" } });
            cboGioiTinh.DisplayMember = "Ten";
            cboGioiTinh.ValueMember = "Ma";
            cboVaiTro.DataSource = TaoDanhMuc(new object[,] { { "NhanVien", "Nhân viên" }, { "Admin", "Quản trị" } });
            cboVaiTro.DisplayMember = "Ten";
            cboVaiTro.ValueMember = "Ma";

            TableLayoutPanel bang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = laThemMoi ? 7 : 6
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < bang.RowCount - 1; i++)
                bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            int row = 0;
            ThemTruong(bang, "Tên đăng nhập:", txtUsername, row++);
            ThemTruong(bang, "Họ tên:", txtHoTen, row++);
            ThemTruong(bang, "Email:", txtEmail, row++);
            ThemTruong(bang, "Giới tính:", cboGioiTinh, row++);
            ThemTruong(bang, "Vai trò:", cboVaiTro, row++);
            if (laThemMoi) ThemTruong(bang, "Mật khẩu:", txtMatKhau, row++);

            txtUsername.Text = username ?? string.Empty;
            txtUsername.ReadOnly = false;
            txtHoTen.Text = hoTen ?? string.Empty;
            txtEmail.Text = email ?? string.Empty;
            cboGioiTinh.SelectedValue = gioiTinh;
            cboVaiTro.SelectedValue = vaiTro;

            FlowLayoutPanel nut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            Button btnLuu = new Button { Text = "Lưu", Width = 86, Height = 32 };
            Button btnHuy = new Button { Text = "Hủy", Width = 86, Height = 32, DialogResult = DialogResult.Cancel };
            btnLuu.Click += delegate
            {
                DialogResult = DialogResult.OK;
                Close();
            };
            nut.Controls.Add(btnLuu);
            nut.Controls.Add(btnHuy);
            bang.Controls.Add(nut, 0, bang.RowCount - 1);
            bang.SetColumnSpan(nut, 2);
            Controls.Add(bang);
            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }

        private static DataTable TaoDanhMuc(object[,] items)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Ma", typeof(object));
            table.Columns.Add("Ten", typeof(string));
            for (int i = 0; i < items.GetLength(0); i++)
                table.Rows.Add(items[i, 0], Convert.ToString(items[i, 1]));
            return table;
        }

        internal static void ThemTruong(TableLayoutPanel bang, string nhan, Control dieuKhien, int row)
        {
            Label label = new Label
            {
                Text = nhan,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            dieuKhien.Dock = DockStyle.Fill;
            bang.Controls.Add(label, 0, row);
            bang.Controls.Add(dieuKhien, 1, row);
        }
    }

    internal sealed class NewPasswordDialog : Form
    {
        private readonly TextBox txtMatKhau = new TextBox();
        private readonly TextBox txtXacNhan = new TextBox();
        public string MatKhau { get { return txtMatKhau.Text; } }

        public NewPasswordDialog(string tieuDe)
        {
            Text = tieuDe;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(430, 190);
            Font = new Font("Segoe UI", 10F);
            txtMatKhau.PasswordChar = '●';
            txtXacNhan.PasswordChar = '●';
            txtMatKhau.MaxLength = txtXacNhan.MaxLength = 64;

            TableLayoutPanel bang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 3
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            StaffEditorDialog.ThemTruong(bang, "Mật khẩu mới:", txtMatKhau, 0);
            StaffEditorDialog.ThemTruong(bang, "Nhập lại mật khẩu:", txtXacNhan, 1);

            FlowLayoutPanel nut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            Button btnLuu = new Button { Text = "Lưu", Width = 86, Height = 32 };
            Button btnHuy = new Button { Text = "Hủy", Width = 86, Height = 32, DialogResult = DialogResult.Cancel };
            btnLuu.Click += delegate
            {
                if (!Validator.MatKhauHopLe(txtMatKhau.Text))
                {
                    Ui.Warn("Mật khẩu cần có 6–64 ký tự, không chứa dấu chấm phẩy hoặc xuống dòng.");
                    txtMatKhau.Focus();
                    return;
                }
                if (txtMatKhau.Text != txtXacNhan.Text)
                {
                    Ui.Warn("Nhập lại mật khẩu không khớp.");
                    txtXacNhan.Focus();
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            nut.Controls.Add(btnLuu);
            nut.Controls.Add(btnHuy);
            bang.Controls.Add(nut, 0, 2);
            bang.SetColumnSpan(nut, 2);
            Controls.Add(bang);
            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }
    }
}

using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.Forms
{
    /// <summary>Sao kê giao dịch theo tài khoản, khoảng ngày và dòng tiền vào/ra.</summary>
    public sealed class frmSaoKe : Form
    {
        private readonly TaiKhoan nguoiDung;
        private readonly BaoCaoDAL dal = new BaoCaoDAL();
        private readonly ComboBox cboSoTaiKhoan = new ComboBox();
        private readonly ComboBox cboHuong = new ComboBox();
        private readonly DateTimePicker dtpTuNgay = new DateTimePicker();
        private readonly DateTimePicker dtpDenNgay = new DateTimePicker();
        private readonly DataGridView dgvSaoKe = new DataGridView();
        private readonly Label lblTong = new Label();

        public frmSaoKe() : this(null) { }

        public frmSaoKe(TaiKhoan taiKhoan)
        {
            nguoiDung = taiKhoan;
            DungGiaoDien();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (nguoiDung == null || (nguoiDung.LaKhachHang && string.IsNullOrWhiteSpace(nguoiDung.MaKhachHang)))
            {
                Ui.Warn("Không xác định được tài khoản đang đăng nhập.");
                Close();
                return;
            }
            TaiDanhSachTaiKhoan();
        }

        private void DungGiaoDien()
        {
            Text = "Sao kê tài khoản";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(850, 500);
            ClientSize = new Size(1050, 620);
            Font = new Font("Segoe UI", 10F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(0, 90, 158)
            };
            header.Controls.Add(new Label
            {
                Text = "SAO KÊ TÀI KHOẢN",
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 14, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            });

            Panel loc = new Panel
            {
                Dock = DockStyle.Top,
                Height = 112,
                BackColor = Color.WhiteSmoke,
                Padding = new Padding(12)
            };
            AddLabel(loc, "Số tài khoản:", 10, 15, 110);
            cboSoTaiKhoan.Location = new Point(125, 11);
            cboSoTaiKhoan.Size = new Size(190, 28);
            cboSoTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            loc.Controls.Add(cboSoTaiKhoan);

            AddLabel(loc, "Hướng:", 335, 15, 60);
            cboHuong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHuong.Items.AddRange(new object[] { "Tất cả", "Tiền vào", "Tiền ra" });
            cboHuong.SelectedIndex = 0;
            cboHuong.Location = new Point(395, 11);
            cboHuong.Size = new Size(130, 28);
            loc.Controls.Add(cboHuong);

            AddLabel(loc, "Từ ngày:", 10, 62, 110);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpTuNgay.Location = new Point(125, 58);
            dtpTuNgay.Size = new Size(190, 28);
            loc.Controls.Add(dtpTuNgay);

            AddLabel(loc, "Đến ngày:", 335, 62, 60);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Value = DateTime.Today;
            dtpDenNgay.Location = new Point(395, 58);
            dtpDenNgay.Size = new Size(130, 28);
            loc.Controls.Add(dtpDenNgay);

            Button btnXem = new Button
            {
                Text = "Xem sao kê",
                Location = new Point(555, 35),
                Size = new Size(125, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 90, 158),
                ForeColor = Color.White
            };
            btnXem.Click += delegate { TaiSaoKe(); };
            loc.Controls.Add(btnXem);

            dgvSaoKe.Dock = DockStyle.Fill;
            dgvSaoKe.ReadOnly = true;
            dgvSaoKe.AllowUserToAddRows = false;
            dgvSaoKe.AllowUserToDeleteRows = false;
            dgvSaoKe.RowHeadersVisible = false;
            dgvSaoKe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaoKe.MultiSelect = false;
            dgvSaoKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSaoKe.BackgroundColor = Color.White;
            dgvSaoKe.EnableHeadersVisualStyles = false;
            dgvSaoKe.ColumnHeadersHeight = 36;
            dgvSaoKe.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 90, 158);
            dgvSaoKe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSaoKe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvSaoKe.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 246, 252);
            dgvSaoKe.CellFormatting += dgvSaoKe_CellFormatting;

            lblTong.Dock = DockStyle.Bottom;
            lblTong.Height = 38;
            lblTong.Padding = new Padding(12, 0, 0, 0);
            lblTong.TextAlign = ContentAlignment.MiddleLeft;
            lblTong.Text = "Chưa có giao dịch.";

            Controls.Add(dgvSaoKe);
            Controls.Add(lblTong);
            Controls.Add(loc);
            Controls.Add(header);
        }

        private static void AddLabel(Control parent, string text, int x, int y, int width)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 28),
                TextAlign = ContentAlignment.MiddleLeft
            });
        }

        private void TaiDanhSachTaiKhoan()
        {
            try
            {
                string maKhachHang = nguoiDung.LaKhachHang ? nguoiDung.MaKhachHang : null;
                DataTable danhSach = dal.LayDanhSachTaiKhoan(maKhachHang);
                cboSoTaiKhoan.DisplayMember = "SoTaiKhoan";
                cboSoTaiKhoan.ValueMember = "SoTaiKhoan";
                cboSoTaiKhoan.DataSource = danhSach;
                if (danhSach.Rows.Count == 0)
                {
                    lblTong.Text = "Không có tài khoản để lập sao kê.";
                    return;
                }
                cboSoTaiKhoan.SelectedIndex = 0;
                TaiSaoKe();
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void TaiSaoKe()
        {
            if (cboSoTaiKhoan.SelectedValue == null)
            {
                Ui.Warn("Hãy chọn số tài khoản.");
                return;
            }
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                Ui.Warn("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }

            string huong = cboHuong.SelectedIndex == 1 ? "Vao"
                : cboHuong.SelectedIndex == 2 ? "Ra" : "TatCa";
            string maKhachHang = nguoiDung.LaKhachHang ? nguoiDung.MaKhachHang : null;
            try
            {
                DataTable ketQua = dal.LaySaoKe(
                    Convert.ToString(cboSoTaiKhoan.SelectedValue),
                    dtpTuNgay.Value.Date, dtpDenNgay.Value.Date, huong, maKhachHang);
                dgvSaoKe.DataSource = ketQua;
                if (dgvSaoKe.Columns.Count > 0)
                {
                    dgvSaoKe.Columns["MaGD"].HeaderText = "Mã GD";
                    dgvSaoKe.Columns["MaGD"].FillWeight = 45;
                    dgvSaoKe.Columns["SoTaiKhoan"].HeaderText = "Số tài khoản";
                    dgvSaoKe.Columns["SoTaiKhoan"].FillWeight = 85;
                    dgvSaoKe.Columns["Loai"].Visible = false;
                    dgvSaoKe.Columns["LoaiHienThi"].HeaderText = "Giao dịch";
                    dgvSaoKe.Columns["Huong"].HeaderText = "Dòng tiền";
                    dgvSaoKe.Columns["SoTien"].HeaderText = "Số tiền";
                    dgvSaoKe.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSaoKe.Columns["SoDuSau"].HeaderText = "Số dư sau GD";
                    dgvSaoKe.Columns["SoDuSau"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSaoKe.Columns["ThoiGian"].HeaderText = "Thời gian";
                    dgvSaoKe.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    dgvSaoKe.Columns["GhiChu"].HeaderText = "Ghi chú";
                    dgvSaoKe.Columns["GhiChu"].FillWeight = 145;
                }
                CapNhatTong(ketQua);
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void CapNhatTong(DataTable bang)
        {
            decimal vao = 0m;
            decimal ra = 0m;
            foreach (DataRow row in bang.Rows)
            {
                if (Convert.ToString(row["Huong"]) == "Tiền vào")
                    vao += Convert.ToDecimal(row["SoTien"]);
                else
                    ra += Convert.ToDecimal(row["SoTien"]);
            }
            lblTong.Text = "Số giao dịch: " + bang.Rows.Count.ToString("N0", Ui.Vietnamese)
                + "     •     Tiền vào: " + Ui.Money(vao)
                + "     •     Tiền ra: " + Ui.Money(ra);
        }

        private void dgvSaoKe_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            string cot = dgvSaoKe.Columns[e.ColumnIndex].Name;
            string huong = Convert.ToString(dgvSaoKe.Rows[e.RowIndex].Cells["Huong"].Value);
            if (cot == "SoTien")
            {
                e.Value = (huong == "Tiền ra" ? "− " : "+ ") + Ui.Money(Convert.ToDecimal(e.Value));
                e.CellStyle.ForeColor = huong == "Tiền ra" ? Color.Firebrick : Color.SeaGreen;
                e.FormattingApplied = true;
            }
            else if (cot == "SoDuSau")
            {
                e.Value = Ui.Money(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
        }
    }
}

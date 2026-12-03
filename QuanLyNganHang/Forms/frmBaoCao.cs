using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;

namespace QuanLyNganHang.Forms
{
    /// <summary>Báo cáo nhanh số khách hàng, số tài khoản và tổng số dư.</summary>
    public sealed class frmBaoCao : Form
    {
        private readonly TaiKhoan nguoiDung;
        private readonly BaoCaoDAL dal = new BaoCaoDAL();
        private readonly Label lblKhachHang = new Label();
        private readonly Label lblTaiKhoan = new Label();
        private readonly Label lblSoDu = new Label();
        private readonly DataGridView dgvTheoLoai = new DataGridView();

        public frmBaoCao() : this(null) { }

        public frmBaoCao(TaiKhoan taiKhoan)
        {
            nguoiDung = taiKhoan;
            DungGiaoDien();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (nguoiDung == null || !nguoiDung.LaAdmin)
            {
                Ui.Warn("Chỉ quản trị viên mới được xem báo cáo toàn hệ thống.");
                Close();
                return;
            }
            TaiBaoCao();
        }

        private void DungGiaoDien()
        {
            Text = "Báo cáo hệ thống";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(760, 500);
            ClientSize = new Size(920, 590);
            Font = new Font("Segoe UI", 10F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(0, 90, 158)
            };
            header.Controls.Add(new Label
            {
                Text = "BÁO CÁO TỔNG QUAN",
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 14, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            });

            FlowLayoutPanel the = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 130,
                Padding = new Padding(14, 12, 10, 10),
                BackColor = Color.WhiteSmoke,
                WrapContents = false
            };
            the.Controls.Add(TaoThe("Tổng số khách hàng", lblKhachHang));
            the.Controls.Add(TaoThe("Tổng số tài khoản", lblTaiKhoan));
            the.Controls.Add(TaoThe("Tổng số dư toàn hệ thống", lblSoDu));

            Panel thanhTieuDe = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                Padding = new Padding(16, 10, 0, 0),
                BackColor = Color.White
            };
            thanhTieuDe.Controls.Add(new Label
            {
                Text = "Số tài khoản và số dư theo loại",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            });

            dgvTheoLoai.Dock = DockStyle.Fill;
            dgvTheoLoai.ReadOnly = true;
            dgvTheoLoai.AllowUserToAddRows = false;
            dgvTheoLoai.AllowUserToDeleteRows = false;
            dgvTheoLoai.RowHeadersVisible = false;
            dgvTheoLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheoLoai.MultiSelect = false;
            dgvTheoLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoLoai.BackgroundColor = Color.White;
            dgvTheoLoai.EnableHeadersVisualStyles = false;
            dgvTheoLoai.ColumnHeadersHeight = 36;
            dgvTheoLoai.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 90, 158);
            dgvTheoLoai.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTheoLoai.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvTheoLoai.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 246, 252);
            dgvTheoLoai.CellFormatting += dgvTheoLoai_CellFormatting;

            Button btnLamMoi = new Button
            {
                Text = "Làm mới báo cáo",
                Dock = DockStyle.Bottom,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 90, 158),
                ForeColor = Color.White
            };
            btnLamMoi.Click += delegate { TaiBaoCao(); };

            Controls.Add(dgvTheoLoai);
            Controls.Add(btnLamMoi);
            Controls.Add(thanhTieuDe);
            Controls.Add(the);
            Controls.Add(header);
        }

        private static Panel TaoThe(string tieuDe, Label giaTri)
        {
            Panel panel = new Panel
            {
                Width = 275,
                Height = 96,
                Margin = new Padding(0, 0, 12, 0),
                Padding = new Padding(14),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Label nhan = new Label
            {
                Text = tieuDe,
                Dock = DockStyle.Top,
                Height = 28,
                ForeColor = Color.DimGray
            };
            giaTri.Dock = DockStyle.Fill;
            giaTri.Text = "—";
            giaTri.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            giaTri.ForeColor = Color.FromArgb(0, 90, 158);
            giaTri.TextAlign = ContentAlignment.MiddleLeft;
            panel.Controls.Add(giaTri);
            panel.Controls.Add(nhan);
            return panel;
        }

        private void TaiBaoCao()
        {
            try
            {
                DataTable tongQuan = dal.LayTongQuan();
                if (tongQuan.Rows.Count > 0)
                {
                    DataRow row = tongQuan.Rows[0];
                    lblKhachHang.Text = Convert.ToInt64(row["TongKhachHang"]).ToString("N0", Ui.Vietnamese);
                    lblTaiKhoan.Text = Convert.ToInt64(row["TongTaiKhoan"]).ToString("N0", Ui.Vietnamese);
                    lblSoDu.Text = Ui.Money(Convert.ToDecimal(row["TongSoDu"]));
                }

                dgvTheoLoai.DataSource = dal.LayTaiKhoanTheoLoai();
                if (dgvTheoLoai.Columns.Count == 0) return;
                dgvTheoLoai.Columns["LoaiTK"].HeaderText = "Loại tài khoản";
                dgvTheoLoai.Columns["SoTaiKhoan"].HeaderText = "Số lượng";
                dgvTheoLoai.Columns["TongSoDu"].HeaderText = "Tổng số dư";
                dgvTheoLoai.Columns["TongSoDu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            catch (Exception ex) { Ui.Error(ex); }
        }

        private void dgvTheoLoai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;
            string cot = dgvTheoLoai.Columns[e.ColumnIndex].Name;
            if (cot == "LoaiTK")
            {
                string loai = Convert.ToString(e.Value);
                e.Value = loai == "TietKiem" ? "Tiết kiệm" : "Thanh toán";
                e.FormattingApplied = true;
            }
            else if (cot == "TongSoDu")
            {
                e.Value = Ui.Money(Convert.ToDecimal(e.Value));
                e.FormattingApplied = true;
            }
            else if (cot == "SoTaiKhoan")
            {
                e.Value = Convert.ToInt64(e.Value).ToString("N0", Ui.Vietnamese);
                e.FormattingApplied = true;
            }
        }
    }
}

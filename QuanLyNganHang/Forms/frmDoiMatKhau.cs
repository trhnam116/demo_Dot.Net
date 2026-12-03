using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyNganHang.DAL;
using QuanLyNganHang.Entities;
using QuanLyNganHang.Helpers;

namespace QuanLyNganHang.Forms
{
    /// <summary>Cho người dùng đã đăng nhập tự đổi mật khẩu của mình.</summary>
    public sealed class frmDoiMatKhau : Form
    {
        private readonly TaiKhoan nguoiDung;
        private readonly TextBox txtMatKhauCu = new TextBox();
        private readonly TextBox txtMatKhauMoi = new TextBox();
        private readonly TextBox txtXacNhan = new TextBox();

        public frmDoiMatKhau() : this(null) { }

        public frmDoiMatKhau(TaiKhoan taiKhoan)
        {
            nguoiDung = taiKhoan;
            DungGiaoDien();
        }

        private void DungGiaoDien()
        {
            Text = "Đổi mật khẩu";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(500, 270);
            Font = new Font("Segoe UI", 10F);

            TableLayoutPanel bang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 2,
                RowCount = 4
            };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 3; i++) bang.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            CauHinhMatKhau(txtMatKhauCu);
            CauHinhMatKhau(txtMatKhauMoi);
            CauHinhMatKhau(txtXacNhan);
            ThemTruong(bang, "Mật khẩu hiện tại:", txtMatKhauCu, 0);
            ThemTruong(bang, "Mật khẩu mới:", txtMatKhauMoi, 1);
            ThemTruong(bang, "Nhập lại mật khẩu:", txtXacNhan, 2);

            FlowLayoutPanel nut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            Button btnLuu = new Button { Text = "Đổi mật khẩu", Width = 120, Height = 34 };
            Button btnHuy = new Button { Text = "Hủy", Width = 86, Height = 34, DialogResult = DialogResult.Cancel };
            btnLuu.Click += btnLuu_Click;
            nut.Controls.Add(btnLuu);
            nut.Controls.Add(btnHuy);
            bang.Controls.Add(nut, 0, 3);
            bang.SetColumnSpan(nut, 2);
            Controls.Add(bang);
            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }

        private static void CauHinhMatKhau(TextBox textBox)
        {
            textBox.Dock = DockStyle.Fill;
            textBox.PasswordChar = '●';
            textBox.MaxLength = 64;
        }

        private static void ThemTruong(TableLayoutPanel bang, string nhan, Control dieuKhien, int row)
        {
            bang.Controls.Add(new Label
            {
                Text = nhan,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, row);
            bang.Controls.Add(dieuKhien, 1, row);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (nguoiDung == null)
            {
                Ui.Warn("Không xác định được tài khoản đang đăng nhập.");
                return;
            }
            if (!Validator.MatKhauHopLe(txtMatKhauMoi.Text))
            {
                Ui.Warn("Mật khẩu mới cần có 6–64 ký tự, không chứa dấu chấm phẩy hoặc xuống dòng.");
                txtMatKhauMoi.Focus();
                return;
            }
            if (txtMatKhauMoi.Text != txtXacNhan.Text)
            {
                Ui.Warn("Nhập lại mật khẩu không khớp.");
                txtXacNhan.Focus();
                return;
            }

            try
            {
                new TaiKhoanDAL().DoiMatKhau(
                    nguoiDung.MaTaiKhoan, txtMatKhauCu.Text, txtMatKhauMoi.Text);
                Ui.Info("Đã đổi mật khẩu.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { Ui.Error(ex); }
        }
    }
}

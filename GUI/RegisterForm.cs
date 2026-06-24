using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class RegisterForm : Form
    {
        private readonly TaiKhoanBUS bus = new TaiKhoanBUS();
        private TextBox txtUser = UiHelper.CreateTextBox();
        private TextBox txtPassword = UiHelper.CreateTextBox();
        private TextBox txtConfirmPassword = UiHelper.CreateTextBox();

        public RegisterForm()
        {
            Text = "Dang ky tai khoan";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(430, 390);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            BuildLayout();
        }

        private void BuildLayout()
        {
            Label title = new Label
            {
                Text = "DANG KY TAI KHOAN",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = UiHelper.PrimaryDark,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Label userLabel = UiHelper.CreateLabel("Ten dang nhap");
            userLabel.Location = new Point(55, 90);
            txtUser.Location = new Point(55, 118);
            txtUser.Width = 310;

            Label passwordLabel = UiHelper.CreateLabel("Mat khau");
            passwordLabel.Location = new Point(55, 153);
            txtPassword.Location = new Point(55, 181);
            txtPassword.Width = 310;
            txtPassword.PasswordChar = '*';

            Label confirmLabel = UiHelper.CreateLabel("Nhap lai mat khau");
            confirmLabel.Location = new Point(55, 216);
            txtConfirmPassword.Location = new Point(55, 244);
            txtConfirmPassword.Width = 310;
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.KeyDown += TxtConfirmPassword_KeyDown;

            Button btnRegister = UiHelper.CreateButton("Dang ky");
            btnRegister.Location = new Point(55, 293);
            btnRegister.Width = 148;
            btnRegister.Click += BtnRegister_Click;

            Button btnBack = UiHelper.CreateButton("Quay lai");
            btnBack.Location = new Point(217, 293);
            btnBack.Width = 148;
            btnBack.BackColor = Color.FromArgb(100, 116, 139);
            btnBack.Click += BtnBack_Click;

            Label note = new Label
            {
                Text = "Tai khoan moi mac dinh co vai tro User.",
                Location = new Point(55, 340),
                Width = 310,
                ForeColor = Color.DimGray
            };

            Controls.AddRange(new Control[]
            {
                title, userLabel, txtUser, passwordLabel, txtPassword,
                confirmLabel, txtConfirmPassword, btnRegister, btnBack, note
            });
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                bus.Register(txtUser.Text, txtPassword.Text, txtConfirmPassword.Text);
                MessageBox.Show("Dang ky tai khoan thanh cong. Ban co the dang nhap.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TxtConfirmPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnRegister_Click(sender, EventArgs.Empty);
            }
        }
    }
}

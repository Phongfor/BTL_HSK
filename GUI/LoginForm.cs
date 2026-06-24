using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyLichHoc.BUS;

namespace QuanLyLichHoc.GUI
{
    public class LoginForm : Form
    {
        private readonly TaiKhoanBUS bus = new TaiKhoanBUS();
        private TextBox txtUser = UiHelper.CreateTextBox();
        private TextBox txtPassword = UiHelper.CreateTextBox();

        public LoginForm()
        {
            Text = "Dang nhap";
            StartPosition = FormStartPosition.CenterScreen;
            Size = new Size(430, 380);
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
                Text = "QUAN LY LICH HOC",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = UiHelper.PrimaryDark,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80
            };

            Label userLabel = UiHelper.CreateLabel("Ten dang nhap");
            userLabel.Location = new Point(55, 100);
            txtUser.Location = new Point(55, 128);
            txtUser.Width = 310;

            Label passwordLabel = UiHelper.CreateLabel("Mat khau");
            passwordLabel.Location = new Point(55, 165);
            txtPassword.Location = new Point(55, 193);
            txtPassword.Width = 310;
            txtPassword.PasswordChar = '*';
            txtPassword.KeyDown += TxtPassword_KeyDown;

            Button btnLogin = UiHelper.CreateButton("Dang nhap");
            btnLogin.Location = new Point(55, 240);
            btnLogin.Width = 310;
            btnLogin.Click += BtnLogin_Click;

            Button btnRegister = UiHelper.CreateButton("Dang ky");
            btnRegister.Location = new Point(55, 292);
            btnRegister.Width = 310;
            btnRegister.BackColor = Color.FromArgb(22, 163, 74);
            btnRegister.Click += BtnRegister_Click;

            Controls.AddRange(new Control[] { title, userLabel, txtUser, passwordLabel, txtPassword, btnLogin, btnRegister });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                DataRow account = bus.Login(txtUser.Text, txtPassword.Text);
                if (account == null)
                {
                    MessageBox.Show("Sai ten dang nhap hoac mat khau.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Hide();
                MainForm mainForm = new MainForm(account["TenDangNhap"].ToString(), account["VaiTro"].ToString());
                mainForm.FormClosed += delegate { Close(); };
                mainForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Loi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnLogin_Click(sender, EventArgs.Empty);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm registerForm = new RegisterForm())
            {
                registerForm.ShowDialog(this);
            }
        }
    }
}

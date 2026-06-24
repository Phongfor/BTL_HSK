using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyLichHoc.GUI
{
    public class MainForm : Form
    {
        private readonly string vaiTro;
        private Panel contentPanel = new Panel();

        public MainForm(string tenDangNhap, string vaiTro)
        {
            this.vaiTro = vaiTro;
            Text = "Quan Ly Lich Hoc";
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1000, 650);
            Font = new Font("Segoe UI", 10F);
            BuildLayout(tenDangNhap);
            OpenChild(new ThoiKhoaBieuForm(CanEdit()));
        }

        private void BuildLayout(string tenDangNhap)
        {
            Panel sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = UiHelper.PrimaryDark
            };

            Label title = new Label
            {
                Text = "QL LICH HOC",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 72,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidebar.Controls.Add(title);

            AddMenuButton(sidebar, "Thoi khoa bieu", delegate { OpenChild(new ThoiKhoaBieuForm(CanEdit())); });
            AddMenuButton(sidebar, "TKB dang luoi", delegate { OpenChild(new ThoiKhoaBieuLuoiForm()); });
            AddMenuButton(sidebar, "Bao cao", delegate { OpenChild(new BaoCaoForm()); });
            AddMenuButton(sidebar, "Mon hoc", delegate { OpenChild(new MonHocForm()); });
            AddMenuButton(sidebar, "Giang vien", delegate { OpenChild(new GiangVienForm()); });
            AddMenuButton(sidebar, "Lop hoc", delegate { OpenChild(new LopHocForm()); });
            AddMenuButton(sidebar, "Phong hoc", delegate { OpenChild(new PhongHocForm()); });

            Label account = new Label
            {
                Text = tenDangNhap + " - " + vaiTro,
                Dock = DockStyle.Bottom,
                ForeColor = Color.White,
                Height = 45,
                TextAlign = ContentAlignment.MiddleCenter
            };
            sidebar.Controls.Add(account);

            Button logout = CreateMenuButton("Dang xuat");
            logout.Dock = DockStyle.Bottom;
            logout.Click += Logout_Click;
            sidebar.Controls.Add(logout);

            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = UiHelper.Light;
            Controls.Add(contentPanel);
            Controls.Add(sidebar);
        }

        private void AddMenuButton(Panel sidebar, string text, EventHandler click)
        {
            Button button = CreateMenuButton(text);
            button.Click += click;
            sidebar.Controls.Add(button);
            button.BringToFront();
        }

        private Button CreateMenuButton(string text)
        {
            Button button = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 48,
                FlatStyle = FlatStyle.Flat,
                BackColor = UiHelper.PrimaryDark,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(24, 0, 0, 0),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = UiHelper.Primary;
            return button;
        }

        private void OpenChild(Form child)
        {
            if (!CanEdit()
                && !(child is ThoiKhoaBieuForm)
                && !(child is ThoiKhoaBieuLuoiForm)
                && !(child is BaoCaoForm))
            {
                MessageBox.Show("Tai khoan User chi duoc xem va tim kiem thoi khoa bieu.", "Phan quyen", MessageBoxButtons.OK, MessageBoxIcon.Information);
                child.Dispose();
                return;
            }

            contentPanel.Controls.Clear();
            child.TopLevel = false;
            child.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(child);
            child.Show();
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool CanEdit()
        {
            return string.Equals(vaiTro, "Admin", StringComparison.OrdinalIgnoreCase);
        }
    }
}

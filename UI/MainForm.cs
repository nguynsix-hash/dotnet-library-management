using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Domain.Entities.User _currentUser;

        public MainForm(IServiceProvider serviceProvider, Domain.Entities.User currentUser)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _currentUser = currentUser;

            ApplyAuthorization();
        }

        private void ApplyAuthorization()
        {
            // Nếu không phải Admin, ẩn menu Quản lý Nhân viên
            if (_currentUser.Role != "Admin")
            {
                itemUser.Visible = false; // Ẩn menu Nhân viên
            }

            this.Text = $"Quản Lý Thư Viện ({_currentUser.Role}: {_currentUser.FullName})";
        }

        // Hàm Generic mở Form con
        private void OpenForm<T>() where T : Form
        {
            // 1. Kiểm tra xem Form đã mở chưa
            foreach (Form f in this.MdiChildren)
            {
                if (f is T)
                {
                    f.Activate(); // Nếu mở rồi thì focus vào nó
                    return;
                }
            }

            // 2. Nếu chưa, nhờ DI tạo form mới
            var form = _serviceProvider.GetRequiredService<T>();

            // XỬ LÝ PHÂN QUYỀN
            if (form is IAuthorizableForm authForm)
            {
                authForm.ApplyRole(_currentUser.Role);
            }

            form.MdiParent = this; // Gắn vào Main
            form.Show();
        }

        private void itemExit_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        private void itemLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Retry; // Mã đặc biệt báo cho Program.cs biết cần quay lại Login
                this.Close();
            }
        }

        private void itemBook_Click(object sender, EventArgs e)
        {
            OpenForm<FormBook>();
        }

        private void itemCategory_Click(object sender, EventArgs e)
        {
            OpenForm<FormCategory>();
        }

        private void itemAuthor_Click(object sender, EventArgs e)
        {
            OpenForm<FormAuthor>();
        }

        private void itemMember_Click(object sender, EventArgs e)
        {
            OpenForm<FormMember>();
        }

        private void itemUser_Click(object sender, EventArgs e)
        {
            OpenForm<FormUser>();
        }

        private void itemBorrow_Click(object sender, EventArgs e)
        {
            OpenForm<FormBorrow>();
        }

        private void itemChangePassword_Click(object sender, EventArgs e)
        {
            using (var form = new FormChangePassword(_serviceProvider, _currentUser))
            {
                form.ShowDialog();
            }
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm<FormDashboard>();
        }
    }
}
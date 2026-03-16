using Application.Interfaces;
using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;

namespace UI
{
    public partial class FormChangePassword : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly User _currentUser;

        public FormChangePassword(IServiceProvider serviceProvider, User currentUser)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
            _currentUser = currentUser;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // Validate đầu vào
            if (string.IsNullOrWhiteSpace(txtOldPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hiện tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOldPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            if (txtNewPassword.Text.Length < 4)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 4 ký tự!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var userService = scope.ServiceProvider.GetRequiredService<IUserService>();

                    // Lấy thông tin user mới nhất từ DB để xác thực mật khẩu cũ
                    var userFromDb = await userService.GetUserByIdAsync(_currentUser.Id);
                    if (userFromDb == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin người dùng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Kiểm tra mật khẩu cũ
                    if (userFromDb.Password != txtOldPassword.Text)
                    {
                        MessageBox.Show("Mật khẩu hiện tại không đúng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtOldPassword.Focus();
                        txtOldPassword.SelectAll();
                        return;
                    }

                    // Cập nhật mật khẩu mới
                    userFromDb.Password = txtNewPassword.Text;
                    await userService.UpdateUserAsync(userFromDb);

                    // Cập nhật lại object currentUser trong bộ nhớ
                    _currentUser.Password = txtNewPassword.Text;

                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

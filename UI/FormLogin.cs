using Application.Interfaces;
using Domain.Entities;
using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace UI
{
    public partial class FormLogin : Form
    {
        private readonly IAuthService _authService;
        private readonly IServiceProvider _serviceProvider;

        // Lưu thông tin user đang đăng nhập để truyền sang Main
        public User? LoggedInUser { get; private set; }

        public FormLogin(IAuthService authService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _authService = authService;
            _serviceProvider = serviceProvider;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnLogin.Enabled = false; // Chặn double click
                btnLogin.Text = "Đang xử lý...";

                var loginDto = new Application.DTOs.LoginRequestDto
                {
                    Username = username,
                    Password = password
                };

                var user = await _authService.LoginAsync(loginDto);

                if (user != null)
                {
                    LoggedInUser = user;
                    this.DialogResult = DialogResult.OK; // Báo cho Program biết là OK rồi
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Đăng nhập";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }
    }
}

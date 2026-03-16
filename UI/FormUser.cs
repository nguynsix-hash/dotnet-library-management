using Application.DTOs;
using Application.Interfaces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormUser : Form, IAuthorizableForm
    {
        private readonly IUserService _userService;
        private int _selectedId = 0;

        public void ApplyRole(string role)
        {
            // Form này User thường không bao giờ vào được (đã ẩn ở Main), nhưng chặn thêm cho chắc
            if (role != "Admin")
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
                grpInput.Enabled = false; // Chặn luôn nhập liệu
            }
        }

        public FormUser(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadData();
        }

        private async Task LoadData()
        {
            var list = await _userService.GetAllUsersAsync();
            dgvUsers.DataSource = list;

            if (dgvUsers.Columns["Id"] != null)
            {
                dgvUsers.Columns["Id"].HeaderText = "ID";
                dgvUsers.Columns["Id"].Width = 50;
                dgvUsers.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvUsers.Columns["Username"] != null) dgvUsers.Columns["Username"].HeaderText = "Tài khoản";
            if (dgvUsers.Columns["Password"] != null) dgvUsers.Columns["Password"].HeaderText = "Mật khẩu"; // Có thể ẩn đi nếu muốn
            if (dgvUsers.Columns["FullName"] != null)
            {
                dgvUsers.Columns["FullName"].HeaderText = "Họ Tên";
                dgvUsers.Columns["FullName"].Width = 200;
            }
            if (dgvUsers.Columns["Role"] != null) dgvUsers.Columns["Role"].HeaderText = "Quyền";
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedId);

                txtUsername.Text = row.Cells["Username"].Value?.ToString();
                txtPassword.Text = row.Cells["Password"].Value?.ToString();
                txtFullName.Text = row.Cells["FullName"].Value?.ToString();

                string role = row.Cells["Role"].Value?.ToString();
                if (!string.IsNullOrEmpty(role)) cboRole.SelectedItem = role;
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new UserDto
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text,
                    Role = cboRole.SelectedItem.ToString()
                };

                await _userService.AddUserAsync(dto);
                MessageBox.Show("Thêm thành công!");
                await LoadData();
                ClearInput();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            try
            {
                var dto = new UserDto
                {
                    Id = _selectedId,
                    Username = txtUsername.Text,
                    Password = txtPassword.Text,
                    FullName = txtFullName.Text,
                    Role = cboRole.SelectedItem.ToString()
                };

                await _userService.UpdateUserAsync(dto);
                MessageBox.Show("Cập nhật thành công!");
                await LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            if (MessageBox.Show($"Bạn có chắc muốn xóa nhân viên {_selectedId}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _userService.DeleteUserAsync(_selectedId);
                MessageBox.Show("Xóa thành công!");
                await LoadData();
                ClearInput();
            }
        }

        private void ClearInput()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtFullName.Text = "";
            cboRole.SelectedIndex = 1;
            _selectedId = 0;
            txtUsername.Focus();
        }
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadData();
            ClearInput();
        }
    }
}
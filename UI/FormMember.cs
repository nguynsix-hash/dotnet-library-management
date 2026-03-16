using Application.DTOs;
using Application.Interfaces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace UI
{
    public partial class FormMember : Form, IAuthorizableForm
    {
        private readonly IMemberService _memberService;
        private int _selectedId = 0;

        public void ApplyRole(string role)
        {
            // Độc giả thì Nhân viên cũng được thêm, nên chỉ chặn Xóa/Sửa nếu cần
            
            if (role != "Admin")
            {
                btnAdd.Enabled = true; // Nhân viên vẫn cần thêm độc giả mới để cho mượn
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        public FormMember(IMemberService memberService)
        {
            InitializeComponent();
            _memberService = memberService;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadData();
        }

        private async Task LoadData()
        {
            var list = await _memberService.GetAllMembersAsync();
            dgvMembers.DataSource = list;

            if (dgvMembers.Columns["Id"] != null)
            {
                dgvMembers.Columns["Id"].HeaderText = "Mã ĐG";
                dgvMembers.Columns["Id"].Width = 60;
                dgvMembers.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvMembers.Columns["FullName"] != null)
            {
                dgvMembers.Columns["FullName"].HeaderText = "Họ Tên";
                dgvMembers.Columns["FullName"].Width = 200;
            }
            if (dgvMembers.Columns["Phone"] != null) dgvMembers.Columns["Phone"].HeaderText = "Điện Thoại";
            if (dgvMembers.Columns["Email"] != null) dgvMembers.Columns["Email"].HeaderText = "Email";
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvMembers.Rows[e.RowIndex];
                int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedId);

                txtName.Text = row.Cells["FullName"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
                txtPhone.Text = row.Cells["PhoneNumber"].Value?.ToString();
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Email không hợp lệ! Vui lòng nhập đúng định dạng (vd: user@example.com)", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }
                if (!IsValidPhoneNumber(txtPhone.Text))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ! Chỉ nhập số (10-11 số).", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPhone.Focus();
                    return;
                }

                var dto = new MemberDto
                {
                    FullName = txtName.Text,
                    Email = txtEmail.Text,
                    PhoneNumber = txtPhone.Text
                };

                await _memberService.AddMemberAsync(dto);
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
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!IsValidEmail(txtEmail.Text))
                {
                    MessageBox.Show("Email không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (!IsValidPhoneNumber(txtPhone.Text))
                {
                    MessageBox.Show("SĐT không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new MemberDto
                {
                    Id = _selectedId,
                    FullName = txtName.Text,
                    Email = txtEmail.Text,
                    PhoneNumber = txtPhone.Text
                };

                await _memberService.UpdateMemberAsync(dto);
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
            if (MessageBox.Show($"Bạn có chắc muốn xóa độc giả ID {_selectedId}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _memberService.DeleteMemberAsync(_selectedId);
                MessageBox.Show("Xóa thành công!");
                await LoadData();
                ClearInput();
            }
        }

        private void ClearInput()
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            _selectedId = 0;
            txtName.Focus();
        }
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadData();
            ClearInput();
        }

        // --- VALIDATION HELPERS ---
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            // Regex check format email 
            return Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$");
        }

        private bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return false;
            // Chỉ chấp nhận số, độ dài 10-11 ký tự
            return Regex.IsMatch(phone, @"^[0-9]{10,11}$");
        }
    }
}
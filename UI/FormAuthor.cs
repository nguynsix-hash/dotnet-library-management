using Application.DTOs;
using Application.Interfaces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormAuthor : Form, IAuthorizableForm
    {
        private readonly IAuthorService _authorService;
        private int _selectedId = 0;

        public void ApplyRole(string role)
        {
            if (role != "Admin")
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        public FormAuthor(IAuthorService authorService)
        {
            InitializeComponent();
            _authorService = authorService;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadData();
        }

        private async Task LoadData()
        {
            var list = await _authorService.GetAllAuthorsAsync();
            dgvAuthors.DataSource = list;

            if (dgvAuthors.Columns["Id"] != null)
            {
                dgvAuthors.Columns["Id"].HeaderText = "Mã TG";
                dgvAuthors.Columns["Id"].Width = 60;
                dgvAuthors.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvAuthors.Columns["FullName"] != null)
            {
                dgvAuthors.Columns["FullName"].HeaderText = "Họ Tên";
                dgvAuthors.Columns["FullName"].Width = 200;
            }
            if (dgvAuthors.Columns["Bio"] != null)
            {
                dgvAuthors.Columns["Bio"].HeaderText = "Tiểu Sử";
            }
        }

        private void dgvAuthors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAuthors.Rows[e.RowIndex];
                int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedId);
                txtName.Text = row.Cells["FullName"].Value?.ToString();
                txtBio.Text = row.Cells["Bio"].Value?.ToString();
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên tác giả!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new AuthorDto
                {
                    FullName = txtName.Text,
                    Bio = txtBio.Text
                };

                await _authorService.AddAuthorAsync(dto);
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
                var dto = new AuthorDto
                {
                    Id = _selectedId,
                    FullName = txtName.Text,
                    Bio = txtBio.Text
                };

                await _authorService.UpdateAuthorAsync(dto);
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
            if (MessageBox.Show($"Bạn có chắc muốn xóa tác giả ID {_selectedId}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _authorService.DeleteAuthorAsync(_selectedId);
                MessageBox.Show("Xóa thành công!");
                await LoadData();
                ClearInput();
            }
        }

        private void ClearInput()
        {
            txtName.Text = "";
            txtBio.Text = "";
            _selectedId = 0;
            txtName.Focus();
        }
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadData();
            ClearInput();
        }
    }
}
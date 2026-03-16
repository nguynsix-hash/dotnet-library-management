using Application.DTOs;
using Application.Interfaces;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormCategory : Form, IAuthorizableForm
    {
        private readonly ICategoryService _categoryService;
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

        public FormCategory(ICategoryService categoryService)
        {
            InitializeComponent();
            _categoryService = categoryService;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadData();
        }

        private async Task LoadData()
        {
            var list = await _categoryService.GetAllCategoriesAsync();
            dgvCategories.DataSource = list;

            // Đổi tên cột hiển thị
            if (dgvCategories.Columns["Id"] != null)
            {
                dgvCategories.Columns["Id"].HeaderText = "Mã Loại";
                dgvCategories.Columns["Id"].Width = 80;
            }
            if (dgvCategories.Columns["Name"] != null)
            {
                dgvCategories.Columns["Name"].HeaderText = "Tên Thể Loại";
            }
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCategories.Rows[e.RowIndex];
                int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedId);
                txtName.Text = row.Cells["Name"].Value?.ToString();
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên thể loại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new CategoryDto { Name = txtName.Text };
                await _categoryService.AddCategoryAsync(dto);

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
                var dto = new CategoryDto { Id = _selectedId, Name = txtName.Text };
                await _categoryService.UpdateCategoryAsync(dto);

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
            if (MessageBox.Show($"Bạn có chắc muốn xóa loại ID {_selectedId}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                await _categoryService.DeleteCategoryAsync(_selectedId);
                MessageBox.Show("Xóa thành công!");
                await LoadData();
                ClearInput();
            }
        }

        private void ClearInput()
        {
            txtName.Text = "";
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
using Application.DTOs;
using Application.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBook : Form, IAuthorizableForm
    {
        private readonly IBookService _bookService;
        private readonly ICategoryService _categoryService;
        private readonly IAuthorService _authorService;
        private readonly IExcelService _excelService; // Thêm Service Excel
        private int _selectedId = 0;

        // === BIẾN PHÂN TRANG ===
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;
        private int _totalCount = 0;
        private bool _isLoading = false; // Flag ngăn event chạy khi đang load

        public void ApplyRole(string role)
        {
            // Nếu không phải Admin thì khóa các nút chức năng
            if (role != "Admin")
            {
                btnAdd.Enabled = false;
                btnEdit.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        
        // Constructor nhận thêm Excel Service
        public FormBook(IBookService bookService,
                        ICategoryService categoryService,
                        IAuthorService authorService,
                        IExcelService excelService)
        {
            InitializeComponent();
            _bookService = bookService;
            _categoryService = categoryService;
            _authorService = authorService;
            _excelService = excelService;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _isLoading = true; // Bắt đầu loading

            await LoadComboboxData(); // Tải dữ liệu cho Combo trước

            // Khởi tạo PageSize ComboBox
            cboPageSize.SelectedIndex = 1; // Mặc định 10

            await LoadPagedData();        // Load dữ liệu phân trang

            _isLoading = false; // Kết thúc loading
        }

        private async Task LoadComboboxData()
        {
            // 1. Load Categories
            var categories = await _categoryService.GetAllCategoriesAsync();
            cboCategory.DataSource = categories;
            cboCategory.DisplayMember = "Name";
            cboCategory.ValueMember = "Id";

            // 2. Load Authors
            var authors = await _authorService.GetAllAuthorsAsync();
            cboAuthor.DataSource = authors;
            cboAuthor.DisplayMember = "FullName";
            cboAuthor.ValueMember = "Id";
        }

        private async Task LoadData()
        {
            var books = await _bookService.GetAllBooksAsync();
            dgvBooks.DataSource = books;
            FormatDataGridView();
        }

        // === LOAD DỮ LIỆU PHÂN TRANG ===
        private async Task LoadPagedData()
        {
            var (books, totalCount) = await _bookService.GetBooksPagedAsync(_currentPage, _pageSize);
            dgvBooks.DataSource = books.ToList();

            _totalCount = totalCount;
            _totalPages = (int)Math.Ceiling((double)totalCount / _pageSize);
            if (_totalPages < 1) _totalPages = 1;

            // Cập nhật label hiển thị
            lblPageInfo.Text = $"Trang {_currentPage}/{_totalPages} (Tổng: {_totalCount})";

            // Enable/Disable nút
            btnPrev.Enabled = _currentPage > 1;
            btnNext.Enabled = _currentPage < _totalPages;

            FormatDataGridView();
        }

        private void FormatDataGridView()
        {
            if (dgvBooks.Columns["Id"] != null)
            {
                dgvBooks.Columns["Id"].HeaderText = "Mã Sách";
                dgvBooks.Columns["Id"].Width = 60;
                dgvBooks.Columns["Id"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvBooks.Columns["Title"] != null)
            {
                dgvBooks.Columns["Title"].HeaderText = "Tên Sách";
                dgvBooks.Columns["Title"].Width = 200;
            }

            if (dgvBooks.Columns["ISBN"] != null) dgvBooks.Columns["ISBN"].HeaderText = "Mã ISBN";
            if (dgvBooks.Columns["YearPublished"] != null) dgvBooks.Columns["YearPublished"].HeaderText = "Năm XB";
            if (dgvBooks.Columns["Quantity"] != null) dgvBooks.Columns["Quantity"].HeaderText = "Số Lượng";
            if (dgvBooks.Columns["CategoryName"] != null) dgvBooks.Columns["CategoryName"].HeaderText = "Thể Loại";
            if (dgvBooks.Columns["AuthorName"] != null) dgvBooks.Columns["AuthorName"].HeaderText = "Tác Giả";

            // Ẩn các cột ID
            if (dgvBooks.Columns["CategoryId"] != null) dgvBooks.Columns["CategoryId"].Visible = false;
            if (dgvBooks.Columns["AuthorId"] != null) dgvBooks.Columns["AuthorId"].Visible = false;
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.RowIndex == -1) return;
                var row = dgvBooks.Rows[e.RowIndex];
                int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedId);

                txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? string.Empty;
                txtISBN.Text = row.Cells["ISBN"].Value?.ToString() ?? string.Empty;
                txtYear.Text = row.Cells["YearPublished"].Value?.ToString() ?? string.Empty;
                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? string.Empty;

                // Gán giá trị cho ComboBox (Tự động nhảy về đúng loại/tác giả)
                if (row.Cells["CategoryId"].Value != null)
                    cboCategory.SelectedValue = row.Cells["CategoryId"].Value;

                if (row.Cells["AuthorId"].Value != null)
                    cboAuthor.SelectedValue = row.Cells["AuthorId"].Value;
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate cơ bản
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sách!"); return;
                }
                if (cboCategory.SelectedValue == null || cboAuthor.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Thể loại và Tác giả!"); return;
                }

                var dto = new BookDto
                {
                    Title = txtTitle.Text,
                    ISBN = txtISBN.Text,
                    YearPublished = int.Parse(txtYear.Text),
                    Quantity = int.Parse(txtQuantity.Text),
                    CategoryId = Convert.ToInt32(cboCategory.SelectedValue),
                    AuthorId = Convert.ToInt32(cboAuthor.SelectedValue)
                };

                await _bookService.AddBookAsync(dto);
                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadPagedData();
                ClearInput();
            }
            catch (Exception ex)
            {
                var realError = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show("Lỗi chi tiết: " + realError, "Lỗi Nhập Liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedId == 0)
                {
                    MessageBox.Show("Vui lòng chọn sách cần sửa!", "Chưa chọn dòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var dto = new BookDto
                {
                    Id = _selectedId,
                    Title = txtTitle.Text,
                    ISBN = txtISBN.Text,
                    YearPublished = int.Parse(txtYear.Text),
                    Quantity = int.Parse(txtQuantity.Text),
                    CategoryId = Convert.ToInt32(cboCategory.SelectedValue),
                    AuthorId = Convert.ToInt32(cboAuthor.SelectedValue)
                };

                await _bookService.UpdateBookAsync(dto);
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadPagedData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa sách ID {_selectedId}?", "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                await _bookService.DeleteBookAsync(_selectedId);
                MessageBox.Show("Xóa thành công!");
                await LoadPagedData();
                ClearInput();
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            _currentPage = 1;
            await LoadPagedData();
            ClearInput();
        }

        private async void btnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "DanhSachBook.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var books = await _bookService.GetAllBooksAsync();
                        await _excelService.ExportBookListAsync(books.ToList(), sfd.FileName);
                        MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất file: " + ex.Message);
                    }
                }
            }
        }

        private void ClearInput()
        {
            txtTitle.Text = ""; txtISBN.Text = ""; txtYear.Text = ""; txtQuantity.Text = "";
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            if (cboAuthor.Items.Count > 0) cboAuthor.SelectedIndex = 0;
            _selectedId = 0;
            txtTitle.Focus();
        }

        // === CHỨC NĂNG TÌM KIẾM ===
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await PerformSearch();
        }

        private async void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Ngăn tiếng beep
                await PerformSearch();
            }
        }

        private async Task PerformSearch()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                // Nếu để trống thì load lại phân trang
                _currentPage = 1;
                await LoadPagedData();
            }
            else
            {
                var results = await _bookService.SearchBooksAsync(keyword);
                dgvBooks.DataSource = results.ToList();
                lblPageInfo.Text = $"Kết quả tìm kiếm: {results.Count()} sách";
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
            }
            ClearInput();
        }

        
        private async void btnPrev_Click(object sender, EventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                await LoadPagedData();
            }
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (_currentPage < _totalPages)
            {
                _currentPage++;
                await LoadPagedData();
            }
        }

        private async void cboPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Không chạy khi đang loading
            if (_isLoading) return;

            if (cboPageSize.SelectedItem != null && int.TryParse(cboPageSize.SelectedItem.ToString(), out int newSize))
            {
                _pageSize = newSize;
                _currentPage = 1; // Reset về trang 1
                await LoadPagedData();
            }
        }
    }
}

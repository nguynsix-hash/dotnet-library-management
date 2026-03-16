using Application.DTOs;
using Application.Interfaces;
using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UI
{
    public partial class FormBorrow : Form
    {
        private readonly IBorrowService _borrowService;
        private readonly IBookService _bookService;
        private readonly IMemberService _memberService;

        private int _selectedId = 0; // ID phiếu mượn đang chọn

        // === BIẾN PHÂN TRANG ===
        private int _currentPage = 1;
        private int _pageSize = 10;
        private int _totalPages = 1;
        private int _totalCount = 0;
        private bool _isLoading = false;

        // Inject đủ 3 Service cần thiết
        public FormBorrow(IBorrowService borrowService, IBookService bookService, IMemberService memberService)
        {
            InitializeComponent();
            _borrowService = borrowService;
            _bookService = bookService;
            _memberService = memberService;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            _isLoading = true;

            dtpDueDate.Value = DateTime.Now.AddDays(7); // Mặc định hẹn 7 ngày
            await LoadComboboxData();

            // Khởi tạo PageSize ComboBox
            cboPageSize.SelectedIndex = 1; // Mặc định 10

            await LoadPagedData();

            _isLoading = false;
        }

        // 1. Tải danh sách Sách và Độc giả vào ComboBox
        private async Task LoadComboboxData()
        {
            var books = await _bookService.GetAllBooksAsync();
            cboBook.DataSource = books;
            cboBook.DisplayMember = "Title";
            cboBook.ValueMember = "Id";

            var members = await _memberService.GetAllMembersAsync();
            cboMember.DataSource = members;
            cboMember.DisplayMember = "FullName";
            cboMember.ValueMember = "Id";
        }

        // === LOAD DỮ LIỆU PHÂN TRANG ===
        private async Task LoadPagedData()
        {
            var (records, totalCount) = await _borrowService.GetRecordsPagedAsync(_currentPage, _pageSize);
            dgvRecords.DataSource = records.ToList();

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
            if (dgvRecords.Columns["Id"] != null) dgvRecords.Columns["Id"].HeaderText = "Mã Phiếu";
            if (dgvRecords.Columns["BookTitle"] != null)
            {
                dgvRecords.Columns["BookTitle"].HeaderText = "Sách Mượn";
                dgvRecords.Columns["BookTitle"].Width = 200;
            }
            if (dgvRecords.Columns["MemberName"] != null)
            {
                dgvRecords.Columns["MemberName"].HeaderText = "Người Mượn";
                dgvRecords.Columns["MemberName"].Width = 150;
            }
            if (dgvRecords.Columns["BorrowDate"] != null) dgvRecords.Columns["BorrowDate"].HeaderText = "Ngày Mượn";
            if (dgvRecords.Columns["DueDate"] != null) dgvRecords.Columns["DueDate"].HeaderText = "Hẹn Trả";
            if (dgvRecords.Columns["ReturnDate"] != null) dgvRecords.Columns["ReturnDate"].HeaderText = "Ngày Trả";
            if (dgvRecords.Columns["Status"] != null) dgvRecords.Columns["Status"].HeaderText = "Trạng Thái";

            // Ẩn cột ID phụ
            if (dgvRecords.Columns["BookId"] != null) dgvRecords.Columns["BookId"].Visible = false;
            if (dgvRecords.Columns["MemberId"] != null) dgvRecords.Columns["MemberId"].Visible = false;

            // Tô màu dòng đã trả/chưa trả
            foreach (DataGridViewRow row in dgvRecords.Rows)
            {
                var status = row.Cells["Status"].Value?.ToString();
                if (status == "Returned") row.DefaultCellStyle.BackColor = Color.LightGray;
            }
        }

        private void dgvRecords_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvRecords.Rows[e.RowIndex];
                int.TryParse(row.Cells["Id"].Value?.ToString(), out _selectedId);
            }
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
                e.SuppressKeyPress = true;
                await PerformSearch();
            }
        }

        private async Task PerformSearch()
        {
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                _currentPage = 1;
                await LoadPagedData();
            }
            else
            {
                var results = await _borrowService.SearchRecordsAsync(keyword);
                dgvRecords.DataSource = results.ToList();
                lblPageInfo.Text = $"Kết quả tìm kiếm: {results.Count()} phiếu";
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
                FormatDataGridView();
            }
        }

        // === CHỨC NĂNG PHÂN TRANG ===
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
            if (_isLoading) return;

            if (cboPageSize.SelectedItem != null && int.TryParse(cboPageSize.SelectedItem.ToString(), out int newSize))
            {
                _pageSize = newSize;
                _currentPage = 1;
                await LoadPagedData();
            }
        }

        // === XỬ LÝ MƯỢN ===
        private async void btnBorrow_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboBook.SelectedValue == null || cboMember.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn Sách và Độc giả!"); return;
                }

                var dto = new BorrowRecordDto
                {
                    BookId = Convert.ToInt32(cboBook.SelectedValue),
                    MemberId = Convert.ToInt32(cboMember.SelectedValue),
                    DueDate = dtpDueDate.Value
                };

                var result = await _borrowService.BorrowBookAsync(dto);

                if (result == "Thành công")
                {
                    MessageBox.Show("Mượn sách thành công!");
                    await LoadPagedData();
                }
                else
                {
                    MessageBox.Show("Lỗi: " + result, "Không thể mượn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        // === XỬ LÝ TRẢ ===
        private async void btnReturn_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu mượn cần trả trong bảng!", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận trả sách cho phiếu ID {_selectedId}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var result = await _borrowService.ReturnBookAsync(_selectedId);

                if (result == "Thành công")
                {
                    MessageBox.Show("Trả sách thành công!");
                    await LoadPagedData();
                    _selectedId = 0;
                }
                else
                {
                    MessageBox.Show("Lỗi: " + result);
                }
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            _currentPage = 1;
            await LoadPagedData();
            await LoadComboboxData();
        }
    }
}
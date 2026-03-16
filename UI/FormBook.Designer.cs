namespace UI
{
    partial class FormBook
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.TextBox txtTitle, txtISBN, txtYear, txtQuantity;
        private System.Windows.Forms.ComboBox cboCategory, cboAuthor;
        private System.Windows.Forms.Label lblTitle, lblISBN, lblYear, lblQuantity, lblCatId, lblAuthId;
        private System.Windows.Forms.Button btnAdd, btnEdit, btnDelete, btnRefresh, btnExport;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Panel pnlButtons;
        // Search controls
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        // Paging controls
        private System.Windows.Forms.Panel pnlPaging;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.ComboBox cboPageSize;
        private System.Windows.Forms.Label lblPageSize;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvBooks = new DataGridView();
            grpInput = new GroupBox();
            txtTitle = new TextBox();
            lblTitle = new Label();
            txtISBN = new TextBox();
            lblISBN = new Label();
            txtYear = new TextBox();
            lblYear = new Label();
            txtQuantity = new TextBox();
            lblQuantity = new Label();
            cboCategory = new ComboBox();
            lblCatId = new Label();
            cboAuthor = new ComboBox();
            lblAuthId = new Label();
            pnlButtons = new Panel();
            btnExport = new Button();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlPaging = new Panel();
            btnPrev = new Button();
            lblPageInfo = new Label();
            btnNext = new Button();
            lblPageSize = new Label();
            cboPageSize = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            grpInput.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlPaging.SuspendLayout();
            SuspendLayout();
            // 
            // dgvBooks
            // 
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.WhiteSmoke;
            dgvBooks.BorderStyle = BorderStyle.None;
            dgvBooks.ColumnHeadersHeight = 35;
            dgvBooks.Location = new Point(12, 280);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(1132, 220);
            dgvBooks.TabIndex = 1;
            dgvBooks.CellClick += dgvBooks_CellClick;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(txtTitle);
            grpInput.Controls.Add(lblTitle);
            grpInput.Controls.Add(txtISBN);
            grpInput.Controls.Add(lblISBN);
            grpInput.Controls.Add(txtYear);
            grpInput.Controls.Add(lblYear);
            grpInput.Controls.Add(txtQuantity);
            grpInput.Controls.Add(lblQuantity);
            grpInput.Controls.Add(cboCategory);
            grpInput.Controls.Add(lblCatId);
            grpInput.Controls.Add(cboAuthor);
            grpInput.Controls.Add(lblAuthId);
            grpInput.Controls.Add(pnlButtons);
            grpInput.Dock = DockStyle.Top;
            grpInput.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpInput.Location = new Point(10, 10);
            grpInput.Name = "grpInput";
            grpInput.Padding = new Padding(10);
            grpInput.Size = new Size(1134, 210);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "THÔNG TIN SÁCH";
            // 
            // txtTitle
            // 
            txtTitle.Font = new Font("Segoe UI", 10F);
            txtTitle.Location = new Point(150, 40);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(300, 30);
            txtTitle.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(50, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(94, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Tên Sách:";
            // 
            // txtISBN
            // 
            txtISBN.Font = new Font("Segoe UI", 10F);
            txtISBN.Location = new Point(150, 80);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(300, 30);
            txtISBN.TabIndex = 2;
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(50, 80);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(61, 25);
            lblISBN.TabIndex = 3;
            lblISBN.Text = "ISBN:";
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Segoe UI", 10F);
            txtYear.Location = new Point(150, 120);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(150, 30);
            txtYear.TabIndex = 4;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Location = new Point(50, 120);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(88, 25);
            lblYear.TabIndex = 5;
            lblYear.Text = "Năm XB:";
            // 
            // txtQuantity
            // 
            txtQuantity.Font = new Font("Segoe UI", 10F);
            txtQuantity.Location = new Point(650, 40);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(150, 30);
            txtQuantity.TabIndex = 6;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(550, 40);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(99, 25);
            lblQuantity.TabIndex = 7;
            lblQuantity.Text = "Số lượng:";
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Font = new Font("Segoe UI", 10F);
            cboCategory.Location = new Point(650, 80);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(250, 31);
            cboCategory.TabIndex = 8;
            // 
            // lblCatId
            // 
            lblCatId.AutoSize = true;
            lblCatId.Location = new Point(550, 80);
            lblCatId.Name = "lblCatId";
            lblCatId.Size = new Size(91, 25);
            lblCatId.TabIndex = 9;
            lblCatId.Text = "Thể Loại:";
            // 
            // cboAuthor
            // 
            cboAuthor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAuthor.Font = new Font("Segoe UI", 10F);
            cboAuthor.Location = new Point(650, 120);
            cboAuthor.Name = "cboAuthor";
            cboAuthor.Size = new Size(250, 31);
            cboAuthor.TabIndex = 10;
            // 
            // lblAuthId
            // 
            lblAuthId.AutoSize = true;
            lblAuthId.Location = new Point(550, 120);
            lblAuthId.Name = "lblAuthId";
            lblAuthId.Size = new Size(79, 25);
            lblAuthId.TabIndex = 11;
            lblAuthId.Text = "Tác Giả:";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnExport);
            pnlButtons.Controls.Add(btnRefresh);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Location = new Point(300, 157);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(600, 50);
            pnlButtons.TabIndex = 12;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.Teal;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(443, 7);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(147, 40);
            btnExport.TabIndex = 4;
            btnExport.Text = "XUẤT EXCEL";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DodgerBlue;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(310, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(127, 40);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "LÀM MỚI";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(210, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "XÓA";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkOrange;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(114, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "SỬA";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(10, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(98, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "THÊM";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSearch.Location = new Point(12, 235);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(91, 23);
            lblSearch.TabIndex = 20;
            lblSearch.Text = "Tìm kiếm:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(100, 232);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Nhập tên sách hoặc ISBN";
            txtSearch.Size = new Size(300, 30);
            txtSearch.TabIndex = 21;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(410, 230);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 35);
            btnSearch.TabIndex = 22;
            btnSearch.Text = "TÌM";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlPaging
            // 
            pnlPaging.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlPaging.Controls.Add(btnPrev);
            pnlPaging.Controls.Add(lblPageInfo);
            pnlPaging.Controls.Add(btnNext);
            pnlPaging.Controls.Add(lblPageSize);
            pnlPaging.Controls.Add(cboPageSize);
            pnlPaging.Location = new Point(12, 510);
            pnlPaging.Name = "pnlPaging";
            pnlPaging.Size = new Size(1132, 45);
            pnlPaging.TabIndex = 30;
            // 
            // btnPrev
            // 
            btnPrev.BackColor = Color.Gray;
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.ForeColor = Color.White;
            btnPrev.Location = new Point(298, 7);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(80, 35);
            btnPrev.TabIndex = 0;
            btnPrev.Text = "Trước";
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPageInfo.Location = new Point(398, 13);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(89, 23);
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Trang 1/1";
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Gray;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(648, 4);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(80, 35);
            btnNext.TabIndex = 2;
            btnNext.Text = "Sau";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // lblPageSize
            // 
            lblPageSize.AutoSize = true;
            lblPageSize.Font = new Font("Segoe UI", 9F);
            lblPageSize.Location = new Point(750, 12);
            lblPageSize.Name = "lblPageSize";
            lblPageSize.Size = new Size(64, 20);
            lblPageSize.TabIndex = 3;
            lblPageSize.Text = "Hiển thị:";
            // 
            // cboPageSize
            // 
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.Font = new Font("Segoe UI", 9F);
            cboPageSize.Items.AddRange(new object[] { "5", "10", "20", "50" });
            cboPageSize.Location = new Point(830, 8);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(60, 28);
            cboPageSize.TabIndex = 4;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
            // 
            // FormBook
            // 
            ClientSize = new Size(1154, 611);
            Controls.Add(pnlPaging);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(grpInput);
            Controls.Add(dgvBooks);
            Font = new Font("Segoe UI", 10F);
            Name = "FormBook";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sách";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            pnlButtons.ResumeLayout(false);
            pnlPaging.ResumeLayout(false);
            pnlPaging.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
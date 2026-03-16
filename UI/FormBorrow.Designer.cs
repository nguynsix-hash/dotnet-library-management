namespace UI
{
    partial class FormBorrow
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Label lblBook, lblMember, lblDueDate;
        private System.Windows.Forms.ComboBox cboBook, cboMember;
        private System.Windows.Forms.DateTimePicker dtpDueDate;
        private System.Windows.Forms.Button btnBorrow, btnReturn, btnRefresh;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Panel pnlButtons;

        // Search & Pagination Controls
        private System.Windows.Forms.Panel pnlPaging;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cboPageSize;
        private System.Windows.Forms.Button btnPrev, btnNext;
        private System.Windows.Forms.Label lblPageInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvRecords = new DataGridView();
            grpInput = new GroupBox();
            lblBook = new Label();
            cboBook = new ComboBox();
            lblMember = new Label();
            cboMember = new ComboBox();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            pnlButtons = new Panel();
            btnRefresh = new Button();
            btnReturn = new Button();
            btnBorrow = new Button();
            pnlPaging = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            cboPageSize = new ComboBox();
            btnPrev = new Button();
            lblPageInfo = new Label();
            btnNext = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            grpInput.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlPaging.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRecords
            // 
            dgvRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.BackgroundColor = Color.WhiteSmoke;
            dgvRecords.BorderStyle = BorderStyle.None;
            dgvRecords.ColumnHeadersHeight = 35;
            dgvRecords.Location = new Point(12, 250);
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersWidth = 51;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(958, 260);
            dgvRecords.TabIndex = 1;
            dgvRecords.CellClick += dgvRecords_CellClick;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(lblBook);
            grpInput.Controls.Add(cboBook);
            grpInput.Controls.Add(lblMember);
            grpInput.Controls.Add(cboMember);
            grpInput.Controls.Add(lblDueDate);
            grpInput.Controls.Add(dtpDueDate);
            grpInput.Controls.Add(pnlButtons);
            grpInput.Dock = DockStyle.Top;
            grpInput.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpInput.Location = new Point(10, 10);
            grpInput.Name = "grpInput";
            grpInput.Padding = new Padding(10);
            grpInput.Size = new Size(962, 180);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "PHIẾU MƯỢN SÁCH";
            // 
            // lblBook
            // 
            lblBook.AutoSize = true;
            lblBook.Location = new Point(30, 40);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(110, 25);
            lblBook.TabIndex = 0;
            lblBook.Text = "Chọn Sách:";
            // 
            // cboBook
            // 
            cboBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBook.Font = new Font("Segoe UI", 10F);
            cboBook.FormattingEnabled = true;
            cboBook.Location = new Point(130, 40);
            cboBook.Name = "cboBook";
            cboBook.Size = new Size(300, 31);
            cboBook.TabIndex = 1;
            // 
            // lblMember
            // 
            lblMember.AutoSize = true;
            lblMember.Location = new Point(450, 40);
            lblMember.Name = "lblMember";
            lblMember.Size = new Size(86, 25);
            lblMember.TabIndex = 2;
            lblMember.Text = "Độc Giả:";
            // 
            // cboMember
            // 
            cboMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMember.Font = new Font("Segoe UI", 10F);
            cboMember.FormattingEnabled = true;
            cboMember.Location = new Point(530, 40);
            cboMember.Name = "cboMember";
            cboMember.Size = new Size(250, 31);
            cboMember.TabIndex = 3;
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Location = new Point(30, 90);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(84, 25);
            lblDueDate.TabIndex = 4;
            lblDueDate.Text = "Hẹn trả:";
            // 
            // dtpDueDate
            // 
            dtpDueDate.Font = new Font("Segoe UI", 10F);
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(130, 90);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(200, 30);
            dtpDueDate.TabIndex = 5;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnRefresh);
            pnlButtons.Controls.Add(btnReturn);
            pnlButtons.Controls.Add(btnBorrow);
            pnlButtons.Location = new Point(400, 80);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(430, 50);
            pnlButtons.TabIndex = 6;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.MediumPurple;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(300, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "LÀM MỚI";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.DodgerBlue;
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.FlatAppearance.BorderSize = 0;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(150, 5);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(120, 40);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "TRẢ SÁCH";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.ForestGreen;
            btnBorrow.Cursor = Cursors.Hand;
            btnBorrow.FlatAppearance.BorderSize = 0;
            btnBorrow.FlatStyle = FlatStyle.Flat;
            btnBorrow.ForeColor = Color.White;
            btnBorrow.Location = new Point(0, 5);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(120, 40);
            btnBorrow.TabIndex = 0;
            btnBorrow.Text = "MƯỢN SÁCH";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // pnlPaging
            // 
            pnlPaging.Controls.Add(txtSearch);
            pnlPaging.Controls.Add(btnSearch);
            pnlPaging.Controls.Add(cboPageSize);
            pnlPaging.Controls.Add(btnPrev);
            pnlPaging.Controls.Add(lblPageInfo);
            pnlPaging.Controls.Add(btnNext);
            pnlPaging.Location = new Point(12, 200);
            pnlPaging.Name = "pnlPaging";
            pnlPaging.Size = new Size(958, 45);
            pnlPaging.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(0, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm theo tên sách hoặc độc giả...";
            txtSearch.Size = new Size(250, 30);
            txtSearch.TabIndex = 0;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.RoyalBlue;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(260, 8);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 30);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "TÌM";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // cboPageSize
            // 
            cboPageSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPageSize.Font = new Font("Segoe UI", 9F);
            cboPageSize.Items.AddRange(new object[] { "5", "10", "20" });
            cboPageSize.Location = new Point(410, 7);
            cboPageSize.Name = "cboPageSize";
            cboPageSize.Size = new Size(60, 28);
            cboPageSize.TabIndex = 2;
            cboPageSize.SelectedIndexChanged += cboPageSize_SelectedIndexChanged;
            // 
            // btnPrev
            // 
            btnPrev.BackColor = Color.Gray;
            btnPrev.FlatAppearance.BorderSize = 0;
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrev.ForeColor = Color.White;
            btnPrev.Location = new Point(494, 7);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(80, 30);
            btnPrev.TabIndex = 3;
            btnPrev.Text = "◀ Trước";
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 10F);
            lblPageInfo.Location = new Point(585, 10);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(83, 23);
            lblPageInfo.TabIndex = 4;
            lblPageInfo.Text = "Trang 1/1";
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Gray;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(850, 8);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(80, 30);
            btnNext.TabIndex = 5;
            btnNext.Text = "Sau ▶";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // FormBorrow
            // 
            ClientSize = new Size(982, 561);
            Controls.Add(grpInput);
            Controls.Add(pnlPaging);
            Controls.Add(dgvRecords);
            Font = new Font("Segoe UI", 10F);
            Name = "FormBorrow";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Mượn Trả";
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            pnlButtons.ResumeLayout(false);
            pnlPaging.ResumeLayout(false);
            pnlPaging.PerformLayout();
            ResumeLayout(false);
        }
    }
}
namespace UI
{
    partial class FormDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelMain = new Panel();
            lblTitle = new Label();

            // Card Tổng Sách
            panelBooks = new Panel();
            lblTotalBooksTitle = new Label();
            lblTotalBooksValue = new Label();

            // Card Độc Giả
            panelMembers = new Panel();
            lblTotalMembersTitle = new Label();
            lblTotalMembersValue = new Label();

            // Card Đang Mượn
            panelBorrowed = new Panel();
            lblBorrowedTitle = new Label();
            lblBorrowedValue = new Label();

            btnRefresh = new Button();

            panelMain.SuspendLayout();
            panelBooks.SuspendLayout();
            panelMembers.SuspendLayout();
            panelBorrowed.SuspendLayout();
            SuspendLayout();

            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(240, 244, 248);
            panelMain.Controls.Add(lblTitle);
            panelMain.Controls.Add(panelBooks);
            panelMain.Controls.Add(panelMembers);
            panelMain.Controls.Add(panelBorrowed);
            panelMain.Controls.Add(btnRefresh);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(30);
            panelMain.Size = new Size(900, 500);
            panelMain.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 58, 95);
            lblTitle.Location = new Point(30, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(220, 54);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Dashboard";

            // 
            // panelBooks - Card Tổng Sách
            // 
            panelBooks.BackColor = Color.FromArgb(0, 122, 204);
            panelBooks.Controls.Add(lblTotalBooksTitle);
            panelBooks.Controls.Add(lblTotalBooksValue);
            panelBooks.Location = new Point(30, 110);
            panelBooks.Name = "panelBooks";
            panelBooks.Size = new Size(250, 140);
            panelBooks.TabIndex = 1;

            lblTotalBooksTitle.AutoSize = true;
            lblTotalBooksTitle.Font = new Font("Segoe UI", 12F);
            lblTotalBooksTitle.ForeColor = Color.White;
            lblTotalBooksTitle.Location = new Point(20, 20);
            lblTotalBooksTitle.Name = "lblTotalBooksTitle";
            lblTotalBooksTitle.Size = new Size(90, 28);
            lblTotalBooksTitle.Text = "Tổng Sách";

            lblTotalBooksValue.AutoSize = true;
            lblTotalBooksValue.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTotalBooksValue.ForeColor = Color.White;
            lblTotalBooksValue.Location = new Point(20, 55);
            lblTotalBooksValue.Name = "lblTotalBooksValue";
            lblTotalBooksValue.Size = new Size(80, 81);
            lblTotalBooksValue.Text = "...";

            // 
            // panelMembers - Card Độc Giả
            // 
            panelMembers.BackColor = Color.FromArgb(40, 167, 69);
            panelMembers.Controls.Add(lblTotalMembersTitle);
            panelMembers.Controls.Add(lblTotalMembersValue);
            panelMembers.Location = new Point(310, 110);
            panelMembers.Name = "panelMembers";
            panelMembers.Size = new Size(250, 140);
            panelMembers.TabIndex = 2;

            lblTotalMembersTitle.AutoSize = true;
            lblTotalMembersTitle.Font = new Font("Segoe UI", 12F);
            lblTotalMembersTitle.ForeColor = Color.White;
            lblTotalMembersTitle.Location = new Point(20, 20);
            lblTotalMembersTitle.Name = "lblTotalMembersTitle";
            lblTotalMembersTitle.Size = new Size(80, 28);
            lblTotalMembersTitle.Text = "Độc Giả";

            lblTotalMembersValue.AutoSize = true;
            lblTotalMembersValue.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblTotalMembersValue.ForeColor = Color.White;
            lblTotalMembersValue.Location = new Point(20, 55);
            lblTotalMembersValue.Name = "lblTotalMembersValue";
            lblTotalMembersValue.Size = new Size(80, 81);
            lblTotalMembersValue.Text = "...";

            // 
            // panelBorrowed - Card Đang Mượn
            // 
            panelBorrowed.BackColor = Color.FromArgb(255, 193, 7);
            panelBorrowed.Controls.Add(lblBorrowedTitle);
            panelBorrowed.Controls.Add(lblBorrowedValue);
            panelBorrowed.Location = new Point(590, 110);
            panelBorrowed.Name = "panelBorrowed";
            panelBorrowed.Size = new Size(250, 140);
            panelBorrowed.TabIndex = 3;

            lblBorrowedTitle.AutoSize = true;
            lblBorrowedTitle.Font = new Font("Segoe UI", 12F);
            lblBorrowedTitle.ForeColor = Color.White;
            lblBorrowedTitle.Location = new Point(20, 20);
            lblBorrowedTitle.Name = "lblBorrowedTitle";
            lblBorrowedTitle.Size = new Size(100, 28);
            lblBorrowedTitle.Text = "Đang Mượn";

            lblBorrowedValue.AutoSize = true;
            lblBorrowedValue.Font = new Font("Segoe UI", 36F, FontStyle.Bold);
            lblBorrowedValue.ForeColor = Color.White;
            lblBorrowedValue.Location = new Point(20, 55);
            lblBorrowedValue.Name = "lblBorrowedValue";
            lblBorrowedValue.Size = new Size(80, 81);
            lblBorrowedValue.Text = "...";

            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(108, 117, 125);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(30, 280);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Làm mới";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // FormDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 500);
            Controls.Add(panelMain);
            Name = "FormDashboard";
            Text = "Dashboard - Thống Kê";
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelBooks.ResumeLayout(false);
            panelBooks.PerformLayout();
            panelMembers.ResumeLayout(false);
            panelMembers.PerformLayout();
            panelBorrowed.ResumeLayout(false);
            panelBorrowed.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Label lblTitle;

        private Panel panelBooks;
        private Label lblTotalBooksTitle;
        private Label lblTotalBooksValue;

        private Panel panelMembers;
        private Label lblTotalMembersTitle;
        private Label lblTotalMembersValue;

        private Panel panelBorrowed;
        private Label lblBorrowedTitle;
        private Label lblBorrowedValue;

        private Button btnRefresh;
    }
}

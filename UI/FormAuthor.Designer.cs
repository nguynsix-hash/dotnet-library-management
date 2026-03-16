namespace UI
{
    partial class FormAuthor
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvAuthors;
        private System.Windows.Forms.TextBox txtName, txtBio;
        private System.Windows.Forms.Label lblName, lblBio;
        private System.Windows.Forms.Button btnAdd, btnEdit, btnDelete, btnRefresh;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Panel pnlButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvAuthors = new DataGridView();
            grpInput = new GroupBox();
            txtName = new TextBox();
            lblName = new Label();
            txtBio = new TextBox();
            lblBio = new Label();
            pnlButtons = new Panel();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).BeginInit();
            grpInput.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dgvAuthors
            // 
            dgvAuthors.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAuthors.BackgroundColor = Color.WhiteSmoke;
            dgvAuthors.BorderStyle = BorderStyle.None;
            dgvAuthors.ColumnHeadersHeight = 35;
            dgvAuthors.Location = new Point(12, 220);
            dgvAuthors.Name = "dgvAuthors";
            dgvAuthors.ReadOnly = true;
            dgvAuthors.RowHeadersWidth = 51;
            dgvAuthors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAuthors.Size = new Size(660, 330);
            dgvAuthors.TabIndex = 1;
            dgvAuthors.CellClick += dgvAuthors_CellClick;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(txtName);
            grpInput.Controls.Add(lblName);
            grpInput.Controls.Add(txtBio);
            grpInput.Controls.Add(lblBio);
            grpInput.Controls.Add(pnlButtons);
            grpInput.Dock = DockStyle.Top;
            grpInput.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpInput.Location = new Point(10, 10);
            grpInput.Name = "grpInput";
            grpInput.Padding = new Padding(10);
            grpInput.Size = new Size(664, 190);
            grpInput.TabIndex = 0;
            grpInput.TabStop = false;
            grpInput.Text = "THÔNG TIN TÁC GIẢ";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(120, 40);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 30);
            txtName.TabIndex = 0;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(30, 40);
            lblName.Name = "lblName";
            lblName.Size = new Size(80, 25);
            lblName.TabIndex = 1;
            lblName.Text = "Họ Tên:";
            // 
            // txtBio
            // 
            txtBio.Font = new Font("Segoe UI", 10F);
            txtBio.Location = new Point(120, 80);
            txtBio.Name = "txtBio";
            txtBio.Size = new Size(450, 30);
            txtBio.TabIndex = 2;
            // 
            // lblBio
            // 
            lblBio.AutoSize = true;
            lblBio.Location = new Point(30, 80);
            lblBio.Name = "lblBio";
            lblBio.Size = new Size(84, 25);
            lblBio.TabIndex = 3;
            lblBio.Text = "Tiểu Sử:";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnRefresh);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnEdit);
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Location = new Point(120, 125);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(400, 50);
            pnlButtons.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DodgerBlue;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(270, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "LÀM MỚI";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(180, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(80, 40);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "XÓA";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.DarkOrange;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(90, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(80, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "SỬA";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(80, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "THÊM";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // FormAuthor
            // 
            ClientSize = new Size(684, 561);
            Controls.Add(grpInput);
            Controls.Add(dgvAuthors);
            Font = new Font("Segoe UI", 10F);
            Name = "FormAuthor";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "0";
            ((System.ComponentModel.ISupportInitialize)dgvAuthors).EndInit();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
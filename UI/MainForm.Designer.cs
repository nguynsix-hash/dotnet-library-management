namespace UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuSystem;
        private System.Windows.Forms.ToolStripMenuItem menuManage; // Quản lý
        private System.Windows.Forms.ToolStripMenuItem menuProcess; // Nghiệp vụ (Mượn trả)

        // Menu con
        private System.Windows.Forms.ToolStripMenuItem itemExit;
        private System.Windows.Forms.ToolStripMenuItem itemLogout;
        private System.Windows.Forms.ToolStripMenuItem itemChangePassword;
        private System.Windows.Forms.ToolStripMenuItem itemBook, itemCategory, itemAuthor, itemMember, itemUser;
        private System.Windows.Forms.ToolStripMenuItem itemBorrow;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuSystem = new ToolStripMenuItem();
            itemLogout = new ToolStripMenuItem();
            itemChangePassword = new ToolStripMenuItem();
            itemExit = new ToolStripMenuItem();
            menuManage = new ToolStripMenuItem();
            itemBook = new ToolStripMenuItem();
            itemCategory = new ToolStripMenuItem();
            itemAuthor = new ToolStripMenuItem();
            itemMember = new ToolStripMenuItem();
            itemUser = new ToolStripMenuItem();
            menuProcess = new ToolStripMenuItem();
            itemBorrow = new ToolStripMenuItem();
            dashboardToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuSystem, menuManage, menuProcess, dashboardToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuSystem
            // 
            menuSystem.DropDownItems.AddRange(new ToolStripItem[] { itemLogout, itemChangePassword, itemExit });
            menuSystem.Name = "menuSystem";
            menuSystem.Size = new Size(85, 24);
            menuSystem.Text = "Hệ thống";
            // 
            // itemLogout
            // 
            itemLogout.Name = "itemLogout";
            itemLogout.Size = new Size(181, 26);
            itemLogout.Text = "Đăng xuất";
            itemLogout.Click += itemLogout_Click;
            // 
            // itemChangePassword
            // 
            itemChangePassword.Name = "itemChangePassword";
            itemChangePassword.Size = new Size(181, 26);
            itemChangePassword.Text = "Đổi mật khẩu";
            itemChangePassword.Click += itemChangePassword_Click;
            // 
            // itemExit
            // 
            itemExit.Name = "itemExit";
            itemExit.Size = new Size(181, 26);
            itemExit.Text = "Thoát";
            itemExit.Click += itemExit_Click;
            // 
            // menuManage
            // 
            menuManage.DropDownItems.AddRange(new ToolStripItem[] { itemBook, itemCategory, itemAuthor, itemMember, itemUser });
            menuManage.Name = "menuManage";
            menuManage.Size = new Size(73, 24);
            menuManage.Text = "Quản lý";
            // 
            // itemBook
            // 
            itemBook.Name = "itemBook";
            itemBook.Size = new Size(158, 26);
            itemBook.Text = "Sách";
            itemBook.Click += itemBook_Click;
            // 
            // itemCategory
            // 
            itemCategory.Name = "itemCategory";
            itemCategory.Size = new Size(158, 26);
            itemCategory.Text = "Thể loại";
            itemCategory.Click += itemCategory_Click;
            // 
            // itemAuthor
            // 
            itemAuthor.Name = "itemAuthor";
            itemAuthor.Size = new Size(158, 26);
            itemAuthor.Text = "Tác giả";
            itemAuthor.Click += itemAuthor_Click;
            // 
            // itemMember
            // 
            itemMember.Name = "itemMember";
            itemMember.Size = new Size(158, 26);
            itemMember.Text = "Độc giả";
            itemMember.Click += itemMember_Click;
            // 
            // itemUser
            // 
            itemUser.Name = "itemUser";
            itemUser.Size = new Size(158, 26);
            itemUser.Text = "Nhân viên";
            itemUser.Click += itemUser_Click;
            // 
            // menuProcess
            // 
            menuProcess.DropDownItems.AddRange(new ToolStripItem[] { itemBorrow });
            menuProcess.Name = "menuProcess";
            menuProcess.Size = new Size(91, 24);
            menuProcess.Text = "Nghiệp vụ";
            // 
            // itemBorrow
            // 
            itemBorrow.Name = "itemBorrow";
            itemBorrow.ShortcutKeys = Keys.Control | Keys.B;
            itemBorrow.Size = new Size(251, 26);
            itemBorrow.Text = "Mượn / Trả Sách";
            itemBorrow.Click += itemBorrow_Click;
            // 
            // dashboardToolStripMenuItem
            // 
            dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            dashboardToolStripMenuItem.Size = new Size(96, 24);
            dashboardToolStripMenuItem.Text = "Dashboard";
            dashboardToolStripMenuItem.Click += dashboardToolStripMenuItem_Click;
            // 
            // MainForm
            // 
            ClientSize = new Size(1000, 700);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Quản Lý Thư Viện";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private ToolStripMenuItem dashboardToolStripMenuItem;
    }
}
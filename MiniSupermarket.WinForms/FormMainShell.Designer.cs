namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelSidebar = new Panel();
            lblLogo = new Label();
            btnPOS = new Button();
            btnSalesHistory = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            lblClock = new Label();
            panelMainContent = new Panel();
            timerClock = new System.Windows.Forms.Timer(components);
            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            panelTopHeader.SuspendLayout();
            SuspendLayout();

            // =================================================================
            // 1. panelSidebar (Dock = Left, Width = 230, Xanh đen đậm)
            // =================================================================
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(230, 720);
            panelSidebar.TabIndex = 0;

            // lblLogo
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Padding = new Padding(14, 0, 0, 0);
            lblLogo.Size = new Size(230, 68);
            lblLogo.Text = "🛒 Bách hóa Xanh POS";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;

            // Helper styling for Flat Sidebar Buttons (Dock = Top, Height = 45)
            // Thứ tự thêm vào Controls (Dock = Top) từ dưới lên để hiển thị đúng thứ tự trên xuống
            ConfigureSidebarButton(btnPOS, "btnPOS", "  🛒  Bán hàng (POS)", btnPOS_Click);
            ConfigureSidebarButton(btnSalesHistory, "btnSalesHistory", "  🧾  Hóa đơn & Ca bán", btnSalesHistory_Click);
            ConfigureSidebarButton(btnCategory, "btnCategory", "  📁  Quản lý Danh mục", btnCategory_Click);
            ConfigureSidebarButton(btnProduct, "btnProduct", "  📦  Quản lý Sản phẩm", btnProduct_Click);
            ConfigureSidebarButton(btnCustomer, "btnCustomer", "  👥  Quản lý Khách hàng", btnCustomer_Click);
            ConfigureSidebarButton(btnReports, "btnReports", "  📊  Báo cáo Doanh thu", btnReports_Click);
            ConfigureSidebarButton(btnUserManage, "btnUserManage", "  🛡  Quản trị Tài khoản", btnUserManage_Click);

            // panelUserFooter (Dock = Bottom, Height = 60)
            panelUserFooter.BackColor = Color.FromArgb(18, 23, 38);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Location = new Point(0, 660);
            panelUserFooter.Name = "panelUserFooter";
            panelUserFooter.Padding = new Padding(10, 8, 10, 8);
            panelUserFooter.Size = new Size(230, 60);
            panelUserFooter.TabIndex = 10;

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(185, 28, 28);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "🚪  Đăng xuất";
            btnLogout.TextAlign = ContentAlignment.MiddleCenter;
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            panelUserFooter.Controls.Add(btnLogout);

            // Thêm controls vào panelSidebar theo đúng thứ tự Docking
            panelSidebar.Controls.Add(btnUserManage);
            panelSidebar.Controls.Add(btnReports);
            panelSidebar.Controls.Add(btnCustomer);
            panelSidebar.Controls.Add(btnProduct);
            panelSidebar.Controls.Add(btnCategory);
            panelSidebar.Controls.Add(btnSalesHistory);
            panelSidebar.Controls.Add(btnPOS);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);

            // =================================================================
            // 2. panelTopHeader (Dock = Top, Height = 60, Nền trắng)
            // =================================================================
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Location = new Point(230, 0);
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.Size = new Size(1050, 60);
            panelTopHeader.TabIndex = 1;

            // lblTitle (Breadcrumb tiêu đề phân hệ)
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
            lblTitle.Location = new Point(20, 17);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 25);
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.UseMnemonic = false;

            // lblUserInfo (Sát bên phải phía trên)
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserInfo.ForeColor = Color.FromArgb(37, 99, 235);
            lblUserInfo.Location = new Point(620, 10);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(410, 20);
            lblUserInfo.Text = "Xin chào: ....";
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

            // lblClock (Đồng hồ ca trực bên dưới lblUserInfo)
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblClock.ForeColor = Color.DimGray;
            lblClock.Location = new Point(620, 34);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(410, 18);
            lblClock.Text = "";
            lblClock.TextAlign = ContentAlignment.MiddleRight;

            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Controls.Add(lblClock);

            // =================================================================
            // 3. panelMainContent (Dock = Fill, Vùng nhúng Form con động)
            // =================================================================
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Location = new Point(230, 60);
            panelMainContent.Name = "panelMainContent";
            panelMainContent.Padding = new Padding(8);
            panelMainContent.Size = new Size(1050, 660);
            panelMainContent.TabIndex = 2;

            // timerClock
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;

            // FormMainShell — Thứ tự Controls.Add chuẩn Docking: Fill -> Top -> Left
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            MinimumSize = new Size(1024, 600);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            KeyPreview = true;
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho — Bách hóa Xanh An Phước";
            FormClosing += FormMainShell_FormClosing;
            Load += FormMainShell_Load;
            KeyDown += FormMainShell_KeyDown;
            panelSidebar.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private static void ConfigureSidebarButton(Button btn, string name, string text, EventHandler clickHandler)
        {
            btn.BackColor = Color.FromArgb(24, 30, 48);
            btn.Cursor = Cursors.Hand;
            btn.Dock = DockStyle.Top;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 52, 84);
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            btn.ForeColor = Color.White;
            btn.Name = name;
            btn.Padding = new Padding(10, 0, 0, 0);
            btn.Size = new Size(230, 45);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.UseMnemonic = false;
            btn.UseVisualStyleBackColor = false;
            btn.Click += clickHandler;
        }

        private Panel panelSidebar = null!;
        private Label lblLogo = null!;
        private Button btnPOS = null!;
        private Button btnSalesHistory = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;
        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Label lblClock = null!;
        private Panel panelMainContent = null!;
        private System.Windows.Forms.Timer timerClock = null!;
    }
}

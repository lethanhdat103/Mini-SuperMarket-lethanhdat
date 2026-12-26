namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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
            panelTop = new Panel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            btnExportCsv = new Button();
            dgvUsers = new DataGridView();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // panelTop
            panelTop.BackColor = Color.White;
            panelTop.Dock = DockStyle.Top;
            panelTop.Height = 148;
            panelTop.Padding = new Padding(15);

            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(18, 20);
            lblUsername.Text = "Tên đăng nhập:";

            txtUsername.Location = new Point(125, 17);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "VD: cashier10";
            txtUsername.Size = new Size(210, 23);

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(18, 56);
            lblFullName.Text = "Họ và tên:";

            txtFullName.Location = new Point(125, 53);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Nhập họ tên nhân viên...";
            txtFullName.Size = new Size(210, 23);

            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(365, 20);
            lblPassword.Text = "Mật khẩu:";

            txtPassword.Location = new Point(445, 17);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Mặc định 123456";
            txtPassword.Size = new Size(200, 23);
            txtPassword.UseSystemPasswordChar = true;

            lblRole.AutoSize = true;
            lblRole.Location = new Point(365, 56);
            lblRole.Text = "Vai trò:";

            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Location = new Point(445, 53);
            cboRole.Name = "cboRole";
            cboRole.Size = new Size(200, 23);

            btnAddUser.BackColor = Color.FromArgb(22, 163, 74);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(18, 96);
            btnAddUser.Size = new Size(145, 34);
            btnAddUser.Text = "+ Tạo tài khoản";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnResetPassword.BackColor = Color.FromArgb(37, 99, 235);
            btnResetPassword.FlatAppearance.BorderSize = 0;
            btnResetPassword.FlatStyle = FlatStyle.Flat;
            btnResetPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResetPassword.ForeColor = Color.White;
            btnResetPassword.Location = new Point(175, 96);
            btnResetPassword.Size = new Size(160, 34);
            btnResetPassword.Text = "Đặt lại mật khẩu";
            btnResetPassword.UseVisualStyleBackColor = false;
            btnResetPassword.Click += btnResetPassword_Click;

            btnToggleLock.BackColor = Color.FromArgb(217, 119, 6);
            btnToggleLock.FlatAppearance.BorderSize = 0;
            btnToggleLock.FlatStyle = FlatStyle.Flat;
            btnToggleLock.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnToggleLock.ForeColor = Color.White;
            btnToggleLock.Location = new Point(347, 96);
            btnToggleLock.Size = new Size(175, 34);
            btnToggleLock.Text = "Khóa / Mở khóa TK";
            btnToggleLock.UseVisualStyleBackColor = false;
            btnToggleLock.Click += btnToggleLock_Click;

            btnExportCsv.BackColor = Color.FromArgb(100, 116, 139);
            btnExportCsv.FlatAppearance.BorderSize = 0;
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Location = new Point(534, 96);
            btnExportCsv.Size = new Size(145, 34);
            btnExportCsv.Text = "Xuất CSV";
            btnExportCsv.UseVisualStyleBackColor = false;
            btnExportCsv.Click += btnExportCsv_Click;

            panelTop.Controls.Add(btnExportCsv);
            panelTop.Controls.Add(btnToggleLock);
            panelTop.Controls.Add(btnResetPassword);
            panelTop.Controls.Add(btnAddUser);
            panelTop.Controls.Add(cboRole);
            panelTop.Controls.Add(lblRole);
            panelTop.Controls.Add(txtPassword);
            panelTop.Controls.Add(lblPassword);
            panelTop.Controls.Add(txtFullName);
            panelTop.Controls.Add(lblFullName);
            panelTop.Controls.Add(txtUsername);
            panelTop.Controls.Add(lblUsername);

            // dgvUsers
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.CellClick += dgvUsers_CellClick;

            // FormUserManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1000, 620);
            Controls.Add(dgvUsers);
            Controls.Add(panelTop);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản & Phân quyền";
            Load += FormUserManagement_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private Panel panelTop = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;
        private Button btnExportCsv = null!;
        private DataGridView dgvUsers = null!;
    }
}

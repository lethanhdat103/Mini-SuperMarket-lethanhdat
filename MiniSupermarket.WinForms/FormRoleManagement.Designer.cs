namespace MiniSupermarket.WinForms
{
    partial class FormRoleManagement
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
            lblTitle = new Label();
            lblId = new Label();
            lblRoleName = new Label();
            lblDescription = new Label();
            lblKeyword = new Label();
            txtId = new TextBox();
            txtRoleName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dgvRoles = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRoles).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(310, 25);
            lblTitle.Text = "QUẢN LÝ VAI TRÒ (ROLES)";

            // lblId
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 65);
            lblId.Name = "lblId";
            lblId.Size = new Size(65, 15);
            lblId.Text = "Mã vai trò:";

            // txtId
            txtId.Location = new Point(125, 62);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(120, 23);
            txtId.TabIndex = 0;

            // lblRoleName
            lblRoleName.AutoSize = true;
            lblRoleName.Location = new Point(20, 100);
            lblRoleName.Name = "lblRoleName";
            lblRoleName.Size = new Size(70, 15);
            lblRoleName.Text = "Tên vai trò:";

            // txtRoleName
            txtRoleName.Location = new Point(125, 97);
            txtRoleName.Name = "txtRoleName";
            txtRoleName.PlaceholderText = "Admin, Cashier, Warehouse...";
            txtRoleName.Size = new Size(300, 23);
            txtRoleName.TabIndex = 1;

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 135);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(42, 15);
            lblDescription.Text = "Mô tả:";

            // txtDescription
            txtDescription.Location = new Point(125, 132);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 23);
            txtDescription.TabIndex = 2;

            // btnLoad
            btnLoad.Location = new Point(450, 60);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 32);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new Point(580, 60);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 32);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(450, 102);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 32);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(580, 102);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 32);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(20, 178);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(57, 15);
            lblKeyword.Text = "Tìm kiếm:";

            // txtKeyword
            txtKeyword.Location = new Point(125, 175);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên hoặc mô tả vai trò...";
            txtKeyword.Size = new Size(300, 23);
            txtKeyword.TabIndex = 7;

            // btnSearch
            btnSearch.Location = new Point(455, 172);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvRoles
            dgvRoles.AllowUserToAddRows = false;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRoles.Location = new Point(20, 220);
            dgvRoles.MultiSelect = false;
            dgvRoles.Name = "dgvRoles";
            dgvRoles.ReadOnly = true;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRoles.Size = new Size(760, 250);
            dgvRoles.TabIndex = 9;
            dgvRoles.CellClick += dgvRoles_CellClick;

            // FormRoleManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 490);
            Controls.Add(dgvRoles);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtRoleName);
            Controls.Add(lblRoleName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(lblTitle);
            Name = "FormRoleManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Vai trò - MiniSupermarket";
            Load += FormRoleManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRoles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblId = null!;
        private Label lblRoleName = null!;
        private Label lblDescription = null!;
        private Label lblKeyword = null!;
        private TextBox txtId = null!;
        private TextBox txtRoleName = null!;
        private TextBox txtDescription = null!;
        private TextBox txtKeyword = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnSearch = null!;
        private DataGridView dgvRoles = null!;
    }
}

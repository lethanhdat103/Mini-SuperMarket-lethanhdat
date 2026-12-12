namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            lblCategoryName = new Label();
            lblDescription = new Label();
            lblKeyword = new Label();
            txtId = new TextBox();
            txtCategoryName = new TextBox();
            txtDescription = new TextBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            btnOpenProducts = new Button();
            btnOpenRoles = new Button();
            btnOpenCustomers = new Button();
            btnLogout = new Button();
            dgvCategories = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(220, 25);
            lblTitle.Text = "QUẢN LÝ NHÓM HÀNG";

            // btnOpenProducts
            btnOpenProducts.Location = new Point(295, 14);
            btnOpenProducts.Name = "btnOpenProducts";
            btnOpenProducts.Size = new Size(135, 30);
            btnOpenProducts.Text = "Mở QL Sản phẩm";
            btnOpenProducts.UseVisualStyleBackColor = true;
            btnOpenProducts.Click += btnOpenProducts_Click;

            // btnOpenCustomers
            btnOpenCustomers.Location = new Point(440, 14);
            btnOpenCustomers.Name = "btnOpenCustomers";
            btnOpenCustomers.Size = new Size(145, 30);
            btnOpenCustomers.Text = "Mở QL Khách hàng";
            btnOpenCustomers.UseVisualStyleBackColor = true;
            btnOpenCustomers.Click += btnOpenCustomers_Click;

            // btnOpenRoles
            btnOpenRoles.Location = new Point(595, 14);
            btnOpenRoles.Name = "btnOpenRoles";
            btnOpenRoles.Size = new Size(130, 30);
            btnOpenRoles.Text = "Mở QL Vai trò";
            btnOpenRoles.UseVisualStyleBackColor = true;
            btnOpenRoles.Click += btnOpenRoles_Click;

            // btnLogout
            btnLogout.Location = new Point(735, 14);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(105, 30);
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;

            // lblId
            lblId.AutoSize = true;
            lblId.Location = new Point(20, 65);
            lblId.Name = "lblId";
            lblId.Size = new Size(80, 15);
            lblId.Text = "Mã nhóm hàng:";

            // txtId
            txtId.Location = new Point(135, 62);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.Size = new Size(120, 23);
            txtId.TabIndex = 0;

            // lblCategoryName
            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(20, 100);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(92, 15);
            lblCategoryName.Text = "Tên nhóm hàng:";

            // txtCategoryName
            txtCategoryName.Location = new Point(135, 97);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(300, 23);
            txtCategoryName.TabIndex = 1;

            // lblDescription
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 135);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(42, 15);
            lblDescription.Text = "Mô tả:";

            // txtDescription
            txtDescription.Location = new Point(135, 132);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(300, 23);
            txtDescription.TabIndex = 2;

            // btnLoad
            btnLoad.Location = new Point(460, 60);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(120, 32);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new Point(590, 60);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 32);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(460, 102);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 32);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(590, 102);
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
            txtKeyword.Location = new Point(135, 175);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên nhóm hàng...";
            txtKeyword.Size = new Size(300, 23);
            txtKeyword.TabIndex = 7;

            // btnSearch
            btnSearch.Location = new Point(465, 172);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.TabIndex = 8;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvCategories
            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(20, 220);
            dgvCategories.MultiSelect = false;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(820, 260);
            dgvCategories.TabIndex = 9;
            dgvCategories.CellClick += dgvCategories_CellClick;

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 500);
            Controls.Add(dgvCategories);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            Controls.Add(txtId);
            Controls.Add(lblId);
            Controls.Add(btnLogout);
            Controls.Add(btnOpenRoles);
            Controls.Add(btnOpenCustomers);
            Controls.Add(btnOpenProducts);
            Controls.Add(lblTitle);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Nhóm hàng - MiniSupermarket";
            Load += FormCategoryManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblId = null!;
        private Label lblCategoryName = null!;
        private Label lblDescription = null!;
        private Label lblKeyword = null!;
        private TextBox txtId = null!;
        private TextBox txtCategoryName = null!;
        private TextBox txtDescription = null!;
        private TextBox txtKeyword = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnSearch = null!;
        private Button btnOpenProducts = null!;
        private Button btnOpenRoles = null!;
        private Button btnOpenCustomers = null!;
        private Button btnLogout = null!;
        private DataGridView dgvCategories = null!;
    }
}

namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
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
            lblProductId = new Label();
            lblBarcode = new Label();
            lblProductName = new Label();
            lblPrice = new Label();
            lblStockQuantity = new Label();
            lblCategory = new Label();
            lblKeyword = new Label();
            lblFilterCategory = new Label();
            txtProductId = new TextBox();
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            txtPrice = new TextBox();
            txtStockQuantity = new TextBox();
            cboCategory = new ComboBox();
            txtKeyword = new TextBox();
            cboFilterCategory = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dgvProducts = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.Text = "QUẢN LÝ SẢN PHẨM (PRODUCTS)";

            // lblProductId
            lblProductId.AutoSize = true;
            lblProductId.Location = new Point(20, 60);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(55, 15);
            lblProductId.Text = "Mã SP:";

            // txtProductId
            txtProductId.Location = new Point(125, 57);
            txtProductId.Name = "txtProductId";
            txtProductId.ReadOnly = true;
            txtProductId.Size = new Size(110, 23);
            txtProductId.TabIndex = 0;

            // lblBarcode
            lblBarcode.AutoSize = true;
            lblBarcode.Location = new Point(20, 95);
            lblBarcode.Name = "lblBarcode";
            lblBarcode.Size = new Size(62, 15);
            lblBarcode.Text = "Mã vạch:";

            // txtBarcode
            txtBarcode.Location = new Point(125, 92);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "VD: 8930001000011";
            txtBarcode.Size = new Size(225, 23);
            txtBarcode.TabIndex = 1;

            // lblProductName
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(20, 130);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(85, 15);
            lblProductName.Text = "Tên sản phẩm:";

            // txtProductName
            txtProductName.Location = new Point(125, 127);
            txtProductName.Name = "txtProductName";
            txtProductName.PlaceholderText = "Nhập tên sản phẩm...";
            txtProductName.Size = new Size(225, 23);
            txtProductName.TabIndex = 2;

            // lblPrice
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(375, 60);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(80, 15);
            lblPrice.Text = "Giá bán (VNĐ):";

            // txtPrice
            txtPrice.Location = new Point(475, 57);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(210, 23);
            txtPrice.TabIndex = 3;
            txtPrice.Text = "0";

            // lblStockQuantity
            lblStockQuantity.AutoSize = true;
            lblStockQuantity.Location = new Point(375, 95);
            lblStockQuantity.Name = "lblStockQuantity";
            lblStockQuantity.Size = new Size(58, 15);
            lblStockQuantity.Text = "Tồn kho:";

            // txtStockQuantity
            txtStockQuantity.Location = new Point(475, 92);
            txtStockQuantity.Name = "txtStockQuantity";
            txtStockQuantity.Size = new Size(210, 23);
            txtStockQuantity.TabIndex = 4;
            txtStockQuantity.Text = "0";

            // lblCategory
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(375, 130);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(72, 15);
            lblCategory.Text = "Nhóm hàng:";

            // cboCategory
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(475, 127);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(210, 23);
            cboCategory.TabIndex = 5;

            // btnLoad
            btnLoad.Location = new Point(715, 55);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(140, 30);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new Point(715, 90);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 30);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(715, 125);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 30);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(715, 160);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 30);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;

            // lblKeyword
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(20, 173);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Size = new Size(57, 15);
            lblKeyword.Text = "Tìm kiếm:";

            // txtKeyword
            txtKeyword.Location = new Point(125, 170);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Nhập tên hoặc mã vạch...";
            txtKeyword.Size = new Size(225, 23);
            txtKeyword.TabIndex = 10;

            // lblFilterCategory
            lblFilterCategory.AutoSize = true;
            lblFilterCategory.Location = new Point(375, 173);
            lblFilterCategory.Name = "lblFilterCategory";
            lblFilterCategory.Size = new Size(65, 15);
            lblFilterCategory.Text = "Lọc nhóm:";

            // cboFilterCategory
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.FormattingEnabled = true;
            cboFilterCategory.Location = new Point(475, 170);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(150, 23);
            cboFilterCategory.TabIndex = 11;
            cboFilterCategory.SelectedIndexChanged += cboFilterCategory_SelectedIndexChanged;

            // btnSearch
            btnSearch.Location = new Point(632, 167);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(73, 28);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(20, 212);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(835, 290);
            dgvProducts.TabIndex = 13;
            dgvProducts.CellClick += dgvProducts_CellClick;

            // FormProductManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(875, 520);
            Controls.Add(dgvProducts);
            Controls.Add(btnSearch);
            Controls.Add(cboFilterCategory);
            Controls.Add(lblFilterCategory);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(cboCategory);
            Controls.Add(lblCategory);
            Controls.Add(txtStockQuantity);
            Controls.Add(lblStockQuantity);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(txtProductName);
            Controls.Add(lblProductName);
            Controls.Add(txtBarcode);
            Controls.Add(lblBarcode);
            Controls.Add(txtProductId);
            Controls.Add(lblProductId);
            Controls.Add(lblTitle);
            Name = "FormProductManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bách hóa Xanh An Phước - Quản lý Sản phẩm";
            Load += FormProductManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblProductId = null!;
        private Label lblBarcode = null!;
        private Label lblProductName = null!;
        private Label lblPrice = null!;
        private Label lblStockQuantity = null!;
        private Label lblCategory = null!;
        private Label lblKeyword = null!;
        private Label lblFilterCategory = null!;
        private TextBox txtProductId = null!;
        private TextBox txtBarcode = null!;
        private TextBox txtProductName = null!;
        private TextBox txtPrice = null!;
        private TextBox txtStockQuantity = null!;
        private ComboBox cboCategory = null!;
        private TextBox txtKeyword = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnSearch = null!;
        private DataGridView dgvProducts = null!;
    }
}

namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            lblCustomerId = new Label();
            lblCustomerName = new Label();
            lblPhoneNumber = new Label();
            lblAddress = new Label();
            lblRewardPoints = new Label();
            lblMembershipRank = new Label();
            lblKeyword = new Label();
            txtCustomerId = new TextBox();
            txtCustomerName = new TextBox();
            txtPhoneNumber = new TextBox();
            txtAddress = new TextBox();
            txtRewardPoints = new TextBox();
            cboMembershipRank = new ComboBox();
            txtKeyword = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            dgvCustomers = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 25);
            lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG (CUSTOMERS)";

            // lblCustomerId
            lblCustomerId.AutoSize = true;
            lblCustomerId.Location = new Point(20, 60);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(50, 15);
            lblCustomerId.Text = "Mã KH:";

            // txtCustomerId
            txtCustomerId.Location = new Point(125, 57);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.Size = new Size(110, 23);
            txtCustomerId.TabIndex = 0;

            // lblCustomerName
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(20, 95);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(92, 15);
            lblCustomerName.Text = "Tên khách hàng:";

            // txtCustomerName
            txtCustomerName.Location = new Point(125, 92);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(220, 23);
            txtCustomerName.TabIndex = 1;

            // lblPhoneNumber
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Location = new Point(20, 130);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(80, 15);
            lblPhoneNumber.Text = "Số điện thoại:";

            // txtPhoneNumber
            txtPhoneNumber.Location = new Point(125, 127);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(220, 23);
            txtPhoneNumber.TabIndex = 2;

            // lblAddress
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(370, 60);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(48, 15);
            lblAddress.Text = "Địa chỉ:";

            // txtAddress
            txtAddress.Location = new Point(465, 57);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(220, 23);
            txtAddress.TabIndex = 3;

            // lblRewardPoints
            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Location = new Point(370, 95);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Size = new Size(82, 15);
            lblRewardPoints.Text = "Điểm tích lũy:";

            // txtRewardPoints
            txtRewardPoints.Location = new Point(465, 92);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(100, 23);
            txtRewardPoints.TabIndex = 4;
            txtRewardPoints.Text = "0";

            // lblMembershipRank
            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Location = new Point(370, 130);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Size = new Size(65, 15);
            lblMembershipRank.Text = "Hạng thẻ:";

            // cboMembershipRank
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
            cboMembershipRank.Location = new Point(465, 127);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(150, 23);
            cboMembershipRank.TabIndex = 5;

            // btnLoad
            btnLoad.Location = new Point(710, 55);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 30);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;

            // btnAdd
            btnAdd.Location = new Point(710, 90);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 30);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // btnUpdate
            btnUpdate.Location = new Point(710, 125);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;

            // btnDelete
            btnDelete.Location = new Point(710, 160);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 30);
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
            txtKeyword.PlaceholderText = "Nhập tên hoặc SĐT...";
            txtKeyword.Size = new Size(340, 23);
            txtKeyword.TabIndex = 10;

            // btnSearch
            btnSearch.Location = new Point(480, 167);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 28);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // dgvCustomers
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(20, 212);
            dgvCustomers.MultiSelect = false;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.Size = new Size(790, 270);
            dgvCustomers.TabIndex = 12;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(830, 500);
            Controls.Add(dgvCustomers);
            Controls.Add(btnSearch);
            Controls.Add(txtKeyword);
            Controls.Add(lblKeyword);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(cboMembershipRank);
            Controls.Add(lblMembershipRank);
            Controls.Add(txtRewardPoints);
            Controls.Add(lblRewardPoints);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtPhoneNumber);
            Controls.Add(lblPhoneNumber);
            Controls.Add(txtCustomerName);
            Controls.Add(lblCustomerName);
            Controls.Add(txtCustomerId);
            Controls.Add(lblCustomerId);
            Controls.Add(lblTitle);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Khách hàng - MiniSupermarket";
            Load += FormCustomerManagement_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblCustomerId = null!;
        private Label lblCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private Label lblAddress = null!;
        private Label lblRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private Label lblKeyword = null!;
        private TextBox txtCustomerId = null!;
        private TextBox txtCustomerName = null!;
        private TextBox txtPhoneNumber = null!;
        private TextBox txtAddress = null!;
        private TextBox txtRewardPoints = null!;
        private ComboBox cboMembershipRank = null!;
        private TextBox txtKeyword = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnSearch = null!;
        private DataGridView dgvCustomers = null!;
    }
}

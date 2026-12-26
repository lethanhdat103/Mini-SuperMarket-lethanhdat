namespace MiniSupermarket.WinForms
{
    partial class FormSalesHistory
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
            panelToolbar = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dtpDate = new DateTimePicker();
            btnFilterDate = new Button();
            btnShowAll = new Button();
            btnReprintBill = new Button();
            btnCancelOrder = new Button();
            panelKpi = new Panel();
            cardCount = new Panel();
            lblCountCap = new Label();
            lblOrderCount = new Label();
            cardRev = new Panel();
            lblRevCap = new Label();
            lblShiftRevenue = new Label();
            cardItems = new Panel();
            lblItemsCap = new Label();
            lblItemsSold = new Label();
            panelDetails = new Panel();
            lblDetailHeader = new Label();
            dgvOrderDetails = new DataGridView();
            dgvOrders = new DataGridView();
            panelToolbar.SuspendLayout();
            panelKpi.SuspendLayout();
            cardCount.SuspendLayout();
            cardRev.SuspendLayout();
            cardItems.SuspendLayout();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // panelToolbar
            panelToolbar.BackColor = Color.White;
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.Height = 58;

            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(14, 16);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm mã HĐ, tên/SĐT khách...";
            txtSearch.Size = new Size(210, 24);

            btnSearch.BackColor = Color.FromArgb(37, 99, 235);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(230, 14);
            btnSearch.Size = new Size(65, 29);
            btnSearch.Text = "Tìm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            dtpDate.Font = new Font("Segoe UI", 9.5F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(306, 16);
            dtpDate.Size = new Size(125, 24);

            btnFilterDate.BackColor = Color.FromArgb(15, 118, 110);
            btnFilterDate.FlatAppearance.BorderSize = 0;
            btnFilterDate.FlatStyle = FlatStyle.Flat;
            btnFilterDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFilterDate.ForeColor = Color.White;
            btnFilterDate.Location = new Point(438, 14);
            btnFilterDate.Size = new Size(92, 29);
            btnFilterDate.Text = "Lọc ngày";
            btnFilterDate.UseVisualStyleBackColor = false;
            btnFilterDate.Click += btnFilterDate_Click;

            btnShowAll.BackColor = Color.FromArgb(100, 116, 139);
            btnShowAll.FlatAppearance.BorderSize = 0;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnShowAll.ForeColor = Color.White;
            btnShowAll.Location = new Point(537, 14);
            btnShowAll.Size = new Size(88, 29);
            btnShowAll.Text = "Tất cả";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;

            btnReprintBill.BackColor = Color.FromArgb(22, 163, 74);
            btnReprintBill.FlatAppearance.BorderSize = 0;
            btnReprintBill.FlatStyle = FlatStyle.Flat;
            btnReprintBill.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReprintBill.ForeColor = Color.White;
            btnReprintBill.Location = new Point(640, 14);
            btnReprintBill.Size = new Size(135, 29);
            btnReprintBill.Text = "🖨 In lại hóa đơn";
            btnReprintBill.UseVisualStyleBackColor = false;
            btnReprintBill.Click += btnReprintBill_Click;

            btnCancelOrder.BackColor = Color.FromArgb(220, 38, 38);
            btnCancelOrder.FlatAppearance.BorderSize = 0;
            btnCancelOrder.FlatStyle = FlatStyle.Flat;
            btnCancelOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelOrder.ForeColor = Color.White;
            btnCancelOrder.Location = new Point(784, 14);
            btnCancelOrder.Size = new Size(165, 29);
            btnCancelOrder.Text = "Hủy đơn & Hoàn kho";
            btnCancelOrder.UseVisualStyleBackColor = false;
            btnCancelOrder.Click += btnCancelOrder_Click;

            panelToolbar.Controls.Add(btnCancelOrder);
            panelToolbar.Controls.Add(btnReprintBill);
            panelToolbar.Controls.Add(btnShowAll);
            panelToolbar.Controls.Add(btnFilterDate);
            panelToolbar.Controls.Add(dtpDate);
            panelToolbar.Controls.Add(btnSearch);
            panelToolbar.Controls.Add(txtSearch);

            // panelKpi (3 thẻ KPI ca bán)
            panelKpi.BackColor = Color.FromArgb(244, 245, 247);
            panelKpi.Dock = DockStyle.Top;
            panelKpi.Height = 98;

            cardCount.BackColor = Color.FromArgb(37, 99, 235);
            cardCount.Location = new Point(14, 10);
            cardCount.Size = new Size(275, 78);
            lblCountCap.AutoSize = true;
            lblCountCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCountCap.ForeColor = Color.FromArgb(219, 234, 254);
            lblCountCap.Location = new Point(12, 10);
            lblCountCap.Text = "SỐ HÓA ĐƠN CA BÁN";
            lblOrderCount.AutoSize = false;
            lblOrderCount.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblOrderCount.ForeColor = Color.White;
            lblOrderCount.Location = new Point(12, 34);
            lblOrderCount.Size = new Size(250, 36);
            lblOrderCount.Text = "0";
            cardCount.Controls.Add(lblOrderCount);
            cardCount.Controls.Add(lblCountCap);

            cardRev.BackColor = Color.FromArgb(22, 163, 74);
            cardRev.Location = new Point(304, 10);
            cardRev.Size = new Size(340, 78);
            lblRevCap.AutoSize = true;
            lblRevCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRevCap.ForeColor = Color.FromArgb(220, 252, 231);
            lblRevCap.Location = new Point(12, 10);
            lblRevCap.Text = "TỔNG DOANH THU CA BÁN";
            lblShiftRevenue.AutoSize = false;
            lblShiftRevenue.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblShiftRevenue.ForeColor = Color.White;
            lblShiftRevenue.Location = new Point(12, 34);
            lblShiftRevenue.Size = new Size(315, 36);
            lblShiftRevenue.Text = "0 đ";
            cardRev.Controls.Add(lblShiftRevenue);
            cardRev.Controls.Add(lblRevCap);

            cardItems.BackColor = Color.FromArgb(124, 58, 237);
            cardItems.Location = new Point(659, 10);
            cardItems.Size = new Size(290, 78);
            lblItemsCap.AutoSize = true;
            lblItemsCap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItemsCap.ForeColor = Color.FromArgb(237, 233, 254);
            lblItemsCap.Location = new Point(12, 10);
            lblItemsCap.Text = "TỔNG SẢN PHẨM ĐÃ BÁN";
            lblItemsSold.AutoSize = false;
            lblItemsSold.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            lblItemsSold.ForeColor = Color.White;
            lblItemsSold.Location = new Point(12, 34);
            lblItemsSold.Size = new Size(265, 36);
            lblItemsSold.Text = "0";
            cardItems.Controls.Add(lblItemsSold);
            cardItems.Controls.Add(lblItemsCap);

            panelKpi.Controls.Add(cardItems);
            panelKpi.Controls.Add(cardRev);
            panelKpi.Controls.Add(cardCount);

            // panelDetails (Bottom — Chi tiết hóa đơn đang chọn)
            panelDetails.BackColor = Color.White;
            panelDetails.Dock = DockStyle.Bottom;
            panelDetails.Height = 205;

            lblDetailHeader.BackColor = Color.FromArgb(241, 245, 249);
            lblDetailHeader.Dock = DockStyle.Top;
            lblDetailHeader.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDetailHeader.ForeColor = Color.FromArgb(30, 41, 59);
            lblDetailHeader.Height = 30;
            lblDetailHeader.Padding = new Padding(10, 0, 0, 0);
            lblDetailHeader.Text = "CHI TIẾT MẶT HÀNG CỦA HÓA ĐƠN ĐANG CHỌN";
            lblDetailHeader.TextAlign = ContentAlignment.MiddleLeft;

            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.BackgroundColor = Color.White;
            dgvOrderDetails.BorderStyle = BorderStyle.None;
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Dock = DockStyle.Fill;
            dgvOrderDetails.MultiSelect = false;
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersVisible = false;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            panelDetails.Controls.Add(dgvOrderDetails);
            panelDetails.Controls.Add(lblDetailHeader);

            // dgvOrders (Center Fill — Danh sách hóa đơn)
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.FixedSingle;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.MultiSelect = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.CellClick += dgvOrders_CellClick;

            // FormSalesHistory
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1010, 620);
            Controls.Add(dgvOrders);
            Controls.Add(panelDetails);
            Controls.Add(panelKpi);
            Controls.Add(panelToolbar);
            Name = "FormSalesHistory";
            Text = "Hóa đơn & Tổng kết Ca bán";
            Load += FormSalesHistory_Load;
            panelToolbar.ResumeLayout(false);
            panelToolbar.PerformLayout();
            panelKpi.ResumeLayout(false);
            cardCount.ResumeLayout(false);
            cardCount.PerformLayout();
            cardRev.ResumeLayout(false);
            cardRev.PerformLayout();
            cardItems.ResumeLayout(false);
            cardItems.PerformLayout();
            panelDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }

        private Panel panelToolbar = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private DateTimePicker dtpDate = null!;
        private Button btnFilterDate = null!;
        private Button btnShowAll = null!;
        private Button btnReprintBill = null!;
        private Button btnCancelOrder = null!;
        private Panel panelKpi = null!;
        private Panel cardCount = null!;
        private Label lblCountCap = null!;
        private Label lblOrderCount = null!;
        private Panel cardRev = null!;
        private Label lblRevCap = null!;
        private Label lblShiftRevenue = null!;
        private Panel cardItems = null!;
        private Label lblItemsCap = null!;
        private Label lblItemsSold = null!;
        private Panel panelDetails = null!;
        private Label lblDetailHeader = null!;
        private DataGridView dgvOrderDetails = null!;
        private DataGridView dgvOrders = null!;
    }
}

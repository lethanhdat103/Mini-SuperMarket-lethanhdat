namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            panelFilter = new Panel();
            lblPickDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            btnShowAll = new Button();
            panelCards = new Panel();
            cardOrders = new Panel();
            lblOrdersCaption = new Label();
            lblTotalOrders = new Label();
            cardRevenue = new Panel();
            lblRevenueCaption = new Label();
            lblTotalRevenue = new Label();
            cardBestSeller = new Panel();
            lblBestSellerCaption = new Label();
            lblBestSeller = new Label();
            dgvOrders = new DataGridView();
            panelFilter.SuspendLayout();
            panelCards.SuspendLayout();
            cardOrders.SuspendLayout();
            cardRevenue.SuspendLayout();
            cardBestSeller.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            SuspendLayout();

            // panelFilter
            panelFilter.BackColor = Color.White;
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Height = 64;

            lblPickDate.AutoSize = true;
            lblPickDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPickDate.Location = new Point(18, 22);
            lblPickDate.Text = "Chọn ngày báo cáo:";

            dtpReportDate.Font = new Font("Segoe UI", 10F);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Location = new Point(165, 18);
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(150, 25);
            dtpReportDate.Value = new DateTime(2026, 10, 1);

            btnRunReport.BackColor = Color.FromArgb(37, 99, 235);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(330, 15);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(135, 32);
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            btnShowAll.BackColor = Color.FromArgb(15, 118, 110);
            btnShowAll.Cursor = Cursors.Hand;
            btnShowAll.FlatAppearance.BorderSize = 0;
            btnShowAll.FlatStyle = FlatStyle.Flat;
            btnShowAll.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnShowAll.ForeColor = Color.White;
            btnShowAll.Location = new Point(478, 15);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(165, 32);
            btnShowAll.Text = "Tổng hợp toàn bộ";
            btnShowAll.UseVisualStyleBackColor = false;
            btnShowAll.Click += btnShowAll_Click;

            panelFilter.Controls.Add(btnShowAll);
            panelFilter.Controls.Add(btnRunReport);
            panelFilter.Controls.Add(dtpReportDate);
            panelFilter.Controls.Add(lblPickDate);

            // panelCards (3 thẻ KPI nổi bật)
            panelCards.BackColor = Color.FromArgb(244, 245, 247);
            panelCards.Dock = DockStyle.Top;
            panelCards.Height = 140;

            // Card 1: Tổng số hóa đơn (Xanh dương)
            cardOrders.BackColor = Color.FromArgb(37, 99, 235);
            cardOrders.Location = new Point(15, 14);
            cardOrders.Size = new Size(280, 110);

            lblOrdersCaption.AutoSize = true;
            lblOrdersCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrdersCaption.ForeColor = Color.FromArgb(219, 234, 254);
            lblOrdersCaption.Location = new Point(16, 14);
            lblOrdersCaption.Text = "TỔNG SỐ HÓA ĐƠN";

            lblTotalOrders.AutoSize = false;
            lblTotalOrders.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalOrders.ForeColor = Color.White;
            lblTotalOrders.Location = new Point(16, 44);
            lblTotalOrders.Name = "lblTotalOrders";
            lblTotalOrders.Size = new Size(248, 50);
            lblTotalOrders.Text = "0";

            cardOrders.Controls.Add(lblTotalOrders);
            cardOrders.Controls.Add(lblOrdersCaption);

            // Card 2: Tổng doanh thu (Xanh lá)
            cardRevenue.BackColor = Color.FromArgb(22, 163, 74);
            cardRevenue.Location = new Point(315, 14);
            cardRevenue.Size = new Size(320, 110);

            lblRevenueCaption.AutoSize = true;
            lblRevenueCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblRevenueCaption.ForeColor = Color.FromArgb(220, 252, 231);
            lblRevenueCaption.Location = new Point(16, 14);
            lblRevenueCaption.Text = "TỔNG DOANH THU";

            lblTotalRevenue.AutoSize = false;
            lblTotalRevenue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalRevenue.ForeColor = Color.White;
            lblTotalRevenue.Location = new Point(16, 44);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(288, 50);
            lblTotalRevenue.Text = "0 đ";

            cardRevenue.Controls.Add(lblTotalRevenue);
            cardRevenue.Controls.Add(lblRevenueCaption);

            // Card 3: Mặt hàng bán chạy nhất (Cam)
            cardBestSeller.BackColor = Color.FromArgb(234, 88, 12);
            cardBestSeller.Location = new Point(655, 14);
            cardBestSeller.Size = new Size(340, 110);

            lblBestSellerCaption.AutoSize = true;
            lblBestSellerCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBestSellerCaption.ForeColor = Color.FromArgb(255, 237, 213);
            lblBestSellerCaption.Location = new Point(16, 14);
            lblBestSellerCaption.Text = "MẶT HÀNG BÁN CHẠY NHẤT";

            lblBestSeller.AutoSize = false;
            lblBestSeller.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBestSeller.ForeColor = Color.White;
            lblBestSeller.Location = new Point(16, 44);
            lblBestSeller.Name = "lblBestSeller";
            lblBestSeller.Size = new Size(308, 56);
            lblBestSeller.Text = "Chưa có dữ liệu";

            cardBestSeller.Controls.Add(lblBestSeller);
            cardBestSeller.Controls.Add(lblBestSellerCaption);

            panelCards.Controls.Add(cardBestSeller);
            panelCards.Controls.Add(cardRevenue);
            panelCards.Controls.Add(cardOrders);

            // dgvOrders
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.MultiSelect = false;
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // FormQuickReport (Dock order: Fill -> Top Cards -> Top Filter)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1020, 620);
            Controls.Add(dgvOrders);
            Controls.Add(panelCards);
            Controls.Add(panelFilter);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu nhanh";
            Load += FormQuickReport_Load;
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelCards.ResumeLayout(false);
            cardOrders.ResumeLayout(false);
            cardOrders.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            cardBestSeller.ResumeLayout(false);
            cardBestSeller.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            ResumeLayout(false);
        }

        private Panel panelFilter = null!;
        private Label lblPickDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private Button btnShowAll = null!;
        private Panel panelCards = null!;
        private Panel cardOrders = null!;
        private Label lblOrdersCaption = null!;
        private Label lblTotalOrders = null!;
        private Panel cardRevenue = null!;
        private Label lblRevenueCaption = null!;
        private Label lblTotalRevenue = null!;
        private Panel cardBestSeller = null!;
        private Label lblBestSellerCaption = null!;
        private Label lblBestSeller = null!;
        private DataGridView dgvOrders = null!;
    }
}

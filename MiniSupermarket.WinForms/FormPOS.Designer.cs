namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            panelRight = new Panel();
            panelLeft = new Panel();
            panelBarcodeBar = new Panel();
            lblBarcodePrompt = new Label();
            txtBarcode = new TextBox();
            btnAddBarcode = new Button();
            lblShortcutHint = new Label();
            dgvCart = new DataGridView();
            lblCheckoutHeader = new Label();
            lblPhone = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            panelRight.SuspendLayout();
            panelLeft.SuspendLayout();
            panelBarcodeBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // =================================================================
            // KHU VỰC PHẢI (35% — ~360px): Thông tin Khách hàng & Thanh toán
            // =================================================================
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(18);
            panelRight.Size = new Size(360, 640);
            panelRight.Name = "panelRight";

            lblCheckoutHeader.AutoSize = true;
            lblCheckoutHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCheckoutHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblCheckoutHeader.Location = new Point(18, 16);
            lblCheckoutHeader.Text = "THÔNG TIN THANH TOÁN";

            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPhone.Location = new Point(18, 56);
            lblPhone.Text = "SĐT Khách hàng thành viên (F3):";

            txtCustomerPhone.Font = new Font("Segoe UI", 11F);
            txtCustomerPhone.Location = new Point(18, 80);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "VD: 0903123456 (Enter để tra cứu)";
            txtCustomerPhone.Size = new Size(320, 27);
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            lblCustomerName.AutoSize = false;
            lblCustomerName.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.DimGray;
            lblCustomerName.Location = new Point(18, 114);
            lblCustomerName.Size = new Size(320, 36);
            lblCustomerName.Text = "Khách vãng lai";

            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTotalCaption.Location = new Point(18, 168);
            lblTotalCaption.Text = "TỔNG TIỀN THANH TOÁN:";

            lblTotalAmount.AutoSize = false;
            lblTotalAmount.BackColor = Color.FromArgb(240, 253, 244);
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(22, 163, 74);
            lblTotalAmount.Location = new Point(18, 195);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(320, 56);
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            lblCashCaption.AutoSize = true;
            lblCashCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCashCaption.Location = new Point(18, 270);
            lblCashCaption.Text = "Tiền khách đưa (VNĐ):";

            txtCashReceived.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            txtCashReceived.Location = new Point(18, 296);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.PlaceholderText = "Nhập số tiền khách đưa...";
            txtCashReceived.Size = new Size(320, 31);
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblChangeCaption.Location = new Point(18, 342);
            lblChangeCaption.Text = "Tiền thừa trả khách:";

            lblChange.AutoSize = false;
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.ForeColor = Color.Black;
            lblChange.Location = new Point(18, 368);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(320, 34);
            lblChange.Text = "0 đ";
            lblChange.TextAlign = ContentAlignment.MiddleRight;

            btnCheckout.BackColor = Color.FromArgb(21, 128, 61);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(18, 430);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(320, 52);
            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.BackColor = Color.FromArgb(220, 38, 38);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(18, 496);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(320, 42);
            btnClearCart.Text = "HỦY GIỎ HÀNG (Esc)";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            panelRight.Controls.Add(btnClearCart);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(lblChangeCaption);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblCashCaption);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblTotalCaption);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(lblPhone);
            panelRight.Controls.Add(lblCheckoutHeader);

            // =================================================================
            // KHU VỰC TRÁI (65% — Dock Fill): Quét Barcode & Giỏ hàng
            // =================================================================
            panelLeft.BackColor = Color.FromArgb(244, 245, 247);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Padding = new Padding(10, 10, 14, 10);
            panelLeft.Name = "panelLeft";

            panelBarcodeBar.BackColor = Color.White;
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Height = 84;
            panelBarcodeBar.Padding = new Padding(12);

            lblBarcodePrompt.AutoSize = true;
            lblBarcodePrompt.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBarcodePrompt.Location = new Point(14, 10);
            lblBarcodePrompt.Text = "Quét mã vạch sản phẩm (F2 — nhấn Enter để thêm vào giỏ):";

            txtBarcode.Font = new Font("Segoe UI", 12F);
            txtBarcode.Location = new Point(14, 36);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "VD: 893456789001, 893456789005, 893456789009...";
            txtBarcode.Size = new Size(460, 29);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.BackColor = Color.FromArgb(37, 99, 235);
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.Location = new Point(485, 35);
            btnAddBarcode.Size = new Size(120, 31);
            btnAddBarcode.Text = "+ Thêm SP";
            btnAddBarcode.UseVisualStyleBackColor = false;
            btnAddBarcode.Click += btnAddBarcode_Click;

            panelBarcodeBar.Controls.Add(btnAddBarcode);
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Controls.Add(lblBarcodePrompt);

            lblShortcutHint.Dock = DockStyle.Bottom;
            lblShortcutHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblShortcutHint.ForeColor = Color.DimGray;
            lblShortcutHint.Height = 24;
            lblShortcutHint.Text = "Phím tắt POS:  [F2] Quét mã vạch  |  [F3] Nhập SĐT thành viên  |  [F9] Thanh toán  |  [Esc] Hủy giỏ hàng";
            lblShortcutHint.TextAlign = ContentAlignment.MiddleLeft;

            dgvCart.AllowUserToAddRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelBarcodeBar);
            panelLeft.Controls.Add(lblShortcutHint);

            // FormPOS
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1030, 640);
            Controls.Add(panelLeft);
            Controls.Add(panelRight);
            KeyPreview = true;
            Name = "FormPOS";
            Text = "Bán hàng Quầy POS";
            Load += FormPOS_Load;
            KeyDown += FormPOS_KeyDown;
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelBarcodeBar.ResumeLayout(false);
            panelBarcodeBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
        }

        private Panel panelRight = null!;
        private Panel panelLeft = null!;
        private Panel panelBarcodeBar = null!;
        private Label lblBarcodePrompt = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private Label lblShortcutHint = null!;
        private DataGridView dgvCart = null!;
        private Label lblCheckoutHeader = null!;
        private Label lblPhone = null!;
        private TextBox txtCustomerPhone = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalAmount = null!;
        private Label lblCashCaption = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChangeCaption = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
    }
}

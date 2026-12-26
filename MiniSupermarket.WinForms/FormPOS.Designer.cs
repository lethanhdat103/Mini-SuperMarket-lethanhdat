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
            lblQuickSearch = new Label();
            txtQuickSearch = new TextBox();
            lblManualSelect = new Label();
            cboManualProduct = new ComboBox();
            lblManualQty = new Label();
            nudManualQty = new NumericUpDown();
            btnAddManual = new Button();
            dgvQuickProducts = new DataGridView();
            panelCartActions = new Panel();
            lblCartHeading = new Label();
            btnIncQty = new Button();
            btnDecQty = new Button();
            btnRemoveItem = new Button();
            lblShortcutHint = new Label();
            dgvCart = new DataGridView();
            lblCheckoutHeader = new Label();
            lblPhone = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerName = new Label();
            lblDiscount = new Label();
            nudDiscountPercent = new NumericUpDown();
            lblSubTotal = new Label();
            lblTotalCaption = new Label();
            lblTotalAmount = new Label();
            lblPaymentMethod = new Label();
            cboPaymentMethod = new ComboBox();
            lblCashCaption = new Label();
            txtCashReceived = new TextBox();
            btnCash50 = new Button();
            btnCash100 = new Button();
            btnCash200 = new Button();
            btnCash500 = new Button();
            btnCashExact = new Button();
            lblChangeCaption = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            panelRight.SuspendLayout();
            panelLeft.SuspendLayout();
            panelBarcodeBar.SuspendLayout();
            panelCartActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuickProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDiscountPercent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudManualQty).BeginInit();
            SuspendLayout();

            // =================================================================
            // KHU VỰC PHẢI (35% — 375px): Khách hàng, Giảm giá, Thanh toán
            // =================================================================
            panelRight.BackColor = Color.White;
            panelRight.Dock = DockStyle.Right;
            panelRight.Padding = new Padding(16);
            panelRight.Size = new Size(375, 640);
            panelRight.Name = "panelRight";

            lblCheckoutHeader.AutoSize = true;
            lblCheckoutHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblCheckoutHeader.ForeColor = Color.FromArgb(24, 30, 48);
            lblCheckoutHeader.Location = new Point(16, 12);
            lblCheckoutHeader.Text = "THÔNG TIN THANH TOÁN";

            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPhone.Location = new Point(16, 44);
            lblPhone.Text = "SĐT Khách hàng thành viên (F3):";

            txtCustomerPhone.Font = new Font("Segoe UI", 10.5F);
            txtCustomerPhone.Location = new Point(16, 65);
            txtCustomerPhone.Name = "txtCustomerPhone";
            txtCustomerPhone.PlaceholderText = "VD: 0903123456 (Enter tra cứu)";
            txtCustomerPhone.Size = new Size(340, 26);
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.Leave += txtCustomerPhone_Leave;

            lblCustomerName.AutoSize = false;
            lblCustomerName.Font = new Font("Segoe UI", 8.8F, FontStyle.Italic);
            lblCustomerName.ForeColor = Color.DimGray;
            lblCustomerName.Location = new Point(16, 95);
            lblCustomerName.Size = new Size(340, 22);
            lblCustomerName.Text = "Khách vãng lai (Giảm 0%)";

            lblDiscount.AutoSize = true;
            lblDiscount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDiscount.Location = new Point(16, 126);
            lblDiscount.Text = "Giảm giá (%):";

            nudDiscountPercent.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nudDiscountPercent.Location = new Point(112, 122);
            nudDiscountPercent.Maximum = 50;
            nudDiscountPercent.Minimum = 0;
            nudDiscountPercent.Name = "nudDiscountPercent";
            nudDiscountPercent.Size = new Size(65, 25);
            nudDiscountPercent.ValueChanged += nudDiscountPercent_ValueChanged;

            lblPaymentMethod.AutoSize = true;
            lblPaymentMethod.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPaymentMethod.Location = new Point(188, 126);
            lblPaymentMethod.Text = "HTTT:";

            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Font = new Font("Segoe UI", 9.5F);
            cboPaymentMethod.Location = new Point(232, 122);
            cboPaymentMethod.Name = "cboPaymentMethod";
            cboPaymentMethod.Size = new Size(124, 24);
            cboPaymentMethod.SelectedIndexChanged += cboPaymentMethod_SelectedIndexChanged;

            lblSubTotal.AutoSize = false;
            lblSubTotal.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblSubTotal.ForeColor = Color.DimGray;
            lblSubTotal.Location = new Point(16, 156);
            lblSubTotal.Size = new Size(340, 20);
            lblSubTotal.Text = "Tạm tính: 0 đ   |   Giảm: -0 đ";

            lblTotalCaption.AutoSize = true;
            lblTotalCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalCaption.Location = new Point(16, 180);
            lblTotalCaption.Text = "TỔNG TIỀN PHẢI THU:";

            lblTotalAmount.AutoSize = false;
            lblTotalAmount.BackColor = Color.FromArgb(240, 253, 244);
            lblTotalAmount.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(22, 163, 74);
            lblTotalAmount.Location = new Point(16, 202);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(340, 50);
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;

            lblCashCaption.AutoSize = true;
            lblCashCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCashCaption.Location = new Point(16, 262);
            lblCashCaption.Text = "Tiền khách đưa (VNĐ):";

            txtCashReceived.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            txtCashReceived.Location = new Point(16, 284);
            txtCashReceived.Name = "txtCashReceived";
            txtCashReceived.PlaceholderText = "Nhập tiền mặt...";
            txtCashReceived.Size = new Size(340, 30);
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            // Hàng 5 nút mệnh giá nhanh
            ConfigureQuickCashButton(btnCash50, "50K", "50000", 16, 322, 62);
            ConfigureQuickCashButton(btnCash100, "100K", "100000", 83, 322, 64);
            ConfigureQuickCashButton(btnCash200, "200K", "200000", 152, 322, 64);
            ConfigureQuickCashButton(btnCash500, "500K", "500000", 221, 322, 64);
            ConfigureQuickCashButton(btnCashExact, "Đủ", "EXACT", 290, 322, 66);

            lblChangeCaption.AutoSize = true;
            lblChangeCaption.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChangeCaption.Location = new Point(16, 362);
            lblChangeCaption.Text = "Tiền thừa trả khách:";

            lblChange.AutoSize = false;
            lblChange.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblChange.ForeColor = Color.Black;
            lblChange.Location = new Point(16, 384);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(340, 32);
            lblChange.Text = "0 đ";
            lblChange.TextAlign = ContentAlignment.MiddleRight;

            btnCheckout.BackColor = Color.FromArgb(21, 128, 61);
            btnCheckout.Cursor = Cursors.Hand;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(16, 430);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(340, 50);
            btnCheckout.Text = "THANH TOÁN & IN BILL (F9)";
            btnCheckout.UseVisualStyleBackColor = false;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.BackColor = Color.FromArgb(220, 38, 38);
            btnClearCart.Cursor = Cursors.Hand;
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Location = new Point(16, 492);
            btnClearCart.Name = "btnClearCart";
            btnClearCart.Size = new Size(340, 40);
            btnClearCart.Text = "HỦY GIỎ HÀNG (Esc)";
            btnClearCart.UseVisualStyleBackColor = false;
            btnClearCart.Click += btnClearCart_Click;

            panelRight.Controls.Add(btnClearCart);
            panelRight.Controls.Add(btnCheckout);
            panelRight.Controls.Add(lblChange);
            panelRight.Controls.Add(lblChangeCaption);
            panelRight.Controls.Add(btnCashExact);
            panelRight.Controls.Add(btnCash500);
            panelRight.Controls.Add(btnCash200);
            panelRight.Controls.Add(btnCash100);
            panelRight.Controls.Add(btnCash50);
            panelRight.Controls.Add(txtCashReceived);
            panelRight.Controls.Add(lblCashCaption);
            panelRight.Controls.Add(lblTotalAmount);
            panelRight.Controls.Add(lblTotalCaption);
            panelRight.Controls.Add(lblSubTotal);
            panelRight.Controls.Add(cboPaymentMethod);
            panelRight.Controls.Add(lblPaymentMethod);
            panelRight.Controls.Add(nudDiscountPercent);
            panelRight.Controls.Add(lblDiscount);
            panelRight.Controls.Add(lblCustomerName);
            panelRight.Controls.Add(txtCustomerPhone);
            panelRight.Controls.Add(lblPhone);
            panelRight.Controls.Add(lblCheckoutHeader);

            // =================================================================
            // KHU VỰC TRÁI (65% — Dock Fill): Quét mã, Chọn nhanh SP & Giỏ hàng
            // =================================================================
            panelLeft.BackColor = Color.FromArgb(244, 245, 247);
            panelLeft.Dock = DockStyle.Fill;
            panelLeft.Padding = new Padding(8, 8, 12, 8);
            panelLeft.Name = "panelLeft";

            panelBarcodeBar.BackColor = Color.White;
            panelBarcodeBar.Dock = DockStyle.Top;
            panelBarcodeBar.Height = 112;

            lblBarcodePrompt.AutoSize = true;
            lblBarcodePrompt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBarcodePrompt.Location = new Point(12, 8);
            lblBarcodePrompt.Text = "Quét mã vạch (F2 + Enter):";

            txtBarcode.Font = new Font("Segoe UI", 10F);
            txtBarcode.Location = new Point(12, 28);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.PlaceholderText = "VD: 893456789001...";
            txtBarcode.Size = new Size(205, 25);
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            btnAddBarcode.BackColor = Color.FromArgb(37, 99, 235);
            btnAddBarcode.Cursor = Cursors.Hand;
            btnAddBarcode.FlatAppearance.BorderSize = 0;
            btnAddBarcode.FlatStyle = FlatStyle.Flat;
            btnAddBarcode.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddBarcode.ForeColor = Color.White;
            btnAddBarcode.Location = new Point(223, 27);
            btnAddBarcode.Size = new Size(92, 27);
            btnAddBarcode.Text = "+ Thêm mã";
            btnAddBarcode.UseVisualStyleBackColor = false;
            btnAddBarcode.Click += btnAddBarcode_Click;

            lblQuickSearch.AutoSize = true;
            lblQuickSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuickSearch.Location = new Point(330, 8);
            lblQuickSearch.Text = "Lọc nhanh bảng SP bên dưới:";

            txtQuickSearch.Font = new Font("Segoe UI", 10F);
            txtQuickSearch.Location = new Point(330, 28);
            txtQuickSearch.Name = "txtQuickSearch";
            txtQuickSearch.PlaceholderText = "Gõ tên SP (VD: Coca, Sữa, Mì)...";
            txtQuickSearch.Size = new Size(280, 25);
            txtQuickSearch.TextChanged += txtQuickSearch_TextChanged;

            // Hàng 2: Chọn sản phẩm thủ công bằng ComboBox + Số lượng
            lblManualSelect.AutoSize = true;
            lblManualSelect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblManualSelect.Location = new Point(12, 72);
            lblManualSelect.Text = "Chọn SP thủ công:";

            cboManualProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboManualProduct.Font = new Font("Segoe UI", 9.5F);
            cboManualProduct.Location = new Point(130, 68);
            cboManualProduct.Name = "cboManualProduct";
            cboManualProduct.Size = new Size(275, 24);

            lblManualQty.AutoSize = true;
            lblManualQty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblManualQty.Location = new Point(414, 72);
            lblManualQty.Text = "SL:";

            nudManualQty.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            nudManualQty.Location = new Point(440, 68);
            nudManualQty.Maximum = 999;
            nudManualQty.Minimum = 1;
            nudManualQty.Name = "nudManualQty";
            nudManualQty.Size = new Size(56, 24);
            nudManualQty.Value = 1;

            btnAddManual.BackColor = Color.FromArgb(22, 163, 74);
            btnAddManual.Cursor = Cursors.Hand;
            btnAddManual.FlatAppearance.BorderSize = 0;
            btnAddManual.FlatStyle = FlatStyle.Flat;
            btnAddManual.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddManual.ForeColor = Color.White;
            btnAddManual.Location = new Point(504, 67);
            btnAddManual.Name = "btnAddManual";
            btnAddManual.Size = new Size(106, 27);
            btnAddManual.Text = "+ Chọn vào giỏ";
            btnAddManual.UseVisualStyleBackColor = false;
            btnAddManual.Click += btnAddManual_Click;

            panelBarcodeBar.Controls.Add(btnAddManual);
            panelBarcodeBar.Controls.Add(nudManualQty);
            panelBarcodeBar.Controls.Add(lblManualQty);
            panelBarcodeBar.Controls.Add(cboManualProduct);
            panelBarcodeBar.Controls.Add(lblManualSelect);
            panelBarcodeBar.Controls.Add(txtQuickSearch);
            panelBarcodeBar.Controls.Add(lblQuickSearch);
            panelBarcodeBar.Controls.Add(btnAddBarcode);
            panelBarcodeBar.Controls.Add(txtBarcode);
            panelBarcodeBar.Controls.Add(lblBarcodePrompt);

            // Bảng chọn nhanh sản phẩm (click đúp thêm vào giỏ)
            dgvQuickProducts.AllowUserToAddRows = false;
            dgvQuickProducts.BackgroundColor = Color.White;
            dgvQuickProducts.BorderStyle = BorderStyle.FixedSingle;
            dgvQuickProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvQuickProducts.Dock = DockStyle.Top;
            dgvQuickProducts.Height = 165;
            dgvQuickProducts.MultiSelect = false;
            dgvQuickProducts.Name = "dgvQuickProducts";
            dgvQuickProducts.ReadOnly = true;
            dgvQuickProducts.RowHeadersVisible = false;
            dgvQuickProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuickProducts.CellDoubleClick += dgvQuickProducts_CellDoubleClick;

            // Thanh điều chỉnh số lượng giỏ hàng (+ / - / Xóa món)
            panelCartActions.BackColor = Color.FromArgb(241, 245, 249);
            panelCartActions.Dock = DockStyle.Top;
            panelCartActions.Height = 42;

            lblCartHeading.AutoSize = true;
            lblCartHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCartHeading.ForeColor = Color.FromArgb(30, 41, 59);
            lblCartHeading.Location = new Point(10, 11);
            lblCartHeading.Text = "GIỎ HÀNG HIỆN TẠI:";

            btnIncQty.BackColor = Color.FromArgb(22, 163, 74);
            btnIncQty.FlatAppearance.BorderSize = 0;
            btnIncQty.FlatStyle = FlatStyle.Flat;
            btnIncQty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIncQty.ForeColor = Color.White;
            btnIncQty.Location = new Point(175, 6);
            btnIncQty.Size = new Size(92, 30);
            btnIncQty.Text = "+ Tăng SL";
            btnIncQty.UseVisualStyleBackColor = false;
            btnIncQty.Click += btnIncQty_Click;

            btnDecQty.BackColor = Color.FromArgb(217, 119, 6);
            btnDecQty.FlatAppearance.BorderSize = 0;
            btnDecQty.FlatStyle = FlatStyle.Flat;
            btnDecQty.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDecQty.ForeColor = Color.White;
            btnDecQty.Location = new Point(275, 6);
            btnDecQty.Size = new Size(92, 30);
            btnDecQty.Text = "- Giảm SL";
            btnDecQty.UseVisualStyleBackColor = false;
            btnDecQty.Click += btnDecQty_Click;

            btnRemoveItem.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoveItem.FlatAppearance.BorderSize = 0;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.White;
            btnRemoveItem.Location = new Point(375, 6);
            btnRemoveItem.Size = new Size(105, 30);
            btnRemoveItem.Text = "Xóa món";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;

            panelCartActions.Controls.Add(btnRemoveItem);
            panelCartActions.Controls.Add(btnDecQty);
            panelCartActions.Controls.Add(btnIncQty);
            panelCartActions.Controls.Add(lblCartHeading);

            lblShortcutHint.Dock = DockStyle.Bottom;
            lblShortcutHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblShortcutHint.ForeColor = Color.DimGray;
            lblShortcutHint.Height = 22;
            lblShortcutHint.Text = "Phím tắt: [F2] Quét mã  |  [F3] SĐT thành viên  |  [F9] Thanh toán & In bill  |  [Esc] Hủy giỏ  |  Click đúp SP để thêm nhanh";
            lblShortcutHint.TextAlign = ContentAlignment.MiddleLeft;

            dgvCart.AllowUserToAddRows = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.FixedSingle;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.MultiSelect = false;
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Thứ tự Dock trong panelLeft: Fill -> Bottom -> Top (dưới lên trên)
            panelLeft.Controls.Add(dgvCart);
            panelLeft.Controls.Add(panelCartActions);
            panelLeft.Controls.Add(dgvQuickProducts);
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
            panelCartActions.ResumeLayout(false);
            panelCartActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuickProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDiscountPercent).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudManualQty).EndInit();
            ResumeLayout(false);
        }

        private void ConfigureQuickCashButton(Button btn, string text, string tag, int x, int y, int width)
        {
            btn.BackColor = Color.FromArgb(226, 232, 240);
            btn.Cursor = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btn.ForeColor = Color.FromArgb(30, 41, 59);
            btn.Location = new Point(x, y);
            btn.Size = new Size(width, 28);
            btn.Tag = tag;
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
            btn.Click += QuickCash_Click;
        }

        private Panel panelRight = null!;
        private Panel panelLeft = null!;
        private Panel panelBarcodeBar = null!;
        private Label lblBarcodePrompt = null!;
        private TextBox txtBarcode = null!;
        private Button btnAddBarcode = null!;
        private Label lblQuickSearch = null!;
        private TextBox txtQuickSearch = null!;
        private Label lblManualSelect = null!;
        private ComboBox cboManualProduct = null!;
        private Label lblManualQty = null!;
        private NumericUpDown nudManualQty = null!;
        private Button btnAddManual = null!;
        private DataGridView dgvQuickProducts = null!;
        private Panel panelCartActions = null!;
        private Label lblCartHeading = null!;
        private Button btnIncQty = null!;
        private Button btnDecQty = null!;
        private Button btnRemoveItem = null!;
        private Label lblShortcutHint = null!;
        private DataGridView dgvCart = null!;
        private Label lblCheckoutHeader = null!;
        private Label lblPhone = null!;
        private TextBox txtCustomerPhone = null!;
        private Label lblCustomerName = null!;
        private Label lblDiscount = null!;
        private NumericUpDown nudDiscountPercent = null!;
        private Label lblSubTotal = null!;
        private Label lblTotalCaption = null!;
        private Label lblTotalAmount = null!;
        private Label lblPaymentMethod = null!;
        private ComboBox cboPaymentMethod = null!;
        private Label lblCashCaption = null!;
        private TextBox txtCashReceived = null!;
        private Button btnCash50 = null!;
        private Button btnCash100 = null!;
        private Button btnCash200 = null!;
        private Button btnCash500 = null!;
        private Button btnCashExact = null!;
        private Label lblChangeCaption = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
    }
}

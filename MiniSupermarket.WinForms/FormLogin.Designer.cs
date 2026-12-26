namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            lblSubtitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            lblHint = new Label();
            SuspendLayout();

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(75, 22);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(275, 25);
            lblTitle.Text = "ĐĂNG NHẬP HỆ THỐNG";

            // lblSubtitle
            lblSubtitle.AutoSize = true;
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(78, 52);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(265, 15);
            lblSubtitle.Text = "POS & Danh mục — Bách hóa Xanh An Phước";

            // lblUser
            lblUser.AutoSize = true;
            lblUser.Location = new Point(40, 95);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(62, 15);
            lblUser.Text = "Tài khoản:";

            // txtUser
            txtUser.Location = new Point(125, 92);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "admin01, cashier01 hoặc ware01";
            txtUser.Size = new Size(245, 23);
            txtUser.TabIndex = 0;

            // lblPass
            lblPass.AutoSize = true;
            lblPass.Location = new Point(40, 135);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(60, 15);
            lblPass.Text = "Mật khẩu:";

            // txtPass
            txtPass.Location = new Point(125, 132);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "Nhập mật khẩu...";
            txtPass.Size = new Size(245, 23);
            txtPass.TabIndex = 1;
            txtPass.UseSystemPasswordChar = true;

            // btnLogin
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(125, 175);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(245, 36);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;

            // lblHint
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(25, 225);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(370, 15);
            lblHint.Text = "Mẫu (MK 123456): admin01 | cashier01 | ware01";

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(415, 260);
            Controls.Add(lblHint);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(lblPass);
            Controls.Add(txtUser);
            Controls.Add(lblUser);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Bách hóa Xanh An Phước";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblUser = null!;
        private Label lblPass = null!;
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;
        private Label lblHint = null!;
    }
}

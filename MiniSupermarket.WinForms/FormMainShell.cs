using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Biến lưu trữ Form con đang được kích hoạt hiển thị trong panelMainContent
        private Form? _activeForm = null;
        private readonly DateTime _shiftStartTime = DateTime.Now;

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            // 1. Hiển thị thông tin phiên người dùng đăng nhập
            string displayName = string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
                ? SessionManager.CurrentUsername
                : $"{SessionManager.CurrentUsername} ({SessionManager.CurrentFullName})";
            lblUserInfo.Text = $"Nhân viên: {displayName}  |  Vai trò: [{SessionManager.CurrentRole}]";

            // 2. Kích hoạt phân quyền giao diện theo vai trò (Role-Based Access Control)
            ApplyRolePermissions(SessionManager.CurrentRole);

            // 3. Mở màn hình mặc định tương ứng với vai trò
            OpenDefaultScreenByRole(SessionManager.CurrentRole);

            // 4. Khởi động đồng hồ ca trực thời gian thực
            UpdateClockLabel();
            timerClock.Start();
        }

        /// <summary>
        /// Hàm nhúng động một Form con vào vùng panelMainContent (Single-Form Architecture)
        /// </summary>
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            // Cảnh báo nếu Thu ngân rời màn hình POS khi giỏ hàng còn món chưa thanh toán
            if (_activeForm is FormPOS currentPos && currentPos.HasPendingCartItems && childForm is not FormPOS)
            {
                var warn = MessageBox.Show(
                    "Đơn hàng tại quầy POS chưa thanh toán, bạn có chắc muốn chuyển sang màn hình khác?",
                    "Cảnh báo đơn hàng chưa thanh toán",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (warn != DialogResult.Yes)
                {
                    childForm.Dispose();
                    return;
                }
            }

            // Đóng và giải phóng Form con cũ để tránh rò rỉ bộ nhớ (Memory Leak)
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;                        // Bỏ thuộc tính cửa sổ độc lập cấp cao nhất
            childForm.FormBorderStyle = FormBorderStyle.None;  // Bỏ viền và thanh điều khiển Windows
            childForm.Dock = DockStyle.Fill;                   // Tràn toàn bộ vùng panelMainContent

            panelMainContent.Controls.Clear();                 // Dọn dẹp màn hình cũ
            panelMainContent.Controls.Add(childForm);          // Thêm form mới vào vùng chứa
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle.ToUpper();             // Đồng bộ tên màn hình trên Header
            childForm.BringToFront();
            childForm.Show();
        }

        /// <summary>
        /// Làm nổi bật nút menu bên Sidebar đang được chọn
        /// </summary>
        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                {
                    btn.BackColor = Color.FromArgb(24, 30, 48); // Màu xanh đen gốc
                }
            }

            activeButton.BackColor = Color.FromArgb(41, 100, 180); // Màu xanh active nổi bật
        }

        /// <summary>
        /// Lớp bảo vệ 1 (UI Visibility): Phân định quyền truy cập hiển thị trên Sidebar theo vai trò
        /// </summary>
        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    // Quản trị viên: Có toàn quyền sử dụng tất cả các nút
                    btnPOS.Visible = true;
                    btnSalesHistory.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    // Thu ngân: Bán hàng POS, Hóa đơn & Tổng kết ca bán, và Quản lý Khách hàng thành viên
                    btnPOS.Visible = true;
                    btnSalesHistory.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    // Thủ kho: Chỉ quản lý Danh mục nhóm hàng và Sản phẩm tồn kho
                    btnPOS.Visible = false;
                    btnSalesHistory.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.Retry;
                    this.Close();
                    break;
            }
        }

        /// <summary>
        /// Điều hướng ngay vào màn hình đúng chuyên môn của từng vai trò sau khi đăng nhập
        /// </summary>
        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpper())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;

                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;

                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        // =========================================================================
        // CÁC SỰ KIỆN ĐIỀU HƯỚNG SIDEBAR (CÓ LỚP BẢO VỆ 2 - ACTION-LEVEL RBAC)
        // =========================================================================

        // 1. Bán hàng POS (Admin & Cashier)
        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show("Bạn không có quyền truy cập màn hình Bán hàng POS!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        // 1B. Hóa đơn & Tổng kết ca bán (Admin & Cashier)
        private void btnSalesHistory_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show("Bạn không có quyền xem Lịch sử Hóa đơn & Ca bán!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormSalesHistory(), "QUẢN LÝ HÓA ĐƠN & TỔNG KẾT CA BÁN", btnSalesHistory);
        }

        // 2. Quản lý Danh mục (Admin & Warehouse)
        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Warehouse")
            {
                MessageBox.Show("Bạn không có quyền truy cập Quản lý Danh mục!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        // 3. Quản lý Sản phẩm & Kho hàng (Admin & Warehouse)
        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Warehouse")
            {
                MessageBox.Show("Bạn không có quyền truy cập Quản lý Sản phẩm & Kho hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        // 4. Quản lý Khách hàng (Admin & Cashier)
        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin" && SessionManager.CurrentRole != "Cashier")
            {
                MessageBox.Show("Bạn không có quyền truy cập Quản lý Khách hàng!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        // 5. Báo cáo Doanh thu nhanh (Chỉ Admin — Phân quyền hai lớp Defense-in-Depth)
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT CA BÁN", btnReports);
        }

        // 6. Quản trị Tài khoản Người dùng (Chỉ Admin)
        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (SessionManager.CurrentRole != "Admin")
            {
                MessageBox.Show("Bạn không có quyền quản trị tài khoản hệ thống!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        // Sự kiện Đăng xuất phiên làm việc
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                timerClock.Stop();
                if (_activeForm != null)
                {
                    _activeForm.Close();
                    _activeForm.Dispose();
                    _activeForm = null;
                }

                SessionManager.Clear();
                this.DialogResult = DialogResult.Retry; // Trả tín hiệu để FormLogin hiển thị lại
                this.Close();
            }
        }

        // Phím tắt toàn cục trên FormMainShell (Ctrl+1: POS, Ctrl+2: Sản phẩm, Ctrl+L: Đăng xuất)
        private void FormMainShell_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1 && btnPOS.Visible)
            {
                btnPOS_Click(btnPOS, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.D2 && btnProduct.Visible)
            {
                btnProduct_Click(btnProduct, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.L)
            {
                btnLogout_Click(btnLogout, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }

        private void timerClock_Tick(object? sender, EventArgs e)
        {
            UpdateClockLabel();
        }

        private void UpdateClockLabel()
        {
            int minutes = (int)(DateTime.Now - _shiftStartTime).TotalMinutes;
            lblClock.Text = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss}  (Ca trực: {minutes} phút)";
        }

        private void FormMainShell_FormClosing(object? sender, FormClosingEventArgs e)
        {
            timerClock.Stop();
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
                _activeForm = null;
            }
        }
    }
}

# 🛒 PHẦN MỀM POS BÁN HÀNG & QUẢN LÝ DANH MỤC HÀNG HÓA — CỬA HÀNG BÁCH HÓA XANH AN PHƯỚC

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Phần mềm POS Bán hàng và Quản lý Danh mục Hàng hóa — Cửa hàng Bách hóa Xanh An Phước  
> **Tiến độ các buổi thực hành:**
> - **Buổi 1 (`buoi-1`):** RESTful Web API (In-Memory) & WinForms Client (CRUD & Tìm kiếm: Nhóm hàng, Vai trò, Khách hàng).
> - **Buổi 2 (`buoi-2`):** Bảo mật & Phân quyền JWT (`AuthController`, Swagger Authorize, Data Annotations, `FormLogin`, `SessionManager`).
> - **Buổi 3 (`buoi-3`):** Tích hợp **SQL Server & Entity Framework Core Code-First** đủ **6 bảng chuẩn 3NF** (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`), 5 Unique Index, Data Seeding toàn diện (>= 15 dòng/bảng), `GET /api/products/with-category`, `IsLowStock`.
> - **Buổi 4 (`buoi-4`):** Thiết kế kiến trúc **Single-Form Shell (`FormMainShell`)** gồm `panelSidebar` + `panelTopHeader` + `panelMainContent`, nhúng động các Form con (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormUserManagement`, `FormQuickReport`), **phân quyền 2 lớp (RBAC)** cho 3 vai trò **Admin / Cashier / Warehouse**, `UsersController` & `OrdersController` (Checkout Transaction + Báo cáo doanh thu nhanh).

---

## 🖥️ 1. Kiến trúc Single-Form Shell (`FormMainShell`) — Buổi 4

Ứng dụng WinForms vận hành tập trung trên **1 khung cửa sổ chính 1280×720**:
- **`panelSidebar` (`Dock = Left`, `Width = 230`, nền xanh đen `#181E30`):** Logo, 6 nút Flat Menu (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`, `btnUserManage`) có hiệu ứng `HighlightActiveButton` và chân trang `panelUserFooter` chứa nút **Đăng xuất (`btnLogout`)**.
- **`panelTopHeader` (`Dock = Top`, `Height = 60`, nền trắng):** Tiêu đề màn hình đồng bộ (`lblTitle`), thông tin nhân viên & vai trò (`lblUserInfo`) và đồng hồ ca trực thời gian thực (`lblClock`).
- **`panelMainContent` (`Dock = Fill`, nền `#F4F5F7`):** Vùng nhúng động Form con (`TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`), tự động đóng & giải phóng Form cũ (`_activeForm?.Close()` & `Dispose()`) để tránh rò rỉ bộ nhớ.

### Danh sách các Form con động
| Form con | Vai trò được phép | Chức năng chính |
| :--- | :--- | :--- |
| **`FormPOS`** | `Admin`, `Cashier` | Bố cục 65%–35%: quét mã vạch (Enter/F2), kiểm tra tồn kho, tra cứu SĐT thành viên (F3), tính tiền thừa tự động, thanh toán Transaction (F9), hủy giỏ hàng (Esc), cảnh báo nếu rời quầy khi giỏ chưa thanh toán |
| **`FormCategoryManagement`** | `Admin`, `Warehouse` | CRUD & tìm kiếm 15 nhóm hàng đồng bộ SQL Server |
| **`FormProductManagement`** | `Admin`, `Warehouse` | CRUD sản phẩm, ComboBox nhóm hàng, lọc theo nhóm, tìm theo tên/mã vạch, cột cảnh báo `IsLowStock` |
| **`FormCustomerManagement`** | `Admin`, `Cashier` | Xem/Tìm kiếm/Thêm/Sửa khách hàng thành viên; chỉ `Admin` được Xóa |
| **`FormQuickReport`** *(Mở rộng Buổi 4)* | Chỉ `Admin` | Chọn ngày / tổng hợp toàn bộ; 3 thẻ KPI màu (`lblTotalOrders`, `lblTotalRevenue`, `lblBestSeller`) + bảng hóa đơn từ SQL Server; bảo vệ **2 lớp** (ẩn nút + chặn logic trong `btnReports_Click`) |
| **`FormUserManagement`** | Chỉ `Admin` | Quản lý danh sách nhân viên (`dbo.Users`), tạo tài khoản mới, đặt lại mật khẩu, Khóa/Mở khóa (`IsActive`), xuất CSV |

---

## 🔐 2. Bảng Phân quyền 3 Vai trò (RBAC) & Bộ 15 Tài khoản Kiểm thử

| Vai trò | Màn hình mặc định sau Login | Menu hiển thị trên Sidebar | Quyền bị chặn tuyệt đối (2 lớp Client + API) |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | Đủ cả **6 nút** (`POS`, `Danh mục`, `Sản phẩm`, `Khách hàng`, `Báo cáo`, `Tài khoản`) | Không bị chặn (Toàn quyền hệ thống) |
| **Cashier** | `FormPOS` | Chỉ **2 nút** (`Bán hàng POS`, `Khách hàng`) | Quản lý kho/danh mục, sửa sản phẩm, xóa khách hàng, xem báo cáo doanh thu, quản trị tài khoản |
| **Warehouse** | `FormProductManagement` | Chỉ **2 nút** (`Quản lý Danh mục`, `Quản lý Sản phẩm`) | Bán hàng POS (`checkout`), quản lý khách hàng, xem báo cáo doanh thu, quản trị tài khoản |

### Bộ tài khoản kiểm thử nhanh (mật khẩu `123456`)
- **Admin:** `admin01`, `admin02`, `admin_backup`, `supervisor` *(hoặc `admin` / `admin@123` trong `dbo.Users`)*
- **Cashier:** `cashier01` .. `cashier06` *(hoặc `cashier01` / `cashier@123`)*
- **Warehouse:** `ware01` .. `ware05` *(hoặc `warehouse01` / `wh@123`)*
- **Tài khoản bị khóa:** `staff_lock` / `lock@123` → bị API từ chối `401`.

---

## 🗄️ 3. Cơ sở dữ liệu 6 bảng chuẩn 3NF (`LeThanhDat_BachHoaXanhAnPhuocDb`)

| Bảng SQL Server | Unique Index | Data Seeding |
| :--- | :--- | :-: |
| `dbo.Users` | `Username` | 15 |
| `dbo.Categories` | `CategoryName` | 15 |
| `dbo.Products` | `Barcode` | 20 |
| `dbo.Customers` | `PhoneNumber` | 15 |
| `dbo.Orders` | `OrderCode` | 15 |
| `dbo.OrderDetails` | FK `OrderId`, `ProductId` | 18 |

---

## 🚀 4. Hướng dẫn Chạy & Kiểm thử

1. **Cập nhật CSDL SQL Server Express (`.\SQLEXPRESS`):** Trong *Package Manager Console* (Default project = `MiniSupermarket.API`), chạy `Update-Database`.
2. **Chạy song song 2 project trên Visual Studio 2022 (`F5`):**
   - `MiniSupermarket.API` → Swagger UI: `https://localhost:7174/swagger`
   - `MiniSupermarket.WinForms` → Mở `FormLogin` → vào `FormMainShell`
3. **Kịch bản kiểm thử 3 vai trò:**
   - Đăng nhập `cashier01` / `123456` → vào thẳng **POS**, Sidebar chỉ hiện **POS** & **Khách hàng**. Thử gõ mã vạch `893456789001` nhấn Enter → bấm **THANH TOÁN (F9)**.
   - Bấm **Đăng xuất** → đăng nhập `ware01` / `123456` → vào thẳng **Sản phẩm**, Sidebar chỉ hiện **Danh mục** & **Sản phẩm**.
   - Bấm **Đăng xuất** → đăng nhập `admin01` / `123456` → hiện đủ **6 nút**, mở **Báo cáo Doanh thu** (`FormQuickReport`) và **Quản trị Tài khoản** (`FormUserManagement`).

---

## 👨‍💻 5. Tác giả

* **Họ tên sinh viên:** Lê Thành Đạt
* **MSSV:** 2124110145
* **Lớp học phần:** 229162

# 🛒 PHẦN MỀM POS BÁN HÀNG & QUẢN LÝ DANH MỤC HÀNG HÓA — CỬA HÀNG BÁCH HÓA XANH AN PHƯỚC

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Phần mềm POS Bán hàng và Quản lý Danh mục Hàng hóa — Cửa hàng Bách hóa Xanh An Phước  
> **Tiến độ hoàn thành trọn bộ 5 buổi thực hành (100%):**
> - **Buổi 1 (`buoi-1`):** RESTful Web API (In-Memory) & WinForms Client (CRUD & Tìm kiếm: Nhóm hàng, Vai trò, Khách hàng).
> - **Buổi 2 (`buoi-2`):** Bảo mật & Phân quyền JWT (`AuthController`, Swagger Authorize, Data Annotations, `FormLogin`, `SessionManager`).
> - **Buổi 3 (`buoi-3`):** Tích hợp **SQL Server & Entity Framework Core Code-First** đủ **6 bảng chuẩn 3NF** (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`), 5 Unique Index, Data Seeding toàn diện (>= 15 dòng/bảng), `GET /api/products/with-category`, `IsLowStock`.
> - **Buổi 4 (`buoi-4`):** Thiết kế **Single-Form Shell (`FormMainShell`)** gồm `panelSidebar` + `panelTopHeader` + `panelMainContent`, nhúng động Form con (`FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormUserManagement`, `FormQuickReport`), **phân quyền 2 lớp (RBAC)** cho 3 vai trò **Admin / Cashier / Warehouse**.
> - **Buổi 5 (`buoi-5`):** **ADO.NET Nâng cao, Stored Procedure & Giao dịch POS Checkout chuẩn ACID (`SqlTransaction`)**: `AdoProductController` (`SqlDataReader` + `DataTable`), 3 Stored Procedures (`sp_GetRevenueByCashier`, `sp_GetRevenueByDateRange`, `sp_GetTop5SellingProducts`), `ReportsController`, `CheckoutController` (Thanh toán đa bảng + Rollback khi hết kho + Hủy đơn hoàn trả tồn kho).

---

## ⚡ 1. Các phân hệ ADO.NET Nâng cao & Giao dịch ACID (Buổi 5)

### A. Tra cứu Barcode siêu tốc & Disconnected Cache (`AdoProductController`)
- `GET /api/ado-products/barcode/{barcode}` — Connected Mode (`SqlDataReader`, `SqlParameter("@Barcode")`), phản hồi < 100ms, trả `200 OK` hoặc `404 NotFound`.
- `GET /api/ado-products/disconnected-cache` — Disconnected Mode (`DataTable` + `SqlDataAdapter.Fill()`).
- `GET /api/ado-products/filter-stock?minStock=50` — Lọc sản phẩm tồn kho thấp bằng `SqlDataReader`.
- `GET /api/ado-products/count-by-category` — Đếm số mặt hàng theo danh mục bằng `DataTable`.

### B. Stored Procedures & Báo cáo Doanh thu (`ReportsController`)
Script SQL lưu tại `MiniSupermarket.API/Data/Buoi5_StoredProcedures.sql` (đã triển khai trên `LeThanhDat_BachHoaXanhAnPhuocDb`):
- **`sp_GetRevenueByCashier`** → `GET /api/Reports/revenue-by-cashier`: Thống kê tổng đơn, tổng doanh thu, tổng điểm thưởng theo từng thu ngân (`CommandType.StoredProcedure`, xử lý an toàn `DBNull.Value`).
- **`sp_GetRevenueByDateRange`** → `GET /api/Reports/revenue-by-date-range?fromDate=...&toDate=...`: Báo cáo doanh thu theo khoảng ngày.
- **`sp_GetTop5SellingProducts`** → `GET /api/Reports/top5-selling-products`: Top 5 sản phẩm bán chạy nhất.

### C. Thanh toán POS & Hủy đơn chuẩn ACID (`CheckoutController`)
- **`POST /api/Checkout`:** Bọc trọn 4 bước trong 1 `SqlTransaction`:
  1. `INSERT INTO Orders ... OUTPUT INSERTED.OrderId` (`ExecuteScalar`)
  2. Kiểm tra tồn kho thực tế (`SqlDataReader`) — nếu vượt tồn kho lập tức ném ngoại lệ và gọi **`transaction.Rollback()`** (`400 BadRequest`, không sinh hóa đơn rác)
  3. `INSERT INTO OrderDetails` + `UPDATE Products SET StockQuantity = StockQuantity - @Qty`
  4. `UPDATE Customers SET RewardPoints = RewardPoints + @Points` (10.000đ = 1 điểm) → **`transaction.Commit()`** (`200 OK`).
- **`DELETE /api/Checkout/cancel/{orderId}`:** Hủy hóa đơn trong `SqlTransaction`: hoàn trả tồn kho `Products`, khấu trừ điểm `Customers`, xóa `OrderDetails` rồi xóa `Orders`.

---

## 🖥️ 2. Kiến trúc Single-Form Shell (`FormMainShell`) & Phân quyền 3 Vai trò

| Vai trò | Màn hình mặc định | Menu hiển thị | Tài khoản kiểm thử (MK: `123456`) |
| :--- | :--- | :--- | :--- |
| **Admin** | `FormCategoryManagement` | Đủ 7 nút (`POS`, `Hóa đơn & Ca bán`, `Danh mục`, `Sản phẩm`, `Khách hàng`, `Báo cáo`, `Tài khoản`) | `admin01`, `admin02`, `admin_backup`, `supervisor` |
| **Cashier** | `FormPOS` | 3 nút bán hàng (`Bán hàng POS` nâng cao, `Hóa đơn & Ca bán`, `Khách hàng`) | `cashier01` .. `cashier06` |
| **Warehouse** | `FormProductManagement` | Chỉ 2 nút (`Danh mục`, `Sản phẩm`) | `ware01` .. `ware05` |

### Bộ tính năng chuyên biệt cho Thu ngân (`Cashier`)
- **Quầy POS nâng cao (`FormPOS`):** Quét mã vạch (`F2`) hoặc tìm & click đúp chọn nhanh sản phẩm; nút `+ Tăng SL` / `- Giảm SL` / `Xóa món` trong giỏ; tự động áp ưu đãi giảm giá theo hạng thẻ thành viên (`Bạc 2%`, `Vàng 5%`, `Bạch Kim 10%`) hoặc nhập tay; chọn hình thức thanh toán (`Tiền mặt`, `Chuyển khoản / QR`, `Thẻ ngân hàng`); 5 nút mệnh giá tiền nhanh (`50K`, `100K`, `200K`, `500K`, `Đủ`); xem & lưu phiếu hóa đơn `.txt`.
- **Quản lý Hóa đơn & Ca bán (`FormSalesHistory`):** 3 thẻ KPI tổng kết ca của thu ngân (số hóa đơn, doanh thu ca, tổng SP đã bán), tra cứu hóa đơn theo mã/khách/ngày, xem chi tiết từng món (`GET /api/orders/{id}/details`), in lại hóa đơn và hủy đơn hoàn trả tồn kho tự động (`DELETE /api/Checkout/cancel/{id}`).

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

## 🚀 4. Hướng dẫn Chạy & Kiểm thử trên Visual Studio 2022

1. Chạy `Update-Database` trong *Package Manager Console* (nếu chuyển sang máy mới) và chạy `MiniSupermarket.API/Data/Buoi5_StoredProcedures.sql` trên SSMS.
2. Cấu hình **Multiple startup projects** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` → nhấn **F5**.
3. Kiểm thử Swagger UI tại `https://localhost:7174/swagger`:
   - `AdoProduct`: `GET /api/ado-products/barcode/893456789001` (`200`) & `999999999999` (`404`), `disconnected-cache` (`200`).
   - `Reports`: `GET /api/Reports/revenue-by-cashier` (`200`), `top5-selling-products` (`200`).
   - `Checkout`: `POST /api/Checkout` (Commit `200` & Rollback `400` khi mua `999` SP 2), `DELETE /api/Checkout/cancel/{orderId}` (`200`).

---

## 👨‍💻 5. Tác giả

* **Họ tên sinh viên:** Lê Thành Đạt
* **MSSV:** 2124110145
* **Lớp học phần:** 229162

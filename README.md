# 🛒 PHẦN MỀM POS BÁN HÀNG & QUẢN LÝ DANH MỤC HÀNG HÓA — CỬA HÀNG BÁCH HÓA XANH AN PHƯỚC

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Phần mềm POS Bán hàng và Quản lý Danh mục Hàng hóa — Cửa hàng Bách hóa Xanh An Phước  
> **Tiến độ đã hoàn thành:**
> - **Buổi 1 (`buoi-1`):** RESTful Web API (In-Memory) & WinForms Client (CRUD & Tìm kiếm: Nhóm hàng, Vai trò, Khách hàng).
> - **Buổi 2 (`buoi-2`):** Bảo mật & Phân quyền JWT (`AuthController`, Swagger Authorize, phân quyền `Admin` / `Cashier`, Data Annotations, `FormLogin`, `SessionManager`).
> - **Buổi 3 + Phụ lục 6 thực thể (`buoi-3`):** Tích hợp **SQL Server & Entity Framework Core Code-First** đầy đủ **6 bảng chuẩn 3NF** (`Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`), 5 chỉ mục duy nhất (Unique Index), Data Seeding toàn diện (>= 15 dòng/bảng), API `GET /api/products/with-category`, cảnh báo tồn kho `IsLowStock` và giao diện `FormProductManagement`.

---

## 🗄️ 1. Mô hình Cơ sở dữ liệu 6 bảng chuẩn 3NF & Data Seeding

| Bảng SQL Server | Model C# | Unique Index | Số dòng Data Seeding |
| :--- | :--- | :--- | :-: |
| `dbo.Users` | `Models/User.cs` | `Username` | **15** nhân viên (Admin, Cashier, Warehouse, 1 tài khoản khóa) |
| `dbo.Categories` | `Models/Category.cs` | `CategoryName` | **15** nhóm hàng siêu thị |
| `dbo.Products` | `Models/Product.cs` (+ `IsLowStock`) | `Barcode` | **20** sản phẩm thiết yếu |
| `dbo.Customers` | `Models/Customer.cs` | `PhoneNumber` | **15** khách hàng thân thiết |
| `dbo.Orders` | `Models/Order.cs` | `OrderCode` | **15** hóa đơn bán lẻ POS |
| `dbo.OrderDetails` | `Models/OrderDetail.cs` | — | **18** dòng chi tiết hóa đơn |

---

## 📂 2. Cấu trúc Solution

```text
Mini-SuperMarket-lethanhdat/
├── MiniSupermarket.API/                # ASP.NET Core Web API (.NET 8)
│   ├── Data/SupermarketDbContext.cs    # 6 DbSet, 5 Unique Index, Data Seeding 6 bảng
│   ├── Migrations/                     # EF Core Migrations (InitialCreateDatabase, InitFullDatabaseWithSeedData)
│   ├── Models/                         # User, Category, Product (+ IsLowStock), Customer, Order, OrderDetail, Role
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập từ bảng Users SQL Server (+ tài khoản mẫu) & cấp JWT
│   │   ├── CategoriesController.cs     # CRUD & Search EF Core (+ JWT, Admin/Cashier)
│   │   ├── ProductsController.cs       # CRUD, Barcode, Search/Filter, GET /api/products/with-category (Eager Loading)
│   │   ├── CustomersController.cs      # CRUD & Search EF Core (+ kiểm tra trùng SĐT, JWT)
│   │   └── RolesController.cs          # CRUD & Search Vai trò (+ JWT)
│   ├── appsettings.json                # ConnectionStrings (.\SQLEXPRESS) & JwtSettings
│   └── Program.cs                      # AddDbContext, JwtBearer, Swagger Authorize
│
└── MiniSupermarket.WinForms/           # Windows Forms Client (.NET 8)
    ├── SessionManager.cs               # JwtToken, CurrentRole, ApiClientService
    ├── FormLogin.cs                    # Đăng nhập (hỗ trợ cả tài khoản trong bảng Users)
    ├── FormCategoryManagement.cs       # QL Nhóm hàng + điều hướng sang Sản phẩm / Khách hàng / Vai trò / Đăng xuất
    ├── FormProductManagement.cs        # QL Sản phẩm (ComboBox nhóm hàng, tìm theo tên/mã vạch, lọc nhóm, IsLowStock)
    ├── FormCustomerManagement.cs       # QL Khách hàng (đồng bộ SQL Server, phân quyền)
    └── FormRoleManagement.cs           # QL Vai trò
```

---

## 🔐 3. Tài khoản đăng nhập & Phân quyền

* **Tài khoản trong bảng `dbo.Users` (SQL Server):**
  * `admin` / `admin@123` (`Admin`) hoặc `manager01` / `manager@123` (`Admin`)
  * `cashier01` .. `cashier09` / `cashier@123` (`Cashier`)
  * `warehouse01` .. `warehouse03` / `wh@123` (`Warehouse`)
  * `staff_lock` / `lock@123` (`IsActive = false` → bị từ chối đăng nhập `401`)
* **Tài khoản mẫu nhanh (tương thích Buổi 2):** `admin` / `123456` (`Admin`), `cashier` / `123456` (`Cashier`).
* **Phân quyền:** `Admin` có toàn quyền Thêm / Sửa / Xóa; `Cashier` chỉ được Xem, Tìm kiếm, Tra cứu mã vạch và `staff-pos`.

---

## 🚀 4. Cách chạy & Kiểm chứng nhanh

1. **Tạo/Cập nhật CSDL trên SQL Server Express (`.\SQLEXPRESS`):**
   Trong *Package Manager Console* (Default project = `MiniSupermarket.API`), chạy:
   ```powershell
   Update-Database
   ```
2. **Kiểm chứng số dòng trên SSMS** (kết nối `.\SQLEXPRESS`, tích ☑ **Trust Server Certificate**, chọn DB `LeThanhDat_BachHoaXanhAnPhuocDb`):
   ```sql
   SELECT COUNT(*) AS Categories   FROM dbo.Categories;   -- 15
   SELECT COUNT(*) AS Products     FROM dbo.Products;     -- 20
   SELECT COUNT(*) AS Customers    FROM dbo.Customers;    -- 15
   SELECT COUNT(*) AS Users        FROM dbo.Users;        -- 15
   SELECT COUNT(*) AS Orders       FROM dbo.Orders;       -- 15
   SELECT COUNT(*) AS OrderDetails FROM dbo.OrderDetails; -- 18
   ```
3. **Chạy đồng thời 2 project trên Visual Studio 2022 (`F5`):**
   * Swagger UI: `https://localhost:7174/swagger` (thử thêm `GET /api/products/with-category` và `GET /api/products/barcode/893456789001`).
   * WinForms: Đăng nhập tại `FormLogin` → bấm **Mở QL Sản phẩm** / **Mở QL Khách hàng** để kiểm thử đầy đủ.

---

## 👨‍💻 5. Tác giả

* **Họ tên sinh viên:** Lê Thành Đạt
* **MSSV:** 2124110145
* **Lớp học phần:** 229162

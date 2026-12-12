# 🛒 PHẦN MỀM POS BÁN HÀNG & QUẢN LÝ DANH MỤC HÀNG HÓA — CỬA HÀNG BÁCH HÓA XANH AN PHƯỚC

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài:** Phát triển Phần mềm POS Bán hàng và Quản lý Danh mục Hàng hóa — Cửa hàng Bách hóa Xanh An Phước  
> **Tiến độ các buổi thực hành:**
> - **Buổi 1 (`buoi-1`):** Xây dựng RESTful Web API (In-Memory) & WinForms Client (CRUD & Tìm kiếm: Nhóm hàng, Vai trò, Khách hàng).
> - **Buổi 2 (`buoi-2`):** Bảo mật & Phân quyền JWT (`AuthController`, Swagger Authorize, phân quyền `Admin` / `Cashier`, Data Annotations, `FormLogin`, `SessionManager`).
> - **Buổi 3 (`buoi-3`):** Tích hợp **SQL Server & Entity Framework Core Code-First**, Migrations, Data Seeding (**15 nhóm hàng Bách hóa Xanh An Phước** & 3 khách hàng mẫu), truy vấn bất đồng bộ (`async/await`) cho `Categories` và `Customers`, tạo trước thực thể `Product`.

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server + SQL Server)

* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0) sử dụng **Entity Framework Core Code-First** kết nối **Microsoft SQL Server**, bảo mật bằng **JWT Bearer**, phân quyền theo vai trò (**Admin / Cashier**) và kiểm tra dữ liệu đầu vào bằng **Data Annotations**.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) tích hợp màn hình đăng nhập (`FormLogin`), quản lý phiên (`SessionManager`), đính kèm `Authorization: Bearer <token>` qua `HttpClient`, đồng bộ dữ liệu bền vững xuống SQL Server và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Gói NuGet Sử dụng

* **Ngôn ngữ & Framework:** C#, .NET 8.0
* **Backend (`MiniSupermarket.API`):**
  * `Microsoft.EntityFrameworkCore.SqlServer` (`8.0.11`)
  * `Microsoft.EntityFrameworkCore.Tools` (`8.0.11`)
  * `Microsoft.EntityFrameworkCore.Design` (`8.0.11`)
  * `Microsoft.AspNetCore.Authentication.JwtBearer` (`8.0.11`)
  * `System.IdentityModel.Tokens.Jwt` (`7.7.1`)
  * `Swashbuckle.AspNetCore` (`6.6.2`) — cấu hình sẵn nút **Authorize** nhập Bearer Token
* **Frontend (`MiniSupermarket.WinForms`):** Windows Forms (.NET 8.0), `System.Net.Http.Json`, `System.Net.Http.Headers`
* **CSDL:** Microsoft SQL Server & SSMS (SQL Server Management Studio)

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-lethanhdat/
│
├── MiniSupermarket.API/                # Dự án Backend Web API (.NET 8)
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # EF Core DbContext + Data Seeding (15 Categories, 3 Customers)
│   ├── Models/
│   │   ├── Category.cs                 # Bảng Categories (Identity, quan hệ 1-N với Product)
│   │   ├── Product.cs                  # Bảng Products (Barcode, Price decimal(18,2), khóa ngoại CategoryId)
│   │   ├── Customer.cs                 # Bảng Customers (Data Annotations + ánh xạ SQL Server)
│   │   └── Role.cs                     # Thực thể Vai trò nhân sự
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & cấp phát JWT Token (HS256)
│   │   ├── CategoriesController.cs     # API CRUD & Search qua EF Core async/await (+ JWT & RBAC)
│   │   ├── CustomersController.cs      # API CRUD, Search & kiểm tra trùng SĐT qua EF Core (+ JWT & RBAC)
│   │   └── RolesController.cs          # API CRUD & Search Vai trò (+ JWT & RBAC)
│   ├── appsettings.json                # ConnectionStrings (SQL Server) & JwtSettings:Secret
│   └── Program.cs                      # Đăng ký AddDbContext, JwtBearer, Swagger Authorize & Middleware
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms (.NET 8)
│   ├── SessionManager.cs               # Lưu trữ JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                    # Màn hình Đăng nhập (nhận JWT Token từ API)
│   ├── FormCategoryManagement.cs       # Quản lý Nhóm hàng (15 danh mục từ SQL Server, Bearer Token, RBAC)
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng (đồng bộ SQL Server, Bearer Token, RBAC)
│   ├── FormRoleManagement.cs           # Quản lý Vai trò (Bearer Token, RBAC)
│   └── Program.cs                      # Điểm khởi chạy (mở FormLogin đầu tiên)
│
├── .gitignore                          # Bỏ qua bin/, obj/, .vs/
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🛍️ 4. Danh mục 15 Nhóm hàng Bách hóa Xanh An Phước (Data Seeding)

Khi chạy EF Core Migration (`Update-Database`), hệ thống tự nạp sẵn **15 nhóm hàng** vào bảng `dbo.Categories`:

1. Thịt, cá & Hải sản tươi sống
2. Rau, củ & Nấm tươi
3. Trái cây tươi
4. Trứng & Đậu hũ
5. Sữa & Sản phẩm từ sữa
6. Gạo, Bột & Đồ khô
7. Mì gói & Thực phẩm ăn liền
8. Dầu ăn & Gia vị nấu ăn
9. Nước chấm & Tương xốt
10. Thực phẩm đông lạnh & Kem
11. Nước giải khát & Trà
12. Bia & Đồ uống có cồn
13. Bánh kẹo & Đồ ăn vặt
14. Hóa phẩm & Giặt xả
15. Chăm sóc cá nhân & Đồ gia dụng

Cùng **3 khách hàng mẫu** trong bảng `dbo.Customers`: Nguyễn Văn A (`0901122334`, Vàng, 150 điểm), Trần Thị B (`0918877665`, Bạc, 50 điểm), Lê Văn C (`0983344556`, Chuẩn, 10 điểm).

---

## 🔐 5. Tài khoản mẫu & Cơ chế Phân quyền

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền: `admin-dashboard`, `staff-pos`; Xem/Tìm kiếm/**Thêm/Sửa/Xóa** Nhóm hàng, Vai trò và Khách hàng |
| `cashier` | `123456` | `Cashier` | Gọi `staff-pos`; **chỉ Xem/Tìm kiếm** trên cả Nhóm hàng, Vai trò và Khách hàng (API chặn `403` và WinForms khóa nút Thêm/Sửa/Xóa cùng các ô nhập chỉnh sửa) |

---

## 🚀 6. Hướng dẫn Tạo Database (Migrations) & Chạy Dự án

### Bước 1: Kiểm tra chuỗi kết nối SQL Server trong `MiniSupermarket.API/appsettings.json`
Mặc định đã cấu hình khớp với **SQL Server Express** trên máy (Windows Authentication):
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=LeThanhDat_BachHoaXanhAnPhuocDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
}
```
- Nếu máy dùng SQL Server bản mặc định (không phải Express): đổi `Server=.\SQLEXPRESS` thành `Server=localhost`.
- Nếu máy dùng tài khoản **`sa` / `123456`** (máy phòng thực hành):
  ```json
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=LeThanhDat_BachHoaXanhAnPhuocDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True;"
  ```

### Bước 2: Chạy EF Core Migrations tạo Database & bảng trên SQL Server
Trong **Visual Studio 2022**, mở **Tools → NuGet Package Manager → Package Manager Console**, chọn **Default project** là `MiniSupermarket.API`, rồi chạy:
```powershell
Add-Migration InitialCreateDatabase
Update-Database
```
Mở **SSMS** kiểm tra CSDL `LeThanhDat_BachHoaXanhAnPhuocDb` đã có đủ 3 bảng `dbo.Categories` (15 dòng), `dbo.Products`, `dbo.Customers` (3 dòng).

### Bước 3: Chạy đồng thời 2 Project trên Visual Studio 2022
1. Chuột phải vào Solution → **Properties** → **Startup Project** → chọn **Multiple startup projects**.
2. Đặt **Action = Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms` → **Apply** → **OK**.
3. Nhấn **F5** để mở Swagger UI (`https://localhost:7174/swagger`) và WinForms (`FormLogin`).

### Bước 4: Kiểm chứng tính bền vững dữ liệu (Buổi 3)
1. Đăng nhập `admin` / `123456` trên WinForms (hoặc nạp `Bearer <token>` trên Swagger).
2. Thực hiện Thêm / Sửa / Xóa trên **Nhóm hàng** và **Khách hàng**.
3. Kiểm tra trực tiếp trong **SSMS** (`SELECT * FROM dbo.Categories`, `SELECT * FROM dbo.Customers`).
4. **Tắt hẳn** cả WinForms và Web API rồi chạy lại → xác nhận mọi thay đổi vẫn còn nguyên vẹn trong SQL Server.

---

## 👨‍💻 7. Tác giả

* **Họ tên sinh viên:** Lê Thành Đạt
* **MSSV:** 2124110145
* **Lớp học phần:** 229162

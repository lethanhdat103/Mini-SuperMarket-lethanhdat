# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:**
> - **Buổi 1:** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD & Tìm kiếm: Nhóm hàng, Vai trò, Khách hàng).
> - **Buổi 2:** Bảo mật & Phân quyền JWT (JSON Web Token), Data Annotations Validation, Swagger Authorize, `FormLogin` và `SessionManager`.

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án được tổ chức theo mô hình phân tầng gồm 2 project độc lập trong cùng một Solution:

* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 8.0) cung cấp các RESTful API (GET, POST, PUT, DELETE, Search), xác thực không trạng thái bằng **JWT Bearer**, phân quyền theo vai trò (**Admin / Cashier**) và kiểm tra dữ liệu đầu vào bằng **Data Annotations**.
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 8.0) đóng vai trò giao diện quản lý tại quầy, tích hợp màn hình đăng nhập (`FormLogin`), quản lý phiên (`SessionManager`), đính kèm `Authorization: Bearer <token>` qua `HttpClient` và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Thư viện Sử dụng

* **Ngôn ngữ & Framework:** C#, .NET 8.0
* **Backend (`MiniSupermarket.API`):**
  * ASP.NET Core Web API, In-Memory Data, LINQ, Data Annotations
  * `Microsoft.AspNetCore.Authentication.JwtBearer` (8.0.11)
  * `System.IdentityModel.Tokens.Jwt` (7.7.1)
  * `Swashbuckle.AspNetCore` (6.6.2) — cấu hình sẵn nút **Authorize** nhập Bearer Token
* **Frontend (`MiniSupermarket.WinForms`):**
  * Windows Forms App (.NET 8.0), `System.Net.Http.Json`, `System.Net.Http.Headers`
* **Môi trường phát triển:** Visual Studio 2022

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-lethanhdat/
│
├── MiniSupermarket.API/                # Dự án Backend Web API (.NET 8)
│   ├── Models/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   ├── Role.cs                     # Thực thể Vai trò nhân sự
│   │   └── Customer.cs                 # Thực thể Khách hàng thân thiết (+ Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & cấp phát JWT Token (HS256)
│   │   ├── CategoriesController.cs     # API CRUD, Tìm kiếm (+ [Authorize], admin-dashboard, staff-pos)
│   │   ├── CustomersController.cs      # API CRUD, Tìm kiếm, kiểm tra trùng SĐT (+ Phân quyền Admin/Cashier)
│   │   └── RolesController.cs          # API CRUD & Tìm kiếm Vai trò
│   ├── appsettings.json                # Cấu hình JwtSettings:Secret
│   └── Program.cs                      # Cấu hình JwtBearer, Swagger Authorize & Middleware
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms (.NET 8)
│   ├── SessionManager.cs               # Lưu trữ JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                    # Màn hình Đăng nhập (nhận JWT Token từ API)
│   ├── FormCategoryManagement.cs       # Quản lý Nhóm hàng (gửi Bearer Token, mở QL Khách hàng/Vai trò, Đăng xuất)
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng (gửi Bearer Token, khóa nút Xóa nếu không phải Admin)
│   ├── FormRoleManagement.cs           # Quản lý Vai trò (gửi Bearer Token)
│   └── Program.cs                      # Điểm khởi chạy (mở FormLogin đầu tiên)
│
├── .gitignore                          # Bỏ qua bin/, obj/, .vs/
└── README.md                           # Tài liệu mô tả dự án
```

---

## 🔐 4. Tài khoản mẫu & Cơ chế Phân quyền (Buổi 2)

| Tài khoản | Mật khẩu | Vai trò (`Role`) | Quyền hạn |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền: `admin-dashboard`, `staff-pos`; Xem/Tìm kiếm/**Thêm/Sửa/Xóa** Nhóm hàng, Vai trò và Khách hàng |
| `cashier` | `123456` | `Cashier` | Gọi `staff-pos`; **chỉ Xem/Tìm kiếm** trên cả Nhóm hàng, Vai trò và Khách hàng (API chặn `403` và WinForms khóa nút Thêm/Sửa/Xóa cùng các ô nhập chỉnh sửa) |

### Ràng buộc Data Annotations trên `Customer`
* `CustomerName`: Bắt buộc, độ dài từ 2 đến 100 ký tự.
* `PhoneNumber`: Bắt buộc, gồm đúng 10 chữ số bắt đầu bằng `0` (`^0\d{9}$`), không được trùng (`409 Conflict`).
* `Address`: Tối đa 250 ký tự.
* `RewardPoints`: Số nguyên không âm trong khoảng `0` đến `1,000,000`.

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án

### Cách chạy đồng thời cả 2 Project trên Visual Studio 2022

1. Mở tệp `Mini-SuperMarket-lethanhdat.sln` bằng **Visual Studio 2022** (Visual Studio sẽ tự động restore các gói NuGet).
2. Nhấp chuột phải vào tên Solution (trên cùng) → chọn **Properties**.
3. Chọn **Startup Project** → tích chọn **Multiple startup projects**.
4. Đặt cột **Action** cho cả 2 project thành **Start**:
   * `MiniSupermarket.API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để chạy đồng thời Web API (Swagger UI tại `https://localhost:7174/swagger`) và ứng dụng WinForms (`FormLogin`).

> **Lưu ý:** Cổng HTTPS trong `ApiClientService.BaseApiUrl` (`https://localhost:7174/api/`) khớp với profile `https` trong `MiniSupermarket.API/Properties/launchSettings.json`.

### Kịch bản kiểm thử nhanh trên Swagger UI
1. **Chưa đăng nhập (`401 Unauthorized`):** Gọi `GET /api/categories` hoặc `GET /api/customers` không kèm token → nhận `401`.
2. **Đăng nhập `cashier` / `123456`:** Gọi `POST /api/auth/login` → copy giá trị `token` → bấm nút **Authorize** (ổ khóa góc trên bên phải Swagger) → dán `Bearer <token>` → bấm **Authorize**.
   * `GET /api/categories/staff-pos` → `200 OK`
   * `GET /api/categories/admin-dashboard` → `403 Forbidden`
   * `POST /api/customers` với `phoneNumber: "12345"` hoặc `rewardPoints: -10` → `400 BadRequest`
   * `DELETE /api/customers/1` → `403 Forbidden`
3. **Đăng nhập `admin` / `123456`:** Lấy token mới và cập nhật lại trong nút **Authorize**:
   * `GET /api/categories/admin-dashboard` → `200 OK`
   * `DELETE /api/customers/1` → `204 NoContent`

### Kịch bản kiểm thử trên WinForms
1. Khi ứng dụng mở `FormLogin`, đăng nhập bằng `cashier` / `123456`:
   - Trên cả 3 màn hình (`FormCategoryManagement`, `FormRoleManagement`, `FormCustomerManagement`): chỉ được xem và tìm kiếm; toàn bộ nút Thêm / Sửa / Xóa và các ô nhập chỉnh sửa đều bị khóa.
2. Bấm **Đăng xuất** ở góc trên bên phải `FormCategoryManagement` → đăng nhập lại bằng `admin` / `123456`:
   - Tất cả nút Thêm, Sửa, Xóa trên **Nhóm hàng**, **Vai trò** và **Khách hàng** đều được mở khóa và thao tác thành công.

---

## 👨‍💻 6. Tác giả

* **Họ tên sinh viên:** Lê Thành Đạt
* **MSSV:** 2124110145
* **Lớp học phần:** 229162

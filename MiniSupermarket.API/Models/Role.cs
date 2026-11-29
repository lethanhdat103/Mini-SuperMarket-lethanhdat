namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Vai trò nhân sự trong siêu thị mini
    public class Role
    {
        // Mã định danh vai trò (Khóa chính)
        public int Id { get; set; }

        // Tên vai trò (Admin, Cashier, Warehouse...)
        public string RoleName { get; set; } = string.Empty;

        // Mô tả quyền hạn của vai trò
        public string? Description { get; set; }
    }
}

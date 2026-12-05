using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/roles
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")] // Yêu cầu đăng nhập (Admin & Cashier được xem và tìm kiếm)
    public class RolesController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên RAM (In-Memory)
        private static readonly List<Role> _roles = new()
        {
            new Role { Id = 1, RoleName = "Admin", Description = "Quản trị toàn bộ hệ thống siêu thị mini" },
            new Role { Id = 2, RoleName = "Cashier", Description = "Nhân viên thu ngân tại quầy POS" },
            new Role { Id = 3, RoleName = "Warehouse", Description = "Nhân viên quản lý kho và nhập hàng" }
        };

        // 1. READ: Lấy toàn bộ danh sách vai trò (GET /api/roles)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_roles);
        }

        // 2. READ: Lấy chi tiết một vai trò theo ID (GET /api/roles/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var role = _roles.FirstOrDefault(r => r.Id == id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò!" });
            }
            return Ok(role);
        }

        // 3. SEARCH: Tìm kiếm vai trò theo từ khóa (GET /api/roles/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            var result = _roles
                .Where(r => r.RoleName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                         || (!string.IsNullOrEmpty(r.Description) && r.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Chỉ Admin mới được thêm mới vai trò (POST /api/roles)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] Role newRole)
        {
            if (string.IsNullOrWhiteSpace(newRole.RoleName))
            {
                return BadRequest(new { message = "Tên vai trò không được trống!" });
            }

            newRole.Id = _roles.Count > 0 ? _roles.Max(r => r.Id) + 1 : 1;
            _roles.Add(newRole);

            return CreatedAtAction(nameof(GetById), new { id = newRole.Id }, newRole);
        }

        // 5. UPDATE: Chỉ Admin mới được cập nhật thông tin vai trò (PUT /api/roles/{id})
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] Role updateRole)
        {
            var role = _roles.FirstOrDefault(r => r.Id == id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò cần sửa!" });
            }

            if (string.IsNullOrWhiteSpace(updateRole.RoleName))
            {
                return BadRequest(new { message = "Tên vai trò không được trống!" });
            }

            role.RoleName = updateRole.RoleName;
            role.Description = updateRole.Description;
            return NoContent();
        }

        // 6. DELETE: Chỉ Admin mới được xóa vai trò theo ID (DELETE /api/roles/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var role = _roles.FirstOrDefault(r => r.Id == id);
            if (role == null)
            {
                return NotFound(new { message = "Không tìm thấy vai trò cần xóa!" });
            }

            _roles.Remove(role);
            return NoContent();
        }
    }
}

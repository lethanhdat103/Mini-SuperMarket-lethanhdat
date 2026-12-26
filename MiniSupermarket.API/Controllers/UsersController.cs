using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được quản trị tài khoản nhân viên
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách toàn bộ tài khoản nhân viên (GET /api/users)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _context.Users
                .AsNoTracking()
                .OrderBy(u => u.UserId)
                .Select(u => new
                {
                    Id = u.UserId,
                    u.Username,
                    u.FullName,
                    u.Role,
                    u.IsActive
                })
                .ToListAsync();

            return Ok(users);
        }

        // 2. Tạo tài khoản nhân viên mới (POST /api/users)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            {
                return BadRequest(new { message = "Tên đăng nhập và mật khẩu không được để trống!" });
            }

            string username = dto.Username.Trim();
            if (await _context.Users.AnyAsync(u => u.Username == username))
            {
                return Conflict(new { message = "Tên đăng nhập đã tồn tại trong hệ thống!" });
            }

            string role = string.IsNullOrWhiteSpace(dto.Role) ? "Cashier" : dto.Role.Trim();
            if (role != "Admin" && role != "Cashier" && role != "Warehouse")
            {
                return BadRequest(new { message = "Vai trò chỉ chấp nhận Admin, Cashier hoặc Warehouse!" });
            }

            var user = new User
            {
                Username = username,
                PasswordHash = dto.Password.Trim(),
                FullName = string.IsNullOrWhiteSpace(dto.FullName) ? username : dto.FullName.Trim(),
                Role = role,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = user.UserId }, new
            {
                Id = user.UserId,
                user.Username,
                user.FullName,
                user.Role,
                user.IsActive
            });
        }

        // 3. Đặt lại mật khẩu về mặc định (PUT /api/users/{id}/reset-password)
        [HttpPut("{id:int}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordDto? dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            string newPass = string.IsNullOrWhiteSpace(dto?.NewPassword) ? "123456" : dto.NewPassword.Trim();
            user.PasswordHash = newPass;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã đặt lại mật khẩu cho tài khoản '{user.Username}' thành '{newPass}'." });
        }

        // 4. Khóa / Mở khóa tài khoản nhân viên (PATCH /api/users/{id}/toggle-lock)
        [HttpPatch("{id:int}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy tài khoản!" });
            }

            string? currentUser = User.Identity?.Name;
            if (!string.IsNullOrEmpty(currentUser) && user.Username.Equals(currentUser, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản đang đăng nhập!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Id = user.UserId,
                user.Username,
                user.IsActive,
                message = user.IsActive ? $"Đã mở khóa tài khoản '{user.Username}'." : $"Đã khóa tài khoản '{user.Username}'."
            });
        }
    }

    public class CreateUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
    }

    public class ResetPasswordDto
    {
        public string NewPassword { get; set; } = "123456";
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly SupermarketDbContext _context;

        // Bộ 15 tài khoản kiểm thử phân quyền Buổi 4 (mật khẩu mặc định 123456)
        private static readonly Dictionary<string, (string FullName, string Role)> _lab4Accounts = new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin01"] = ("Nguyễn Quản Trị", "Admin"),
            ["admin02"] = ("Trần Giám Đốc", "Admin"),
            ["cashier01"] = ("Lê Thu Ngân", "Cashier"),
            ["cashier02"] = ("Phạm Bán Hàng", "Cashier"),
            ["cashier03"] = ("Hoàng Thu Ngân", "Cashier"),
            ["cashier04"] = ("Vũ Thị Quầy", "Cashier"),
            ["cashier05"] = ("Đỗ Bán Lẻ", "Cashier"),
            ["cashier06"] = ("Hồ Ca Chiều", "Cashier"),
            ["ware01"] = ("Ngô Quản Kho", "Warehouse"),
            ["ware02"] = ("Bùi Kiểm Kê", "Warehouse"),
            ["ware03"] = ("Dương Thủ Kho", "Warehouse"),
            ["ware04"] = ("Lý Nhập Hàng", "Warehouse"),
            ["ware05"] = ("Trương Vận Chuyển", "Warehouse"),
            ["admin_backup"] = ("Đặng Hỗ Trợ", "Admin"),
            ["supervisor"] = ("Mai Giám Sát", "Admin")
        };

        public AuthController(IConfiguration configuration, SupermarketDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        // Endpoint Đăng nhập: POST /api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            string username = request.Username.Trim();
            string password = request.Password.Trim();

            // 1. Kiểm tra tài khoản thực trong bảng Users của SQL Server
            var dbUser = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);

            if (dbUser != null)
            {
                if (!dbUser.IsActive)
                {
                    return Unauthorized(new { success = false, message = "Tài khoản này đã bị khóa!" });
                }

                // Khớp mật khẩu DB hoặc mật khẩu kiểm thử 123456 của bảng tài khoản Buổi 4
                bool passwordMatched = dbUser.PasswordHash == password
                    || (password == "123456" && (_lab4Accounts.ContainsKey(username) || username == "admin" || username == "cashier"));

                if (passwordMatched)
                {
                    var dbToken = GenerateJwtToken(dbUser.Username, dbUser.Role);
                    return Ok(new
                    {
                        success = true,
                        token = dbToken,
                        role = dbUser.Role,
                        username = dbUser.Username,
                        fullName = dbUser.FullName
                    });
                }

                return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
            }

            // 2. Hỗ trợ bộ 15 tài khoản kiểm thử phân quyền Buổi 4 (admin01, cashier01..06, ware01..05, admin_backup, supervisor)
            if (password == "123456" && _lab4Accounts.TryGetValue(username, out var lab4User))
            {
                var token = GenerateJwtToken(username, lab4User.Role);
                return Ok(new
                {
                    success = true,
                    token = token,
                    role = lab4User.Role,
                    username = username,
                    fullName = lab4User.FullName
                });
            }

            // 3. Giữ tương thích ngược tài khoản mẫu nhanh Buổi 2 (cashier / 123456)
            if (username == "cashier" && password == "123456")
            {
                var token = GenerateJwtToken(username, "Cashier");
                return Ok(new { success = true, token = token, role = "Cashier", username = username, fullName = "Thu ngân mẫu" });
            }

            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu!" });
        }

        // Hàm phụ trợ: Sinh chuỗi JWT Token có chữ ký bảo mật HS256
        private string GenerateJwtToken(string username, string role)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!");

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, username),
                    new Claim(ClaimTypes.Role, role)
                }),
                Expires = DateTime.UtcNow.AddHours(4),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
    }

    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

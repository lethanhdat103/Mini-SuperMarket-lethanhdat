using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/orders
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class OrdersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public OrdersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. Thanh toán giỏ hàng POS (POST /api/orders/checkout) — sử dụng Transaction đảm bảo ACID
        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng đang trống!" });
            }

            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Tìm khách hàng theo SĐT (nếu có nhập), ngược lại gán khách mặc định đầu tiên
                Customer? customer = null;
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    string phone = request.CustomerPhone.Trim();
                    customer = await _context.Customers.FirstOrDefaultAsync(c => c.PhoneNumber == phone);
                }

                customer ??= await _context.Customers.OrderBy(c => c.CustomerId).FirstOrDefaultAsync();
                if (customer == null)
                {
                    return BadRequest(new { message = "Chưa có dữ liệu khách hàng trong hệ thống!" });
                }

                var orderDetails = new List<OrderDetail>();
                decimal finalAmount = 0m;
                int totalItems = 0;

                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        return BadRequest(new { message = "Số lượng mua phải lớn hơn 0!" });
                    }

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null)
                    {
                        return NotFound(new { message = $"Không tìm thấy sản phẩm ID = {item.ProductId}!" });
                    }

                    if (product.StockQuantity < item.Quantity)
                    {
                        return BadRequest(new { message = $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!" });
                    }

                    // Trừ tồn kho
                    product.StockQuantity -= item.Quantity;

                    decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.Price;
                    decimal lineTotal = unitPrice * item.Quantity;
                    finalAmount += lineTotal;
                    totalItems += item.Quantity;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                int rewardPoints = (int)(finalAmount / 10000m);
                string cashierName = !string.IsNullOrWhiteSpace(request.CashierUsername)
                    ? request.CashierUsername.Trim()
                    : (User.Identity?.Name ?? "cashier");

                var order = new Order
                {
                    OrderCode = $"HD{DateTime.Now:yyyyMMdd-HHmmss}-{Random.Shared.Next(10, 99)}",
                    CreatedDate = DateTime.Now,
                    CustomerId = customer.CustomerId,
                    CashierUsername = cashierName,
                    TotalItems = totalItems,
                    FinalAmount = finalAmount,
                    RewardPoints = rewardPoints,
                    OrderDetails = orderDetails
                };

                _context.Orders.Add(order);

                // Cộng điểm thưởng cho khách hàng nếu có cung cấp SĐT thành viên
                if (!string.IsNullOrWhiteSpace(request.CustomerPhone))
                {
                    customer.RewardPoints += rewardPoints;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new
                {
                    order.OrderId,
                    order.OrderCode,
                    order.CreatedDate,
                    order.TotalItems,
                    order.FinalAmount,
                    order.RewardPoints,
                    CustomerName = customer.CustomerName,
                    message = "Thanh toán thành công và đã lưu hóa đơn vào SQL Server!"
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi xử lý thanh toán: " + ex.Message });
            }
        }

        // 2. Báo cáo doanh thu nhanh (GET /api/orders/quick-report?date=2026-10-01&all=false) — Chỉ Admin
        [HttpGet("quick-report")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetQuickReport([FromQuery] DateTime? date, [FromQuery] bool all = false)
        {
            var ordersQuery = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .AsQueryable();

            if (!all)
            {
                DateTime targetDate = (date ?? DateTime.Today).Date;
                DateTime nextDate = targetDate.AddDays(1);
                ordersQuery = ordersQuery.Where(o => o.CreatedDate >= targetDate && o.CreatedDate < nextDate);
            }

            var orders = await ordersQuery
                .OrderByDescending(o => o.CreatedDate)
                .ToListAsync();

            int totalOrders = orders.Count;
            decimal totalRevenue = orders.Sum(o => o.FinalAmount);

            var bestSellerGroup = orders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(od => od.Product != null ? od.Product.ProductName : $"SP #{od.ProductId}")
                .Select(g => new { ProductName = g.Key, TotalQty = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.TotalQty)
                .FirstOrDefault();

            string bestSeller = bestSellerGroup != null
                ? $"{bestSellerGroup.ProductName} ({bestSellerGroup.TotalQty} SP)"
                : "Chưa có dữ liệu";

            var orderSummaries = orders.Select(o => new
            {
                o.OrderId,
                o.OrderCode,
                o.CreatedDate,
                CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách lẻ",
                o.CashierUsername,
                o.TotalItems,
                o.FinalAmount,
                o.RewardPoints
            }).ToList();

            return Ok(new
            {
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                BestSeller = bestSeller,
                Orders = orderSummaries
            });
        }
    }

    public class CheckoutRequestDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}

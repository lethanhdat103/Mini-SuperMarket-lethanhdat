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

        // 1. Thanh toán giỏ hàng POS (POST /api/orders/checkout) — hỗ trợ chiết khấu & Transaction ACID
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
                decimal subTotal = 0m;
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

                    product.StockQuantity -= item.Quantity;

                    decimal unitPrice = item.UnitPrice > 0 ? item.UnitPrice : product.Price;
                    decimal lineTotal = unitPrice * item.Quantity;
                    subTotal += lineTotal;
                    totalItems += item.Quantity;

                    orderDetails.Add(new OrderDetail
                    {
                        ProductId = product.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = unitPrice,
                        LineTotal = lineTotal
                    });
                }

                decimal discount = request.DiscountAmount > 0 ? Math.Min(request.DiscountAmount, subTotal) : 0m;
                decimal finalAmount = subTotal - discount;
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
                    order.CashierUsername,
                    order.TotalItems,
                    SubTotal = subTotal,
                    DiscountAmount = discount,
                    order.FinalAmount,
                    order.RewardPoints,
                    PaymentMethod = string.IsNullOrWhiteSpace(request.PaymentMethod) ? "Tiền mặt" : request.PaymentMethod,
                    CustomerName = customer.CustomerName,
                    CustomerPhone = customer.PhoneNumber,
                    message = "Thanh toán thành công và đã lưu hóa đơn vào SQL Server!"
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Lỗi xử lý thanh toán: " + ex.Message });
            }
        }

        // 2. Quản lý hóa đơn & tổng kết ca bán cho Thu ngân / Admin (GET /api/orders/my-sales?date=...&keyword=...&all=true)
        [HttpGet("my-sales")]
        public async Task<IActionResult> GetMySales([FromQuery] DateTime? date, [FromQuery] string? keyword, [FromQuery] bool all = true)
        {
            bool isAdmin = User.IsInRole("Admin");
            string currentUser = User.Identity?.Name ?? string.Empty;

            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .AsQueryable();

            // Thu ngân chỉ xem hóa đơn do chính mình lập; Admin xem được toàn bộ
            if (!isAdmin && !string.IsNullOrEmpty(currentUser))
            {
                query = query.Where(o => o.CashierUsername == currentUser);
            }

            if (!all && date.HasValue)
            {
                DateTime start = date.Value.Date;
                DateTime end = start.AddDays(1);
                query = query.Where(o => o.CreatedDate >= start && o.CreatedDate < end);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                query = query.Where(o =>
                    o.OrderCode.Contains(kw) ||
                    o.CashierUsername.Contains(kw) ||
                    (o.Customer != null && (o.Customer.CustomerName.Contains(kw) || o.Customer.PhoneNumber.Contains(kw))));
            }

            var orders = await query
                .OrderByDescending(o => o.CreatedDate)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCode,
                    o.CreatedDate,
                    CustomerName = o.Customer != null ? o.Customer.CustomerName : "Khách vãng lai",
                    CustomerPhone = o.Customer != null ? o.Customer.PhoneNumber : "",
                    o.CashierUsername,
                    o.TotalItems,
                    o.FinalAmount,
                    o.RewardPoints
                })
                .ToListAsync();

            return Ok(new
            {
                Cashier = isAdmin ? "Tất cả thu ngân (Admin)" : currentUser,
                TotalOrders = orders.Count,
                TotalRevenue = orders.Sum(o => o.FinalAmount),
                TotalItemsSold = orders.Sum(o => o.TotalItems),
                Orders = orders
            });
        }

        // 3. Xem chi tiết các món hàng trong một hóa đơn (GET /api/orders/{id}/details)
        [HttpGet("{id:int}/details")]
        public async Task<IActionResult> GetOrderDetails(int id)
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy hóa đơn!" });
            }

            bool isAdmin = User.IsInRole("Admin");
            string currentUser = User.Identity?.Name ?? string.Empty;
            if (!isAdmin && !order.CashierUsername.Equals(currentUser, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            var details = order.OrderDetails.Select(od => new
            {
                od.OrderDetailId,
                od.ProductId,
                Barcode = od.Product != null ? od.Product.Barcode : "",
                ProductName = od.Product != null ? od.Product.ProductName : $"SP #{od.ProductId}",
                od.Quantity,
                od.UnitPrice,
                od.LineTotal
            }).ToList();

            return Ok(new
            {
                order.OrderId,
                order.OrderCode,
                order.CreatedDate,
                order.CashierUsername,
                CustomerName = order.Customer != null ? order.Customer.CustomerName : "Khách vãng lai",
                CustomerPhone = order.Customer != null ? order.Customer.PhoneNumber : "",
                order.TotalItems,
                order.FinalAmount,
                order.RewardPoints,
                Items = details
            });
        }

        // 4. Báo cáo doanh thu nhanh (GET /api/orders/quick-report?date=2026-10-01&all=false) — Chỉ Admin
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
        public decimal DiscountAmount { get; set; } = 0m;
        public string PaymentMethod { get; set; } = "Tiền mặt";
        public List<CheckoutItemDto> Items { get; set; } = new();
    }

    public class CheckoutItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}

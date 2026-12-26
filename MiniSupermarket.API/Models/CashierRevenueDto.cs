/*
 * Ho ten sinh vien: Le Thanh Dat
 * Ma sinh vien: 2124110145
 * Mo ta: DTO hung du lieu ket qua thong ke tu Stored Procedure (Buoi 5)
 */
namespace MiniSupermarket.API.Models
{
    public class CashierRevenueDto
    {
        // Tên đăng nhập của thu ngân chịu trách nhiệm ca bán
        public string CashierUsername { get; set; } = string.Empty;

        // Tổng số lượng đơn hàng thu ngân đã xử lý thành công
        public int TotalOrders { get; set; }

        // Tổng số tiền thu về cho siêu thị (VNĐ)
        public decimal TotalRevenue { get; set; }

        // Tổng điểm thưởng đã tích lũy cho khách hàng
        public int TotalPointsAwarded { get; set; }
    }

    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalSalesAmount { get; set; }
    }
}

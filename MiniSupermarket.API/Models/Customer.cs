using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniSupermarket.API.Models
{
    // Lớp biểu diễn thực thể Khách hàng thân thiết (Ánh xạ bảng Customers trong SQL Server)
    [Table("Customers")]
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerId { get; set; }

        // Họ và tên khách hàng (NVARCHAR(100), Bắt buộc, từ 2 đến 100 ký tự)
        [Required(ErrorMessage = "Họ và tên khách hàng không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự!")]
        public string CustomerName { get; set; } = string.Empty;

        // Số điện thoại liên hệ / tra cứu tích điểm (VARCHAR(15), 10 chữ số bắt đầu bằng 0)
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [StringLength(15)]
        [Column(TypeName = "varchar(15)")]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng số 0!")]
        public string PhoneNumber { get; set; } = string.Empty;

        // Địa chỉ khách hàng (NVARCHAR(200), Có thể để trống)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự!")]
        public string? Address { get; set; }

        // Điểm tích lũy thành viên (INT, Số nguyên không âm, mặc định là 0)
        [Range(0, 1000000, ErrorMessage = "Điểm tích lũy phải là số nguyên không âm!")]
        public int RewardPoints { get; set; } = 0;

        // Hạng thẻ thành viên (NVARCHAR(50): Chuẩn, Bạc, Vàng, Bạch Kim)
        [StringLength(50)]
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}

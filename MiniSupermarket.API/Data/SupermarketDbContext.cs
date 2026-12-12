using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options)
        {
        }

        // Khai báo các bảng dữ liệu ánh xạ từ Model
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }

        // Cấu hình cột mặc định và dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình giá trị mặc định cho bảng Customers theo chuẩn 6 bảng
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.Property(c => c.RewardPoints).HasDefaultValue(0);
                entity.Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");
            });

            // Nạp sẵn 15 nhóm hàng hóa cho Cửa hàng Bách hóa Xanh An Phước
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Thịt, cá & Hải sản tươi sống", Description = "Thịt heo, thịt bò, thịt gà, cá tươi, tôm mực mỗi ngày" },
                new Category { CategoryId = 2, CategoryName = "Rau, củ & Nấm tươi", Description = "Rau ăn lá, củ quả sạch, nấm tươi đạt chuẩn VietGAP" },
                new Category { CategoryId = 3, CategoryName = "Trái cây tươi", Description = "Trái cây nội địa theo mùa và trái cây nhập khẩu" },
                new Category { CategoryId = 4, CategoryName = "Trứng & Đậu hũ", Description = "Trứng gà, trứng vịt, trứng cút, đậu hũ non, đậu hũ chiên" },
                new Category { CategoryId = 5, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa đặc, sữa chua, sữa hạt, phô mai" },
                new Category { CategoryId = 6, CategoryName = "Gạo, Bột & Đồ khô", Description = "Gạo ST25, gạo thơm, nếp, đậu hạt, bột mì, bột năng" },
                new Category { CategoryId = 7, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở gói, hủ tiếu, miến, cháo ăn liền" },
                new Category { CategoryId = 8, CategoryName = "Dầu ăn & Gia vị nấu ăn", Description = "Dầu thực vật, nước mắm, nước tương, hạt nêm, đường, muối" },
                new Category { CategoryId = 9, CategoryName = "Nước chấm & Tương xốt", Description = "Tương ớt, tương cà, xốt mayonnaise, gia vị ướp thịt" },
                new Category { CategoryId = 10, CategoryName = "Thực phẩm đông lạnh & Kem", Description = "Cá viên, bò viên, chả giò, há cảo, xúc xích, kem cây" },
                new Category { CategoryId = 11, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt có ga, nước khoáng, trà đóng chai, nước tăng lực" },
                new Category { CategoryId = 12, CategoryName = "Bia & Đồ uống có cồn", Description = "Bia lon, bia thùng, nước trái cây lên men" },
                new Category { CategoryId = 13, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, bánh bông lan, kẹo dẻo, hạt dinh dưỡng" },
                new Category { CategoryId = 14, CategoryName = "Hóa phẩm & Giặt xả", Description = "Nước giặt, bột giặt, nước xả vải, nước rửa chén, nước lau sàn" },
                new Category { CategoryId = 15, CategoryName = "Chăm sóc cá nhân & Đồ gia dụng", Description = "Dầu gội, sữa tắm, kem đánh răng, giấy vệ sinh, khăn giấy" }
            );

            // Nạp sẵn 3 khách hàng thân thiết mẫu (Bài tập mở rộng Buổi 3)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "An Phước, Long Thành, Đồng Nai", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "An Phước, Long Thành, Đồng Nai", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Tam Phước, Biên Hòa, Đồng Nai", MembershipRank = "Chuẩn", RewardPoints = 10 }
            );
        }
    }
}

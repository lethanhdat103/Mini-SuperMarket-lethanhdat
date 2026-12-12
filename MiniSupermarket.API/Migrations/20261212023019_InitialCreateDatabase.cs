using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thịt, cá & Hải sản tươi sống", "Thịt heo, thịt bò, thịt gà, cá tươi, tôm mực mỗi ngày" },
                    { 2, "Rau, củ & Nấm tươi", "Rau ăn lá, củ quả sạch, nấm tươi đạt chuẩn VietGAP" },
                    { 3, "Trái cây tươi", "Trái cây nội địa theo mùa và trái cây nhập khẩu" },
                    { 4, "Trứng & Đậu hũ", "Trứng gà, trứng vịt, trứng cút, đậu hũ non, đậu hũ chiên" },
                    { 5, "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa đặc, sữa chua, sữa hạt, phô mai" },
                    { 6, "Gạo, Bột & Đồ khô", "Gạo ST25, gạo thơm, nếp, đậu hạt, bột mì, bột năng" },
                    { 7, "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, phở gói, hủ tiếu, miến, cháo ăn liền" },
                    { 8, "Dầu ăn & Gia vị nấu ăn", "Dầu thực vật, nước mắm, nước tương, hạt nêm, đường, muối" },
                    { 9, "Nước chấm & Tương xốt", "Tương ớt, tương cà, xốt mayonnaise, gia vị ướp thịt" },
                    { 10, "Thực phẩm đông lạnh & Kem", "Cá viên, bò viên, chả giò, há cảo, xúc xích, kem cây" },
                    { 11, "Nước giải khát & Trà", "Nước ngọt có ga, nước khoáng, trà đóng chai, nước tăng lực" },
                    { 12, "Bia & Đồ uống có cồn", "Bia lon, bia thùng, nước trái cây lên men" },
                    { 13, "Bánh kẹo & Đồ ăn vặt", "Snack, bánh quy, bánh bông lan, kẹo dẻo, hạt dinh dưỡng" },
                    { 14, "Hóa phẩm & Giặt xả", "Nước giặt, bột giặt, nước xả vải, nước rửa chén, nước lau sàn" },
                    { 15, "Chăm sóc cá nhân & Đồ gia dụng", "Dầu gội, sữa tắm, kem đánh răng, giấy vệ sinh, khăn giấy" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "An Phước, Long Thành, Đồng Nai", "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, "An Phước, Long Thành, Đồng Nai", "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, "Tam Phước, Biên Hòa, Đồng Nai", "Lê Văn C", "Chuẩn", "0983344556", 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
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
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Thực phẩm và đồ ăn nhanh", "Mì gói, bánh mì, xúc xích, đồ hộp, thực phẩm chế biến sẵn" },
                    { 2, "Nước giải khát", "Nước suối, nước ngọt, trà đóng chai, nước tăng lực, nước ép" },
                    { 3, "Bánh kẹo và đồ ăn vặt", "Bánh quy, snack, kẹo, chocolate, các loại hạt" },
                    { 4, "Sữa và sản phẩm từ sữa", "Sữa tươi, sữa chua, sữa đặc, phô mai, sữa hạt" },
                    { 5, "Hóa phẩm và đồ dùng gia đình", "Nước giặt, nước rửa chén, giấy vệ sinh, khăn giấy, đồ dùng cá nhân" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "Quận 1, TP. HCM", "Nguyễn Văn An", "Vàng", "0901122334", 150 },
                    { 2, "Quận 3, TP. HCM", "Trần Thị Bình", "Bạc", "0918877665", 50 },
                    { 3, "Quận 5, TP. HCM", "Lê Văn Cường", "Đồng", "0987654321", 20 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "12919377838BAAD7FDB09BEDE493E8A3FB0C1C46040C3334DC814D84EF988E3D", "Admin", "admin01" },
                    { 2, "Trần Giám Đốc", true, "628D5A7250DFB618E21FE8EB243AE6516FCB37DB0F9F326F868653511B917C6C", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "F4F2E675F5843E0E6EC266E0C15D662851FF052D80297139415F6F6B723A098D", "Cashier", "cashier01" },
                    { 4, "Phạm Bán Hàng", true, "38D49C02E73625C186CF335DC183886694C8A4675E65B4BED4FF9868E887F085", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "75D32793F58D65817BECE6BD37D7D92F89CB82782DF685E3E59E7B90C8B79BFF", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "828E0E5C588DB2D0D7D99E80206AA091C7D69999E876A3ED9C6BB292ABDE06BA", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "884E7B50182C9A632D3C81A4E35DC8DEC03D7264C583E6065ED231BEB60AA783", "Cashier", "cashier05" },
                    { 8, "Ngô Quản Kho", true, "43EDE7D762241C132A587D4F65C1E266F84A436319D81BDE975411D6A8A29B4C", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "6CB0916EB6A9FDF044FE132DC49ECC34F86E7A64D6D538D532DDF50FE21F4E52", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "21CA9E5A91861DB335988DE78B23424430EFA527F6229B6FF7C1621D386F9E2B", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "19CDB43950C1762434C4B4A66431D3286090A2AC98F758992F58B29CD9A84476", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "981C2EE52CC1CE3B7F3DCB6264FC9C1B795162A58DBCA9706CB1FD9F6688A9E5", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "49B70ED103AB0DB0463B2995074A90B2EBF283A9FC5780CB1BA913FBD3480D1D", "Cashier", "cashier06" },
                    { 14, "Trương Vận Chuyển", true, "543C230BECC5CB71999928CA966DEC0E8E7F0BB3DFF675DD739F786762783F84", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "738F9839FDDA65389A66AE65FE20831E76BB1417A05F2E60BCA15957A3653408", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8934561000011", 1, 4500m, "Mì Hảo Hảo tôm chua cay gói 75g", 100 },
                    { 2, "8934561000028", 1, 7000m, "Mì Omachi sườn hầm ngũ quả 80g", 80 },
                    { 3, "8934561000035", 1, 12000m, "Mì ly Modern lẩu thái 65g", 60 },
                    { 4, "8934561000042", 1, 10000m, "Xúc xích tiệt trùng CP 40g", 50 },
                    { 5, "8934561000059", 1, 32000m, "Pate gan heo Vissan hộp 170g", 25 },
                    { 6, "8934561000066", 1, 18000m, "Bánh mì sandwich Kinh Đô", 35 },
                    { 7, "8934561000073", 1, 9000m, "Cháo ăn liền Vifon thịt bằm 70g", 45 },
                    { 8, "8934561000080", 1, 22000m, "Cá hộp ba cô gái 155g", 30 },
                    { 9, "8934561000097", 2, 6000m, "Nước suối Aquafina 500ml", 120 },
                    { 10, "8934561000103", 2, 10000m, "Coca-Cola lon 320ml", 100 },
                    { 11, "8934561000110", 2, 10000m, "Pepsi lon 320ml", 90 },
                    { 12, "8934561000127", 2, 10000m, "Trà xanh Không Độ chai 455ml", 75 },
                    { 13, "8934561000134", 2, 11000m, "Trà ô long Tea Plus chai 455ml", 65 },
                    { 14, "8934561000141", 2, 12000m, "Nước tăng lực Red Bull lon 250ml", 80 },
                    { 15, "8934561000158", 2, 12000m, "Nước cam Twister chai 455ml", 50 },
                    { 16, "8934561000165", 2, 8000m, "Sữa bắp Fami chai 180ml", 55 },
                    { 17, "8934561000172", 3, 18000m, "Bánh Oreo socola kem vani 133g", 50 },
                    { 18, "8934561000189", 3, 10000m, "Snack khoai tây Oishi 45g", 70 },
                    { 19, "8934561000196", 3, 35000m, "Bánh Chocopie Orion hộp 6 cái", 40 },
                    { 20, "8934561000202", 3, 22000m, "Bánh quy Cosy Marie 168g", 35 },
                    { 21, "8934561000219", 3, 15000m, "Kẹo Alpenliebe caramel 90g", 45 },
                    { 22, "8934561000226", 3, 28000m, "Chocolate KitKat hộp 4 thanh", 30 },
                    { 23, "8934561000233", 3, 18000m, "Bánh Pocky vị socola 40g", 40 },
                    { 24, "8934561000240", 3, 35000m, "Hạt điều rang muối 100g", 25 },
                    { 25, "8934561000257", 4, 8000m, "Sữa tươi Vinamilk không đường 180ml", 100 },
                    { 26, "8934561000264", 4, 9000m, "Sữa tươi TH True Milk ít đường 180ml", 85 },
                    { 27, "8934561000271", 4, 28000m, "Sữa đặc Ông Thọ hộp 380g", 35 },
                    { 28, "8934561000288", 4, 7000m, "Sữa chua Vinamilk có đường 100g", 90 },
                    { 29, "8934561000295", 4, 7000m, "Sữa chua uống Probi chai 130ml", 75 },
                    { 30, "8934561000301", 4, 6000m, "Sữa đậu nành Fami bịch 200ml", 80 },
                    { 31, "8934561000318", 4, 32000m, "Phô mai Con Bò Cười hộp 120g", 30 },
                    { 32, "8934561000325", 4, 12000m, "Sữa hạt óc chó Vinamilk 180ml", 45 },
                    { 33, "8934561000332", 5, 95000m, "Nước giặt OMO Matic túi 1.8kg", 30 },
                    { 34, "8934561000349", 5, 25000m, "Nước rửa chén Sunlight chanh 750g", 40 },
                    { 35, "8934561000356", 5, 65000m, "Giấy vệ sinh Bless You lốc 10 cuộn", 35 },
                    { 36, "8934561000363", 5, 35000m, "Nước lau sàn Sunlight chai 1kg", 25 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}

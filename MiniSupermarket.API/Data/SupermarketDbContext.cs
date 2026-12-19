using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Security;

namespace MiniSupermarket.API.Data {
    // DbContext đại diện cho phiên làm việc với cơ sở dữ liệu SQL Server
    public class SupermarketDbContext : DbContext {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        // Khai báo các bảng dữ liệu ánh xạ từ Model (mô hình 6 bảng của đồ án)
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        // Cấu hình dữ liệu mồi ban đầu (Data Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            // ---------- Quan hệ và hành vi xóa ----------
            // Không cho xóa nhóm hàng còn sản phẩm, không cho xóa sản phẩm đã có trong hóa đơn
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category).WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>()
                .HasOne(d => d.Product).WithMany()
                .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
            // Xóa khách hàng thì hóa đơn cũ giữ lại nhưng bỏ liên kết khách
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer).WithMany()
                .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.SetNull);

            // Tên đăng nhập không được trùng
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();

            // Nạp sẵn 5 danh mục ban đầu vào SQL Server ngay khi tạo bảng
            modelBuilder.Entity<Category>().HasData(
     new Category { CategoryId = 1, CategoryName = "Thực phẩm và đồ ăn nhanh", Description = "Mì gói, bánh mì, xúc xích, đồ hộp, thực phẩm chế biến sẵn" },
     new Category { CategoryId = 2, CategoryName = "Nước giải khát", Description = "Nước suối, nước ngọt, trà đóng chai, nước tăng lực, nước ép" },
     new Category { CategoryId = 3, CategoryName = "Bánh kẹo và đồ ăn vặt", Description = "Bánh quy, snack, kẹo, chocolate, các loại hạt" },
     new Category { CategoryId = 4, CategoryName = "Sữa và sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, sữa đặc, phô mai, sữa hạt" },
     new Category { CategoryId = 5, CategoryName = "Hóa phẩm và đồ dùng gia đình", Description = "Nước giặt, nước rửa chén, giấy vệ sinh, khăn giấy, đồ dùng cá nhân" }
 );

            // Giá trị mặc định của bảng Customers: RewardPoints = 0, MembershipRank = 'Chuẩn'
            modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");

            modelBuilder.Entity<Customer>().HasData(
    new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", RewardPoints = 150, MembershipRank = "Vàng" },
    new Customer { CustomerId = 2, CustomerName = "Trần Thị Bình", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", RewardPoints = 50, MembershipRank = "Bạc" },
    new Customer { CustomerId = 3, CustomerName = "Lê Văn Cường", PhoneNumber = "0987654321", Address = "Quận 5, TP. HCM", RewardPoints = 20, MembershipRank = "Đồng" }
);

            modelBuilder.Entity<Product>().HasData(
    // Nhóm 1: Thực phẩm và đồ ăn nhanh
    new Product { ProductId = 1, Barcode = "8934561000011", ProductName = "Mì Hảo Hảo tôm chua cay gói 75g", Price = 4500m, StockQuantity = 100, CategoryId = 1 },
    new Product { ProductId = 2, Barcode = "8934561000028", ProductName = "Mì Omachi sườn hầm ngũ quả 80g", Price = 7000m, StockQuantity = 80, CategoryId = 1 },
    new Product { ProductId = 3, Barcode = "8934561000035", ProductName = "Mì ly Modern lẩu thái 65g", Price = 12000m, StockQuantity = 60, CategoryId = 1 },
    new Product { ProductId = 4, Barcode = "8934561000042", ProductName = "Xúc xích tiệt trùng CP 40g", Price = 10000m, StockQuantity = 50, CategoryId = 1 },
    new Product { ProductId = 5, Barcode = "8934561000059", ProductName = "Pate gan heo Vissan hộp 170g", Price = 32000m, StockQuantity = 25, CategoryId = 1 },
    new Product { ProductId = 6, Barcode = "8934561000066", ProductName = "Bánh mì sandwich Kinh Đô", Price = 18000m, StockQuantity = 35, CategoryId = 1 },
    new Product { ProductId = 7, Barcode = "8934561000073", ProductName = "Cháo ăn liền Vifon thịt bằm 70g", Price = 9000m, StockQuantity = 45, CategoryId = 1 },
    new Product { ProductId = 8, Barcode = "8934561000080", ProductName = "Cá hộp ba cô gái 155g", Price = 22000m, StockQuantity = 30, CategoryId = 1 },

    // Nhóm 2: Nước giải khát
    new Product { ProductId = 9, Barcode = "8934561000097", ProductName = "Nước suối Aquafina 500ml", Price = 6000m, StockQuantity = 120, CategoryId = 2 },
    new Product { ProductId = 10, Barcode = "8934561000103", ProductName = "Coca-Cola lon 320ml", Price = 10000m, StockQuantity = 100, CategoryId = 2 },
    new Product { ProductId = 11, Barcode = "8934561000110", ProductName = "Pepsi lon 320ml", Price = 10000m, StockQuantity = 90, CategoryId = 2 },
    new Product { ProductId = 12, Barcode = "8934561000127", ProductName = "Trà xanh Không Độ chai 455ml", Price = 10000m, StockQuantity = 75, CategoryId = 2 },
    new Product { ProductId = 13, Barcode = "8934561000134", ProductName = "Trà ô long Tea Plus chai 455ml", Price = 11000m, StockQuantity = 65, CategoryId = 2 },
    new Product { ProductId = 14, Barcode = "8934561000141", ProductName = "Nước tăng lực Red Bull lon 250ml", Price = 12000m, StockQuantity = 80, CategoryId = 2 },
    new Product { ProductId = 15, Barcode = "8934561000158", ProductName = "Nước cam Twister chai 455ml", Price = 12000m, StockQuantity = 50, CategoryId = 2 },
    new Product { ProductId = 16, Barcode = "8934561000165", ProductName = "Sữa bắp Fami chai 180ml", Price = 8000m, StockQuantity = 55, CategoryId = 2 },

    // Nhóm 3: Bánh kẹo và đồ ăn vặt
    new Product { ProductId = 17, Barcode = "8934561000172", ProductName = "Bánh Oreo socola kem vani 133g", Price = 18000m, StockQuantity = 50, CategoryId = 3 },
    new Product { ProductId = 18, Barcode = "8934561000189", ProductName = "Snack khoai tây Oishi 45g", Price = 10000m, StockQuantity = 70, CategoryId = 3 },
    new Product { ProductId = 19, Barcode = "8934561000196", ProductName = "Bánh Chocopie Orion hộp 6 cái", Price = 35000m, StockQuantity = 40, CategoryId = 3 },
    new Product { ProductId = 20, Barcode = "8934561000202", ProductName = "Bánh quy Cosy Marie 168g", Price = 22000m, StockQuantity = 35, CategoryId = 3 },
    new Product { ProductId = 21, Barcode = "8934561000219", ProductName = "Kẹo Alpenliebe caramel 90g", Price = 15000m, StockQuantity = 45, CategoryId = 3 },
    new Product { ProductId = 22, Barcode = "8934561000226", ProductName = "Chocolate KitKat hộp 4 thanh", Price = 28000m, StockQuantity = 30, CategoryId = 3 },
    new Product { ProductId = 23, Barcode = "8934561000233", ProductName = "Bánh Pocky vị socola 40g", Price = 18000m, StockQuantity = 40, CategoryId = 3 },
    new Product { ProductId = 24, Barcode = "8934561000240", ProductName = "Hạt điều rang muối 100g", Price = 35000m, StockQuantity = 25, CategoryId = 3 },

    // Nhóm 4: Sữa và sản phẩm từ sữa
    new Product { ProductId = 25, Barcode = "8934561000257", ProductName = "Sữa tươi Vinamilk không đường 180ml", Price = 8000m, StockQuantity = 100, CategoryId = 4 },
    new Product { ProductId = 26, Barcode = "8934561000264", ProductName = "Sữa tươi TH True Milk ít đường 180ml", Price = 9000m, StockQuantity = 85, CategoryId = 4 },
    new Product { ProductId = 27, Barcode = "8934561000271", ProductName = "Sữa đặc Ông Thọ hộp 380g", Price = 28000m, StockQuantity = 35, CategoryId = 4 },
    new Product { ProductId = 28, Barcode = "8934561000288", ProductName = "Sữa chua Vinamilk có đường 100g", Price = 7000m, StockQuantity = 90, CategoryId = 4 },
    new Product { ProductId = 29, Barcode = "8934561000295", ProductName = "Sữa chua uống Probi chai 130ml", Price = 7000m, StockQuantity = 75, CategoryId = 4 },
    new Product { ProductId = 30, Barcode = "8934561000301", ProductName = "Sữa đậu nành Fami bịch 200ml", Price = 6000m, StockQuantity = 80, CategoryId = 4 },
    new Product { ProductId = 31, Barcode = "8934561000318", ProductName = "Phô mai Con Bò Cười hộp 120g", Price = 32000m, StockQuantity = 30, CategoryId = 4 },
    new Product { ProductId = 32, Barcode = "8934561000325", ProductName = "Sữa hạt óc chó Vinamilk 180ml", Price = 12000m, StockQuantity = 45, CategoryId = 4 },

    // Nhóm 5: Hóa phẩm và đồ dùng gia đình
    new Product { ProductId = 33, Barcode = "8934561000332", ProductName = "Nước giặt OMO Matic túi 1.8kg", Price = 95000m, StockQuantity = 30, CategoryId = 5 },
    new Product { ProductId = 34, Barcode = "8934561000349", ProductName = "Nước rửa chén Sunlight chanh 750g", Price = 25000m, StockQuantity = 40, CategoryId = 5 },
    new Product { ProductId = 35, Barcode = "8934561000356", ProductName = "Giấy vệ sinh Bless You lốc 10 cuộn", Price = 65000m, StockQuantity = 35, CategoryId = 5 },
    new Product { ProductId = 36, Barcode = "8934561000363", ProductName = "Nước lau sàn Sunlight chai 1kg", Price = 35000m, StockQuantity = 25, CategoryId = 5 }
);
            // Bộ 15 tài khoản mẫu phân quyền (mật khẩu ban đầu 123456, được băm trước khi lưu)
            var accounts = new (string User, string Name, string Role)[] {
                ("admin01", "Nguyễn Quản Trị", "Admin"),
                ("admin02", "Trần Giám Đốc", "Admin"),
                ("cashier01", "Lê Thu Ngân", "Cashier"),
                ("cashier02", "Phạm Bán Hàng", "Cashier"),
                ("cashier03", "Hoàng Thu Ngân", "Cashier"),
                ("cashier04", "Vũ Thị Quầy", "Cashier"),
                ("cashier05", "Đỗ Bán Lẻ", "Cashier"),
                ("ware01", "Ngô Quản Kho", "Warehouse"),
                ("ware02", "Bùi Kiểm Kê", "Warehouse"),
                ("ware03", "Dương Thủ Kho", "Warehouse"),
                ("ware04", "Lý Nhập Hàng", "Warehouse"),
                ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
                ("cashier06", "Hồ Ca Chiều", "Cashier"),
                ("ware05", "Trương Vận Chuyển", "Warehouse"),
                ("supervisor", "Mai Giám Sát", "Admin")
            };
            var users = new List<User>();
            for (int i = 0; i < accounts.Length; i++) {
                users.Add(new User {
                    UserId = i + 1,
                    Username = accounts[i].User,
                    FullName = accounts[i].Name,
                    Role = accounts[i].Role,
                    PasswordHash = PasswordHasher.Hash(accounts[i].User, "123456"),
                    IsActive = true
                });
            }
            modelBuilder.Entity<User>().HasData(users);
        }
    }
}

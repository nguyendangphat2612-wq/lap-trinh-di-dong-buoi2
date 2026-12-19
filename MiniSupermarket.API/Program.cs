using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Cấu hình dịch vụ xác thực JWT Bearer
var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "SupermarketSecretKeyDoAnMonHoc2026SecureString!!";

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger có nút Authorize (ổ khóa) để dán token: nhập "Bearer eyJhbGciOi..."
builder.Services.AddSwaggerGen(c => {
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Nhập: Bearer {token}  (ví dụ: Bearer eyJhbGciOi...)"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement {
        {
            new OpenApiSecurityScheme {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// Lấy chuỗi kết nối từ appsettings.json
var configuredConnectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? string.Empty;

// Tự tìm SQL Server đang chạy trên máy (ưu tiên chuỗi trong appsettings.json, sau đó LocalDB / SQLEXPRESS)
var connectionString = ResolveConnectionString(configuredConnectionString);

// Đăng ký DbContext sử dụng SQL Server qua cơ chế Dependency Injection (DI)
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

// Tự tạo database + bảng + dữ liệu mẫu (Data Seeding) nếu chưa có.
// Dự án không có thư mục Migrations nên phải dùng EnsureCreated, nếu không mọi API đều lỗi "Cannot open database".
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
    try {
        db.Database.EnsureCreated();
        db.Users.Any(); // kiểm tra nhanh cấu trúc bảng
    } catch (Exception ex) {
        Console.WriteLine("[DB] LOI KHOI TAO DATABASE: " + ex.Message);
        Console.WriteLine("[DB] Neu database 'dangphat_MiniSupermarketDb' da ton tai tu truoc voi cau truc cu, hay xoa no trong SSMS/SQL Server Object Explorer roi chay lai.");
        throw;
    }
}

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Bắt buộc gọi UseAuthentication() TRƯỚC UseAuthorization()
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Thử lần lượt các SQL Server phổ biến, trả về chuỗi kết nối đầu tiên kết nối được
static string ResolveConnectionString(string configured) {
    var candidates = new List<string>();
    if (!string.IsNullOrWhiteSpace(configured)) candidates.Add(configured);
    foreach (var server in new[] { "localhost", @"(localdb)\MSSQLLocalDB", @".\SQLEXPRESS" }) {
        candidates.Add($"Server={server};Database=dangphat_MiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    foreach (var cs in candidates) {
        try {
            // Chỉ thử kết nối tới master (database đích có thể chưa được tạo)
            var test = new SqlConnectionStringBuilder(cs) { InitialCatalog = "master", ConnectTimeout = 5 };
            using var conn = new SqlConnection(test.ConnectionString);
            conn.Open();
            Console.WriteLine("[DB] Dang dung SQL Server: " + test.DataSource);
            return cs;
        } catch (Exception ex) {
            Console.WriteLine("[DB] Khong ket noi duoc (" + cs + "): " + ex.Message);
        }
    }
    return configured;
}

using AssignmentGD1.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models; // Dùng cho OpenApiInfo
using System.Reflection; // Dùng cho Assembly.GetExecutingAssembly
using System.IO; // Dùng cho Path.Combine
using System; // Cần thiết cho AppContext.BaseDirectory và các loại khác
using Npgsql.EntityFrameworkCore.PostgreSQL; // Import cho PostgreSQL

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. Cấu hình DỊCH VỤ (SERVICES)
// =========================================================================

// Cấu hình DbContext sử dụng PostgreSQL (hoặc SQL Server nếu có)
builder.Services.AddDbContext<MinecraftDbContext>(options =>
{
    // Lấy Connection String từ biến môi trường (Environment Variable) cho môi trường Hosting
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                         ?? Environment.GetEnvironmentVariable("DATABASE_URL"); // Tên biến phổ biến trên Cloud

    // Nếu là môi trường Production (Hosting), ƯU TIÊN dùng PostgreSQL
    if (builder.Environment.IsProduction() && connectionString != null)
    {
        options.UseNpgsql(connectionString);
    }
    else
    {
        // Môi trường Development, dùng SQL Server như cũ
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});

// Thêm dịch vụ cho Controllers (đủ cho cả API và Views)
builder.Services.AddControllersWithViews();
// Thêm dịch vụ cho API Controllers (map controllers)
builder.Services.AddControllers();

// Thêm dịch vụ Swagger/OpenAPI (Rất hữu ích để kiểm tra API)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Cấu hình tiêu đề và phiên bản cho Swagger UI
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AssignmentGD1", Version = "v1" });

    // Tùy chọn: Bật XML comments cho Swagger
    // LƯU Ý: Để tính năng này hoạt động, bạn cần thêm <GenerateDocumentationFile>true</GenerateDocumentationFile> 
    // vào file .csproj của project chính.
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    // Chỉ thêm XML comments nếu file tồn tại để tránh lỗi runtime nếu chưa bật cấu hình XML doc
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});


var app = builder.Build();

// =========================================================================
// 2. Cấu hình HTTP Request Pipeline
// =========================================================================

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Bật Swagger/Swagger UI chỉ trong môi trường phát triển
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Đảm bảo endpoint đúng với SwaggerDoc đã khai báo
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AssignmentGD1 v1");
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Định tuyến cho API Controllers
app.MapControllers();

// Định tuyến cho MVC Controllers
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
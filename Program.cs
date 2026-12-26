
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

using QuanLyBaoHiem.Data;
using QuanLyBaoHiem.BLL;
using QuanLyBaoHiem.DAL;

var builder = WebApplication.CreateBuilder(args);

// 1. Kết nối SQL Server
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Thiếu DefaultConnection.");

builder.Services.AddDbContext<QuanLyBaoHiemContext>(options =>
    options.UseSqlServer(connectionString));


// 2. Cấu hình JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Thiếu Jwt:Key.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Thiếu Jwt:Issuer.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Thiếu Jwt:Audience.");

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.Name
            };
    });


// 3. Phân quyền
builder.Services.AddAuthorization();


// 4. Controller
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


// 5. Đăng ký DAL
builder.Services.AddScoped<BoiThuongData>();
builder.Services.AddScoped<BoiThuongLichSuData>();
builder.Services.AddScoped<HoaDonData>();
builder.Services.AddScoped<HopDongData>();
builder.Services.AddScoped<HopDongLichSuData>();
builder.Services.AddScoped<KhachHangData>();
builder.Services.AddScoped<LichThuPhiData>();
builder.Services.AddScoped<LoaiBaoHiemData>();
builder.Services.AddScoped<TaiLieuDinhKemData>();
builder.Services.AddScoped<ThanhToanData>();
builder.Services.AddScoped<ThongBaoData>();

builder.Services.AddScoped<VwBoiThuongChiTietData>();
builder.Services.AddScoped<VwHoaDonChiTietData>();
builder.Services.AddScoped<VwHopDongChiTietData>();


// 6. Đăng ký BLL
builder.Services.AddScoped<BoiThuongService>();
builder.Services.AddScoped<BoiThuongLichSuService>();
builder.Services.AddScoped<HoaDonService>();
builder.Services.AddScoped<HopDongService>();
builder.Services.AddScoped<HopDongLichSuService>();
builder.Services.AddScoped<KhachHangService>();
builder.Services.AddScoped<LichThuPhiService>();
builder.Services.AddScoped<LoaiBaoHiemService>();
builder.Services.AddScoped<TaiLieuDinhKemService>();
builder.Services.AddScoped<ThanhToanService>();
builder.Services.AddScoped<ThongBaoService>();

builder.Services.AddScoped<VwBoiThuongChiTietService>();
builder.Services.AddScoped<VwHoaDonChiTietService>();
builder.Services.AddScoped<VwHopDongChiTietService>();


// 7. Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API.User",
        Version = "v1",
        Description = "API dành cho khách hàng."
    });

    options.AddSecurityDefinition("Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Nhập JWT token."
        });

    options.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
});


// 8. Khởi chạy ứng dụng
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

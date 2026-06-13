using Microsoft.EntityFrameworkCore;
using WebSiteBanHang.Models;
using WebSiteBanHang.Repositories;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();

// Giữ lại Session cho Giỏ hàng
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Kết nối Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==========================================
// ĐĂNG KÝ IDENTITY CHUẨN 
// ==========================================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = $"/Identity/Account/Login";
    options.LogoutPath = $"/Identity/Account/Logout";
    options.AccessDeniedPath = $"/Identity/Account/AccessDenied";
});

// Thêm Razor Pages
builder.Services.AddRazorPages();
// ==========================================

builder.Services.AddControllersWithViews();

// Khai báo Repositories
builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

// Bắt buộc Auth phải nằm trước Authorization
app.UseAuthentication();
app.UseSession();
app.UseAuthorization();

// Map Razor Pages cho Identity
app.MapRazorPages();

// ==========================================
// CẤU HÌNH ĐỊNH TUYẾN ROUTING CHUẨN ĐẸP
// ==========================================
// 1. Route dành riêng cho vùng Admin (Phải nằm TRÊN)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Products}/{action=Index}/{id?}");

// 2. Route mặc định cho người dùng (Nằm DƯỚI)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// Lệnh chạy ứng dụng PHẢI LUÔN NẰM CUỐI CÙNG
app.Run();

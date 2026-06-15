using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebSiteBanHang.Models;
using WebSiteBanHang.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddDefaultTokenProviders()
    .AddDefaultUI()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IProductRepository, EFProductRepository>();
builder.Services.AddScoped<ICategoryRepository, EFCategoryRepository>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseSession();
app.UseAuthorization();

app.MapRazorPages();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Products}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    await SeedDataAsync(scope.ServiceProvider);
}

app.Run();

static async Task SeedDataAsync(IServiceProvider serviceProvider)
{
    var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
    var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    await context.Database.MigrateAsync();

    string[] roles =
    {
        SD.Role_Admin,
        SD.Role_Customer,
        SD.Role_Employee,
        SD.Role_Company
    };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    const string adminEmail = "admin@gmail.com";
    const string adminPassword = "Admin@123";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FullName = "Quản trị viên"
        };

        var result = await userManager.CreateAsync(adminUser, adminPassword);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, SD.Role_Admin);
        }
    }
    else if (!await userManager.IsInRoleAsync(adminUser, SD.Role_Admin))
    {
        await userManager.AddToRoleAsync(adminUser, SD.Role_Admin);
    }

    if (!await context.Categories.AnyAsync())
    {
        context.Categories.AddRange(
            new Category { Name = "Bán chạy nhất" },
            new Category { Name = "Khuyến mãi" },
            new Category { Name = "Sushi & Sashimi" },
            new Category { Name = "Hải sản đông lạnh" },
            new Category { Name = "100% tươi sống" },
            new Category { Name = "Hải sản nhập khẩu" },
            new Category { Name = "Cá hồi" },
            new Category { Name = "Hàu - Sò" },
            new Category { Name = "Cua - Ghẹ" },
            new Category { Name = "Tôm các loại" },
            new Category { Name = "Mực - Bạch tuộc" },
            new Category { Name = "Ready To Eat" }
        );

        await context.SaveChangesAsync();
    }

    if (!await context.Products.AnyAsync())
    {
        var categories = await context.Categories.ToListAsync();

        int GetCategoryId(string name)
        {
            return categories.First(c => c.Name == name).Id;
        }

        context.Products.AddRange(
            new Product
            {
                Name = "Tôm Hùm Alaska",
                Price = 1890000,
                Description = "Tôm hùm Alaska nhập khẩu tươi sống, thịt chắc ngọt.",
                ImageUrl = "/images/tom-hum-alaska_f325bf8bc0df4f8e8d844d982ca7534b_grande.jpg",
                CategoryId = GetCategoryId("Tôm các loại")
            },
            new Product
            {
                Name = "Tôm Hùm Bông",
                Price = 1450000,
                Description = "Tôm hùm bông loại 1, phù hợp hấp, nướng bơ tỏi.",
                ImageUrl = "/images/tom-hum-keo-bong-1723090456419.jpg",
                CategoryId = GetCategoryId("Tôm các loại")
            },
            new Product
            {
                Name = "Cua Hoàng Đế",
                Price = 2500000,
                Description = "Cua hoàng đế nhập khẩu cao cấp, chân lớn nhiều thịt.",
                ImageUrl = "/images/king crab 4.jpg",
                CategoryId = GetCategoryId("Cua - Ghẹ")
            },
            new Product
            {
                Name = "Cua Cà Mau",
                Price = 650000,
                Description = "Cua gạch Cà Mau chắc thịt, giao sống trong ngày.",
                ImageUrl = "/images/images.jpg",
                CategoryId = GetCategoryId("Cua - Ghẹ")
            },
            new Product
            {
                Name = "Cá Hồi Na Uy",
                Price = 450000,
                Description = "Phi lê cá hồi Na Uy tươi, dùng sashimi hoặc áp chảo.",
                ImageUrl = "/images/ca-hoi-xong-khoi-fossen-200gr-10.jpg",
                CategoryId = GetCategoryId("Cá hồi")
            },
            new Product
            {
                Name = "Cá Ngừ Đại Dương",
                Price = 320000,
                Description = "Cá ngừ đánh bắt xa bờ, thịt đỏ ngọt, ít xương.",
                ImageUrl = "/images/images (1).jpg",
                CategoryId = GetCategoryId("100% tươi sống")
            },
            new Product
            {
                Name = "Cá Chẽm",
                Price = 180000,
                Description = "Cá chẽm tươi sống, thích hợp hấp xì dầu hoặc nấu lẩu.",
                ImageUrl = "/images/images (2).jpg",
                CategoryId = GetCategoryId("100% tươi sống")
            },
            new Product
            {
                Name = "Hào Sữa Pháp",
                Price = 390000,
                Description = "Hàu sữa nhập khẩu, béo ngậy, ăn sống hoặc nướng phô mai.",
                ImageUrl = "/images/images (3).jpg",
                CategoryId = GetCategoryId("Hàu - Sò")
            },
            new Product
            {
                Name = "Sò Điệp Nhật",
                Price = 520000,
                Description = "Sò điệp Nhật Bản loại lớn, cồi dày, vị ngọt tự nhiên.",
                ImageUrl = "/images/z2504644482893_0fed79867a48d3476e0a7da7d7dd77e3.jpg",
                CategoryId = GetCategoryId("Hàu - Sò")
            },
            new Product
            {
                Name = "Mực Lá",
                Price = 280000,
                Description = "Mực lá tươi đánh bắt trong ngày, giòn ngọt.",
                ImageUrl = "/images/muc_la.jpg",
                CategoryId = GetCategoryId("Mực - Bạch tuộc")
            },
            new Product
            {
                Name = "Bạch Tuộc Baby",
                Price = 260000,
                Description = "Bạch tuộc baby đông lạnh cao cấp, tiện chế biến.",
                ImageUrl = "/images/images (3).jpg",
                CategoryId = GetCategoryId("Mực - Bạch tuộc")
            }
        );

        await context.SaveChangesAsync();
    }
}
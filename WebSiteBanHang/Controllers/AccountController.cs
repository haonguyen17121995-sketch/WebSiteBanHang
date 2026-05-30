using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebSiteBanHang.Models;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace WebSiteBanHang.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Hiển thị trang Đăng ký
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(AppUser user)
        {
            if (ModelState.IsValid)
            {
                var exists = await _context.AppUsers.AnyAsync(u => u.Username == user.Username);
                if (exists)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
                    return View(user);
                }

                user.Role = "Customer"; // Đăng ký mới luôn là khách hàng bình thường
                _context.AppUsers.Add(user);
                await _context.SaveChangesAsync();
                return RedirectToAction("Login");
            }
            return View(user);
        }

        // 2. Hiển thị trang Đăng nhập VÀ tự động tạo Admin (nếu chưa có)
        public async Task<IActionResult> Login()
        {
            // Kiểm tra xem database đã có tài khoản "admin" chưa
            var adminExists = await _context.AppUsers.AnyAsync(u => u.Username == "admin");

            // Nếu chưa có thì tự động tạo một tài khoản Admin mặc định
            if (!adminExists)
            {
                var defaultAdmin = new AppUser
                {
                    Username = "admin",
                    Password = "123", // Mật khẩu tạm để test
                    Role = "Admin"
                };

                _context.AppUsers.Add(defaultAdmin);
                await _context.SaveChangesAsync();
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(AppUser model)
        {
            // Kiểm tra username và password trong database
            var user = await _context.AppUsers
                .FirstOrDefaultAsync(u => u.Username == model.Username && u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "Sai tên đăng nhập hoặc mật khẩu.");
                return View(model);
            }

            // Tạo danh sách Claims (Chứng minh thư) chứa thông tin User
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Cấp phát thẻ Cookie để hệ thống ghi nhớ trạng thái đăng nhập
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index", "Home");
        }

        // 3. Đăng xuất
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
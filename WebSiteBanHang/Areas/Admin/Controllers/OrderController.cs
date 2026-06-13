using Microsoft.AspNetCore.Mvc;
using WebSiteBanHang.Models;
using Microsoft.EntityFrameworkCore;

namespace WebSiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")] // Dòng này cực kỳ quan trọng
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Orders.ToListAsync());
        }
    }
}
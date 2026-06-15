using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebSiteBanHang.Models;
using WebSiteBanHang.Repositories;

namespace WebSiteBanHang.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;

        public HomeController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IActionResult> Index(string? q, string? category)
        {
            var products = await _productRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLower();

                products = products.Where(p =>
                    (!string.IsNullOrEmpty(p.Name) && p.Name.ToLower().Contains(q)) ||
                    (!string.IsNullOrEmpty(p.Description) && p.Description.ToLower().Contains(q)) ||
                    (p.Category != null && p.Category.Name.ToLower().Contains(q))
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                if (category.Equals("Khuyến mãi", StringComparison.OrdinalIgnoreCase))
                {
                    products = products
                        .Where(p => p.Price >= 250000)
                        .OrderBy(p => p.Price)
                        .Take(8)
                        .ToList();

                    ViewBag.IsPromotion = true;
                }
                else
                {
                    products = products.Where(p =>
                        p.Category != null &&
                        p.Category.Name.Equals(category, StringComparison.OrdinalIgnoreCase)
                    ).ToList();

                    ViewBag.IsPromotion = false;
                }
            }

            ViewBag.Keyword = q;
            ViewBag.Category = category;

            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
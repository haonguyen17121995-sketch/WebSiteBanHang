using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebSiteBanHang.Models;

namespace WebSiteBanHang.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<IActionResult> Index()
        {
            var products = _context.Products.Include(p => p.Category);
            return View(await products.ToListAsync());
        }

        public IActionResult Create()
        {
            LoadCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Product product,
            IFormFile? mainImage,
            List<IFormFile>? additionalImages)
        {
            if (ModelState.IsValid)
            {
                if (mainImage != null && mainImage.Length > 0)
                {
                    product.ImageUrl = await SaveImageAsync(mainImage);
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                if (additionalImages != null && additionalImages.Any())
                {
                    foreach (var image in additionalImages)
                    {
                        if (image.Length > 0)
                        {
                            var imageUrl = await SaveImageAsync(image);

                            var productImage = new ProductImage
                            {
                                ProductId = product.Id,
                                Url = imageUrl
                            };

                            _context.ProductImages.Add(productImage);
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadCategories(product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            LoadCategories(product.CategoryId);
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Product product,
            IFormFile? mainImage,
            List<IFormFile>? additionalImages)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            var productFromDb = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (productFromDb == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                productFromDb.Name = product.Name;
                productFromDb.Price = product.Price;
                productFromDb.Description = product.Description;
                productFromDb.CategoryId = product.CategoryId;

                if (mainImage != null && mainImage.Length > 0)
                {
                    productFromDb.ImageUrl = await SaveImageAsync(mainImage);
                }
                else
                {
                    productFromDb.ImageUrl = product.ImageUrl;
                }

                if (additionalImages != null && additionalImages.Any())
                {
                    foreach (var image in additionalImages)
                    {
                        if (image.Length > 0)
                        {
                            var imageUrl = await SaveImageAsync(image);

                            var productImage = new ProductImage
                            {
                                ProductId = productFromDb.Id,
                                Url = imageUrl
                            };

                            _context.ProductImages.Add(productImage);
                        }
                    }
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction(nameof(Index));
            }

            LoadCategories(product.CategoryId);
            return View(product);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Images)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product != null)
            {
                if (product.Images != null && product.Images.Any())
                {
                    _context.ProductImages.RemoveRange(product.Images);
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Xóa sản phẩm thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private void LoadCategories(int? selectedId = null)
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories.ToList(), "Id", "Name", selectedId);
        }

        private async Task<string> SaveImageAsync(IFormFile image)
        {
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var extension = Path.GetExtension(image.FileName);
            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            return "/images/" + fileName;
        }
    }
}
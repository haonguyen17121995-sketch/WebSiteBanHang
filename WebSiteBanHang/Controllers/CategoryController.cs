using Microsoft.AspNetCore.Mvc;
using WebSiteBanHang.Models;
using WebSiteBanHang.Repositories;
using System.Threading.Tasks;

namespace WebSiteBanHang.Controllers
{
	public class CategoryController : Controller
	{
		private readonly ICategoryRepository _categoryRepository;

		// Khởi tạo và tiêm (inject) ICategoryRepository vào Controller
		public CategoryController(ICategoryRepository categoryRepository)
		{
			_categoryRepository = categoryRepository;
		}

		// 1. Hiển thị danh sách danh mục
		public async Task<IActionResult> Index()
		{
			var categories = await _categoryRepository.GetAllAsync();
			return View(categories);
		}

		// 2. Hiển thị form thêm mới danh mục (GET)
		public IActionResult Add()
		{
			return View();
		}

		// 3. Xử lý lưu danh mục mới vào DB (POST)
		[HttpPost]
		public async Task<IActionResult> Add(Category category)
		{
			if (ModelState.IsValid)
			{
				await _categoryRepository.AddAsync(category);
				return RedirectToAction(nameof(Index)); // Thêm thành công thì quay về trang danh sách
			}
			return View(category); // Nếu lỗi thì hiển thị lại form
		}

		// 4. Hiển thị form cập nhật danh mục (GET)
		public async Task<IActionResult> Update(int id)
		{
			var category = await _categoryRepository.GetByIdAsync(id);
			if (category == null)
			{
				return NotFound();
			}
			return View(category);
		}

		// 5. Xử lý lưu cập nhật danh mục vào DB (POST)
		[HttpPost]
		public async Task<IActionResult> Update(Category category)
		{
			if (ModelState.IsValid)
			{
				await _categoryRepository.UpdateAsync(category);
				return RedirectToAction(nameof(Index));
			}
			return View(category);
		}

		// 6. Hiển thị trang xác nhận xóa (GET)
		public async Task<IActionResult> Delete(int id)
		{
			var category = await _categoryRepository.GetByIdAsync(id);
			if (category == null)
			{
				return NotFound();
			}
			return View(category);
		}

		// 7. Xử lý hành động xóa khỏi DB (POST)
		[HttpPost, ActionName("Delete")]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			await _categoryRepository.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}
	}
}
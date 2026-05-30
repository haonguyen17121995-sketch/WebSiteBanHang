using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebSiteBanHang.Models;
using WebSiteBanHang.Repositories;

namespace WebSiteBanHang.Controllers
{
    public class CartController : Controller
    {
        private readonly IProductRepository _productRepository;

        public CartController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // Lấy giỏ hàng từ bộ nhớ (Session)
        private List<CartItem> GetCartItems()
        {
            var sessionCart = HttpContext.Session.GetString("Cart");
            if (sessionCart == null)
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(sessionCart);
        }

        // 1. Xem giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCartItems();
            return View(cart);
        }

        // 2. Thêm vào giỏ
        public async Task<IActionResult> AddToCart(int id, int quantity = 1)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return NotFound();

            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == id);

            if (item != null)
            {
                item.Quantity += quantity; // Có rồi thì cộng dồn số lượng
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImageUrl = product.ImageUrl
                });
            }

            // Lưu lại vào Session
            HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
            return RedirectToAction(nameof(Index)); // Chuyển đến trang giỏ hàng
        }

        // 3. Xóa khỏi giỏ
        public IActionResult RemoveFromCart(int id)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetString("Cart", JsonSerializer.Serialize(cart));
            }
            return RedirectToAction(nameof(Index));
        }
        // 4. Hiển thị form thanh toán
        public IActionResult Checkout()
        {
            var cart = GetCartItems();
            if (cart.Count == 0) // Giỏ trống thì bắt quay về trang chủ
            {
                return RedirectToAction("Index", "Home");
            }
            return View(cart);
        }

        // 5. Xử lý đặt hàng (Khi khách bấm Xác nhận)
        [HttpPost]
        public IActionResult Checkout(string customerName, string phoneNumber, string address)
        {
            // Tương lai bạn sẽ viết code lưu dữ liệu vào Database bảng Order ở đây

            // Xóa rỗng giỏ hàng sau khi chốt đơn thành công
            HttpContext.Session.Remove("Cart");

            // Chuyển hướng sang trang báo thành công
            return RedirectToAction(nameof(Success));
        }

        // 6. Giao diện Đặt hàng thành công
        public IActionResult Success()
        {
            return View();
        }
    }
}
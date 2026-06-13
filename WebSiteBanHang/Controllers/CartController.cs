using Microsoft.AspNetCore.Mvc;
using WebSiteBanHang.Models;
using Newtonsoft.Json;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    public CartController(ApplicationDbContext context) => _context = context;

    public IActionResult AddToCart(int productId)
    {
        var product = _context.Products.Find(productId);
        if (product == null) return RedirectToAction("Index", "Home");

        // 1. Lấy giỏ hiện tại (hoặc tạo mới nếu chưa có)
        var cart = GetCart();

        // 2. Tìm xem có món này chưa
        var item = cart.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            cart.Add(new CartItem { ProductId = product.Id, Name = product.Name, Price = product.Price, Quantity = 1, ImageUrl = product.ImageUrl });
        else
            item.Quantity += 1;

        // 3. Lưu lại vào Session
        SaveCart(cart);

        // 4. Quay lại trang chủ để mua tiếp
        return RedirectToAction("Index", "Cart");
    }

    public IActionResult Index() => View(GetCart());

    private List<CartItem> GetCart()
    {
        var session = HttpContext.Session.GetString("Cart");
        return string.IsNullOrEmpty(session) ? new List<CartItem>() : JsonConvert.DeserializeObject<List<CartItem>>(session);
    }

    private void SaveCart(List<CartItem> cart) => HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
}
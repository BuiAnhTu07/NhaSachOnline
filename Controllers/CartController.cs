using Microsoft.AspNetCore.Mvc;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;
using System.Text.Json;

namespace NhaSachOnline.Controllers
{
    public class CartController : Controller
    {
        public readonly NhaSachOnlineContext _context;

        public CartController(NhaSachOnlineContext context)
        {
            _context = context;
        }

        // Hiển thị giỏ hàng
        public IActionResult Index()
        {
            var cart = GetCart();

            var ids = cart.Keys.ToList();

            var products = _context.Products
                .Where(p => ids.Contains(p.Id))
                .ToList();

            var items = products.Select(p => new CartItemViewModel
            {
                ProductId = p.Id,
                Name = p.Name ?? string.Empty,
                Images = p.Image,
                Price = Convert.ToDecimal(p.Price),
                Quantity = cart[p.Id]
            }).ToList();

            return View(items);
        }

        // Thêm sản phẩm vào giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id, int quantity = 1)
        {
            if (!ModelState.IsValid || quantity <= 0)
            {
                return BadRequest();
            }

            var product = _context.Products
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            int currentQuantity = 0;

            if (cart.ContainsKey(id))
            {
                currentQuantity = cart[id];
            }

            if (quantity > Convert.ToInt32(product.Quantity)
                           - currentQuantity)
            {
                TempData["CartError"] = "Không đủ hàng trong kho";
                return RedirectToAction("Index");
            }

            if (Convert.ToDecimal(product.Price) <= 0)
            {
                TempData["CartError"] = "Giá sản phẩm không hợp lệ";
                return RedirectToAction("Index");
            }

            if (cart.ContainsKey(id))
            {
                cart[id] += quantity;
            }
            else
            {
                cart.Add(id, quantity);
            }

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // Lấy giỏ hàng từ Session
        private Dictionary<int, int> GetCart()
        {
            var json = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(json))
            {
                return new Dictionary<int, int>();
            }

            return JsonSerializer
                .Deserialize<Dictionary<int, int>>(json)
                ?? new Dictionary<int, int>();
        }

        // Lưu giỏ hàng vào Session
        private void SaveCart(Dictionary<int, int> cart)
        {
            var json = JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString("Cart", json);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update(int id, int quantity)
        {
            if (!ModelState.IsValid || quantity <= 0)
            {
                TempData["CartError"] = "Số lượng không hợp lệ";
                return RedirectToAction("Index");
            }

            var product = _context.Products
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var cart = GetCart();

            if (!cart.ContainsKey(id))
            {
                return RedirectToAction("Index");
            }

            if (quantity > product.Quantity)
            {
                TempData["CartError"] = "Không đủ hàng trong kho";
                return RedirectToAction("Index");
            }

            cart[id] = quantity;

            SaveCart(cart);

            return RedirectToAction("Index");
        }
    }
}
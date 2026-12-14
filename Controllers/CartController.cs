using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.Services;

namespace NhaSachOnline.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CartController(NhaSachOnlineContext context, CartService cartService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await cartService.GetItemsAsync());

    [HttpPost]
    public Task<IActionResult> Add(int id, int quantity = 1) =>
        ChangeQuantity(id, quantity, add: true);

    [HttpPost]
    public Task<IActionResult> Update(int id, int quantity) =>
        ChangeQuantity(id, quantity, add: false);

    private async Task<IActionResult> ChangeQuantity(int id, int quantity, bool add)
    {
        if (!ModelState.IsValid || quantity <= 0)
            return Error("Số lượng phải là số nguyên dương.");

        var cart = cartService.GetCart();
        if (!cart.TryGetValue(id, out var current) && !add)
            return Error("Sách không còn trong giỏ hàng.");

        var product = await context.Products.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new { p.Price, p.Quantity })
            .FirstOrDefaultAsync();

        if (product == null) return Error("Sách đã ngừng bán.");
        if (decimal.Round(product.Price ?? 0m, 2, MidpointRounding.AwayFromZero) <= 0)
            return Error("Sách chưa có giá bán hợp lệ.");

        long requested = add ? (long)current + quantity : quantity;
        if (requested > (product.Quantity ?? 0))
            return Error($"Kho chỉ còn {Math.Max(0, product.Quantity ?? 0)} cuốn.");

        if (cart.Values.Sum(q => (long)q) - current + requested > int.MaxValue)
            return Error("Tổng số lượng trong giỏ quá lớn.");

        cart[id] = (int)requested;
        cartService.SaveCart(cart);

        TempData["Success"] = add ? "Đã thêm sách vào giỏ hàng." : "Đã cập nhật số lượng.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult Error(string message)
    {
        TempData["Error"] = message;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        cartService.Remove(id);
        TempData["Success"] = "Đã xóa sách khỏi giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Clear()
    {
        cartService.Clear();
        TempData["Success"] = "Đã làm trống giỏ hàng.";
        return RedirectToAction(nameof(Index));
    }
}

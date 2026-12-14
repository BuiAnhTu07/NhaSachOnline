using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.Services;
using NhaSachOnline.ViewModel;
using System.Security.Claims;

namespace NhaSachOnline.Controllers;

[Authorize]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class OrdersController(
    NhaSachOnlineContext context,
    CartService cartService,
    ILogger<OrdersController> logger) : Controller
{
    private int CurrentUserId => int.TryParse(
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("userId"),
        out var id) ? id : 0;

    // Không nhận mã khách hàng từ form hoặc URL.
    private IQueryable<Order> MyOrders => context.Orders.Where(o => o.UserId == CurrentUserId);

    [HttpGet]
    public async Task<IActionResult> Index(int page = 1)
    {
        const int size = 12;
        var count = await MyOrders.CountAsync();
        int pages = Math.Max(1, (int)Math.Ceiling(count / (double)size));
        page = Math.Clamp(page, 1, pages);
        ViewBag.Page = page;
        ViewBag.TotalPages = pages;

        var orders = await MyOrders.AsNoTracking()
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.Id)
            .Skip((page - 1) * size).Take(size)
            .ToListAsync();

        return View(orders);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await MyOrders.AsNoTracking()
            .Include(o => o.OrderLines).ThenInclude(l => l.Product)
            .Include(o => o.History)
            .AsSplitQuery()
            .FirstOrDefaultAsync(o => o.Id == id);

        return order == null ? NotFound() : View(order);
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        if (CurrentUserId <= 0) return Challenge();
        var items = await cartService.GetItemsAsync();
        if (items.Count == 0 || items.Any(i => !i.Available))
            return BackToCart("Vui lòng kiểm tra lại giá và số lượng sách trong giỏ.");

        if (items.Sum(i => i.Total) > 9999999999999999.99m)
            return BackToCart("Tổng tiền vượt giới hạn lưu đơn hàng. Vui lòng giảm số lượng.");

        return View(new CheckoutViewModel
        {
            Fullname = User.Identity?.Name ?? string.Empty,
            Items = items,
            CheckoutKey = cartService.BeginCheckout(items)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutViewModel model)
    {
        if (CurrentUserId <= 0) return Challenge();
        if (model.CheckoutKey == Guid.Empty)
            return BackToCart("Phiên đặt hàng không hợp lệ. Vui lòng xác nhận lại.");

        // Khi khách tải lại trang hoặc gửi biểu mẫu hai lần, trả về cùng một đơn.
        var existing = await FindOrderId(model.CheckoutKey);
        if (existing.HasValue) return RedirectToAction(nameof(Details), new { id = existing.Value });

        var cart = cartService.GetCart();
        if (cart.Count == 0) return BackToCart("Giỏ hàng trống hoặc phiên đặt hàng đã hết hạn.");

        var ids = cart.Keys.ToArray();
        var products = await context.Products.AsTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        model.Items = CartService.BuildItems(cart, products);
        if (model.Items.Any(i => !i.Available) ||
            !cartService.IsValidCheckout(model.CheckoutKey, model.Items))
        {
            return BackToCart("Giỏ hàng, giá hoặc tồn kho đã thay đổi. Vui lòng kiểm tra lại.");
        }

        if (!ModelState.IsValid) return View(model);

        var order = new Order
        {
            UserId = CurrentUserId,
            Fullname = model.Fullname.Trim(),
            Phone = model.Phone.Trim(),
            Address = model.Address.Trim(),
            Note = model.Note?.Trim() ?? string.Empty,
            OrderDate = DateTime.Now,
            Status = "Pending",
            PaymentMethod = "COD",
            PaymentStatus = "Unpaid",
            CheckoutKey = model.CheckoutKey,
            TotalAmount = model.Total
        };

        foreach (var item in model.Items)
        {
            order.OrderLines.Add(new OrderLine
            {
                ProductId = item.ProductId,
                BookName = item.Name,
                UnitPrice = item.Price,
                Quantity = item.Quantity
            });
            products[item.ProductId].Quantity = item.Stock - item.Quantity;
        }

        context.Orders.Add(order);
        try
        {
            // Một giao dịch cho đơn, chi tiết và tồn kho. BookVersion chống bán vượt kho.
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            // Tranh chấp khóa duy nhất hoặc BookVersion khi hai yêu cầu đến cùng lúc.
            var saved = await FindOrderId(model.CheckoutKey);
            if (saved.HasValue) return RedirectToAction(nameof(Details), new { id = saved.Value });

            if (ex is DbUpdateConcurrencyException)
                return BackToCart("Tồn kho vừa thay đổi. Vui lòng xác nhận lại đơn hàng.");

            logger.LogError(ex, "Không lưu được đơn của khách hàng {UserId}", CurrentUserId);
            return BackToCart("Chưa thể lưu đơn hàng. Vui lòng thử lại.");
        }

        cartService.Clear();
        TempData["Success"] = "Đặt hàng thành công!";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var order = await MyOrders.AsTracking()
            .Include(o => o.OrderLines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        if (order.Status != "Pending" || order.PaymentStatus != "Unpaid")
        {
            TempData["Error"] = "Bạn chỉ có thể hủy đơn đang chờ xác nhận.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (order.OrderLines.Any(l => (l.Product.Quantity ?? 0) > int.MaxValue - l.Quantity))
        {
            TempData["Error"] = "Không thể cập nhật tồn kho. Vui lòng liên hệ nhà sách.";
            return RedirectToAction(nameof(Details), new { id });
        }

        order.Status = "Cancelled";
        foreach (var line in order.OrderLines)
            line.Product.Quantity = (line.Product.Quantity ?? 0) + line.Quantity;

        try
        {
            // Cột Status được kiểm tra cùng BookVersion để không hoàn kho hai lần.
            await context.SaveChangesAsync();
            TempData["Success"] = "Đã hủy đơn hàng.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Đơn hàng hoặc tồn kho vừa thay đổi. Vui lòng kiểm tra lại.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private Task<int?> FindOrderId(Guid key) => MyOrders.AsNoTracking()
        .Where(o => o.CheckoutKey == key)
        .Select(o => (int?)o.Id)
        .SingleOrDefaultAsync();

    private IActionResult BackToCart(string error)
    {
        TempData["Error"] = error;
        return RedirectToAction("Index", "Cart");
    }
}

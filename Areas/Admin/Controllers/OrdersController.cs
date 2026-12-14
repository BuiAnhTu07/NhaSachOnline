using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;

namespace NhaSachOnline.Areas.Admin.Controllers;

public class OrdersController(NhaSachOnlineContext db) : AdminController(db)
{
    public async Task<IActionResult> Index(string? status, string? search, int? customerId, int page = 1)
    {
        var query = Db.Orders.AsNoTracking();
        if (customerId != null) query = query.Where(o => o.UserId == customerId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(o => o.Status == status);
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            int.TryParse(search.TrimStart('#'), out var orderId);
            query = query.Where(o => o.Id == orderId || o.Fullname.Contains(search) || o.Phone.Contains(search));
        }
        return View(await PageAsync(query.OrderByDescending(o => o.OrderDate)
            .ThenByDescending(o => o.Id), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await Db.Orders.AsNoTracking().Include(o => o.History).AsSplitQuery().Include(o => o.OrderLines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status, string? expectedStatus)
    {
        var order = await Db.Orders.Include(o => o.OrderLines).ThenInclude(l => l.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();

        var valid = (order.Status, status) switch
        {
            ("Pending", "Confirmed") or ("Confirmed", "Shipping") => true,
            ("Pending" or "Confirmed", "Cancelled") => order.PaymentStatus == "Unpaid",
            ("Shipping", "Completed") => order.PaymentMethod == "COD" || order.PaymentStatus == "Paid",
            _ => false
        };
        if (!valid || (expectedStatus != null && order.Status != expectedStatus))
        {
            TempData["Error"] = "Trạng thái đơn đã thay đổi hoặc thao tác không được phép.";
            return RedirectToAction(nameof(Details), new { id });
        }

        // Trạng thái và tồn kho được ghi trong một lần SaveChanges có kiểm tra xung đột.
        if (status == "Cancelled")
        {
            foreach (var line in order.OrderLines)
            {
                var stock = (long)(line.Product.Quantity ?? 0) + line.Quantity;
                if (stock > int.MaxValue)
                {
                    TempData["Error"] = "Không thể hoàn kho vì số lượng vượt giới hạn.";
                    return RedirectToAction(nameof(Details), new { id });
                }
                line.Product.Quantity = (int)stock;
            }
        }
        if (status == "Completed" && order.PaymentMethod == "COD") order.PaymentStatus = "Paid";
        order.Status = status;
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = status == "Cancelled"
                ? "Đã hủy đơn và hoàn sách vào kho." : "Đã cập nhật trạng thái đơn.";
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Đơn hàng hoặc tồn kho vừa thay đổi. Vui lòng kiểm tra lại.";
        }

        return RedirectToAction(nameof(Details), new { id });
    }
}


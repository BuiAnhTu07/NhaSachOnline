using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Areas.Admin.Controllers;

public class DashboardController(NhaSachOnlineContext db) : AdminController(db)
{
    public async Task<IActionResult> Index()
    {
        var low = Db.Products.AsNoTracking().Where(p => (p.Quantity ?? 0) <= 5);
        return View(new DashboardViewModel
        {
            TotalProducts = await Db.Products.CountAsync(),
            TotalStock = await Db.Products.SumAsync(p => (long?)p.Quantity) ?? 0,
            TotalCustomers = await Db.Users.CountAsync(u => u.IsAdmin != true),
            TotalAdmins = await Db.Users.CountAsync(u => u.IsAdmin == true),
            LowStockProducts = await low.CountAsync(),
            TotalInventoryValue = await Db.Products.SumAsync(p => p.Price * p.Quantity) ?? 0,
            Pending = await Db.Orders.CountAsync(o => o.Status == "Pending"),
            Revenue = await Db.Orders.Where(o => o.Status == "Completed" && o.PaymentStatus == "Paid")
                .SumAsync(o => o.TotalAmount),
            LowStockProductList = await low.OrderBy(p => p.Quantity).ThenBy(p => p.Id).Take(6).ToListAsync(),
            LatestOrders = await Db.Orders.AsNoTracking().OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.Id).Take(6).ToListAsync()
        });
    }
}

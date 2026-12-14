using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Areas.Admin.Controllers;

public class CustomersController(NhaSachOnlineContext db) : AdminController(db)
{
    private IQueryable<CustomerViewModel> Customers => Db.Users.AsNoTracking()
        .Where(u => u.IsAdmin != true).Select(u => new CustomerViewModel
        {
            Id = u.Id,
            FullName = u.FullName,
            Email = u.Email,
            RegisterDate = u.RegisterDate
        });

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = Customers;
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(u => (u.FullName != null && u.FullName.Contains(search)) ||
                (u.Email != null && u.Email.Contains(search)));
        }
        return View(await PageAsync(query.OrderByDescending(u => u.RegisterDate)
            .ThenByDescending(u => u.Id), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var customer = await Customers.FirstOrDefaultAsync(u => u.Id == id);
        if (customer == null) return NotFound();
        var orders = Db.Orders.AsNoTracking().Where(o => o.UserId == id);
        ViewBag.OrderCount = await orders.CountAsync();
        ViewBag.Spent = await orders.Where(o => o.Status == "Completed" && o.PaymentStatus == "Paid")
            .SumAsync(o => o.TotalAmount);
        return View(customer);
    }
}

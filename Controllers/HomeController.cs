using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;
using System.Diagnostics;

namespace NhaSachOnline.Controllers;

public class HomeController(NhaSachOnlineContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? searchString)
    {
        if (!string.IsNullOrWhiteSpace(searchString))
            return RedirectToAction("Index", "Products", new { search = searchString.Trim() });

        return View(new BookListViewModel
        {
            Products = await db.Products.AsNoTracking().Include(p => p.Author).Include(p => p.Category)
                .OrderByDescending(p => p.Id).Take(12).ToListAsync(),
            Categories = await db.Categories.AsNoTracking().Where(c => c.Products.Any())
                .OrderBy(c => c.Name).ToListAsync(),
            TotalProducts = await db.Products.CountAsync()
        });
    }

    public IActionResult Privacy() => View();

    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

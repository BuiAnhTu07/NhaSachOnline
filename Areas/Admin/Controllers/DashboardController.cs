using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly NhaSachOnlineContext _context;

        public DashboardController(NhaSachOnlineContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dashboard = new DashboardViewModel
            {
                TotalProducts = _context.Products.Count(),
                TotalStock = _context.Products.Sum(p => (int?)p.Quantity) ?? 0,
                TotalCustomers = _context.Users.Count(u => u.IsAdmin != true),
                TotalAdmins = _context.Users.Count(u => u.IsAdmin == true),
                LowStockProducts = _context.Products.Count(p => p.Quantity <= 5),
                TotalInventoryValue = _context.Products.Sum(p => (decimal?)p.Price * p.Quantity) ?? 0,
                LowStockProductList = _context.Products.Where(p => p.Quantity <= 5).OrderBy(p => p.Quantity).ToList()
            };

            return View(dashboard);
        }
    }
}
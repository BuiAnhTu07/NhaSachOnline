using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NhaSachOnline.Models;

namespace NhaSachOnline.Controllers
{
    public class HomeController : Controller
    {
        private readonly NhaSachOnlineContext _context;
        public HomeController(NhaSachOnlineContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Product> products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

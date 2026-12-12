using Microsoft.AspNetCore.Mvc;
using NhaSachOnline.Models;
namespace NhaSachOnline.Controllers
{
    public class ProductsController : Controller
    {
        private readonly NhaSachOnlineContext _context;
        public ProductsController(NhaSachOnlineContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            List<Product> products = _context.Products.ToList();
            return View(products);
        }
    }
}

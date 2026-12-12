using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CustomersController : Controller
    {
        private readonly NhaSachOnlineContext _context;

        public CustomersController(NhaSachOnlineContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Users.AsNoTracking().Where(u => u.IsAdmin != true);

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(u => (u.FullName != null && u.FullName.Contains(search)) || (u.Email != null && u.Email.Contains(search)));
            }

            var customers = await query.OrderByDescending(u => u.RegisterDate).Select(u => new CustomerViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                RegisterDate = u.RegisterDate
            }).ToListAsync();

            ViewData["Search"] = search;

            return View(customers);
        }

        public async Task<IActionResult> Details(int id)
        {
            var customer = await _context.Users.AsNoTracking().Where(u => u.Id == id && u.IsAdmin != true).Select(u => new CustomerViewModel
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                RegisterDate = u.RegisterDate
            }).FirstOrDefaultAsync();

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
    }
}
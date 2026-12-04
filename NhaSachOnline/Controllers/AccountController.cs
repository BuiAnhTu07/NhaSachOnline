using Microsoft.AspNetCore.Mvc;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Controllers
{
    public class AccountController : Controller
    {
        public readonly NhaSachOnlineContext _context;

        public AccountController(NhaSachOnlineContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // 1. Kiểm tra email đã tồn tại chưa
                var userExisting = _context.Users.FirstOrDefault(u => u.Email == model.Email.Trim());
                if (userExisting != null)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }

                // 2. Tạo đối tượng User mới từ dữ liệu form
                var user = new User
                {
                    Fullname = model.FullName.Trim(),
                    Email = model.Email.Trim(),
                    Password = model.Password,
                    IsAdmin = false,
                    RegisterData = DateTime.Now
                };

                // 3. Lưu vào database
                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }
    }
}
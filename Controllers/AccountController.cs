using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;
using System.Security.Claims;

namespace NhaSachOnline.Controllers
{
    public class AccountController : Controller
    {
        public readonly NhaSachOnlineContext _context;

        public AccountController(NhaSachOnlineContext context)
        {
            _context = context;
        }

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
                var email = model.Email.Trim();
                var userExisting = _context.Users.FirstOrDefault(u => u.Email == email);

                if (userExisting != null)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }

                var user = new User
                {
                    FullName = model.FullName.Trim(),
                    Email = email,
                    Password = model.Password.Trim(),
                    IsAdmin = false,
                    RegisterDate = DateTime.Now
                };

                _context.Users.Add(user);
                _context.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var email = model.Email.Trim();
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            
            if (user == null || string.IsNullOrWhiteSpace(user.Password) || string.IsNullOrEmpty(model.Password) || user.Password != model.Password)
            {
                ModelState.AddModelError("Password", "Email hoặc mật khẩu không đúng");
                return View(model);
            }
            string role = user.IsAdmin == true ? "Admin" : "User";

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName ?? email),
                new Claim(ClaimTypes.Email, user.Email ?? email),
                new Claim("userId", user.Id.ToString()),
                new Claim("IsAdmin", (user.IsAdmin == true).ToString()),
                new Claim(ClaimTypes.Role, role)
            };


            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);


            if (user.IsAdmin == true)
            {
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            }
            return RedirectToAction("Index", "Home", new { area = "" });
        }


        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }


        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }
    }

}
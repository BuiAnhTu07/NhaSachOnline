using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;
using System.Security.Claims;

namespace NhaSachOnline.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AccountController(NhaSachOnlineContext db, IPasswordHasher<User> hasher) : Controller
{
    private string? Local(string? url) => Url.IsLocalUrl(url) ? url : null;

    [HttpGet]
    public IActionResult Register(string? returnUrl) =>
        View(new RegisterViewModel { ReturnUrl = Local(returnUrl) });

    [HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim();
        if (model.FullName.Trim().Length < 2)
            ModelState.AddModelError(nameof(model.FullName), "Họ tên quá ngắn.");
        if (await db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng.");
        if (!ModelState.IsValid) return View(model);

        var user = new User
        {
            FullName = model.FullName.Trim(), Email = email, IsAdmin = false,
            RegisterDate = DateTime.Now, IsPasswordHashed = true
        };
        user.Password = hasher.HashPassword(user, model.Password);
        db.Users.Add(user);
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng.");
            return View(model);
        }
        TempData["Success"] = "Đã tạo tài khoản. Mời bạn đăng nhập.";
        return RedirectToAction(nameof(Login), new { returnUrl = Local(model.ReturnUrl) });
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl) =>
        View(new LoginViewModel { ReturnUrl = Local(returnUrl) });

    [HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
        var result = Verify(user, model.Password);
        if (user == null || result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            return View(model);
        }
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.Password = hasher.HashPassword(user, model.Password);
            await db.SaveChangesAsync();
        }

        if (User.Identity?.IsAuthenticated == true &&
            User.FindFirstValue(ClaimTypes.NameIdentifier) != user.Id.ToString())
            HttpContext.Session.Clear();

        await IssueCookie(user, model.RememberMe);
        if (Local(model.ReturnUrl) is string next) return LocalRedirect(next);
        return user.IsAdmin == true
            ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
            : RedirectToAction("Index", "Home");
    }

    [Authorize, HttpGet]
    public async Task<IActionResult> Profile()
    {
        var user = await CurrentAccount();
        if (user == null) return Challenge();
        return View(new ProfileViewModel { FullName = user.FullName ?? "", Email = user.Email });
    }

    [Authorize, HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        var user = await CurrentAccount();
        if (user == null) return Challenge();
        model.Email = user.Email;
        if (model.FullName?.Trim().Length < 2)
            ModelState.AddModelError(nameof(model.FullName), "Họ tên quá ngắn.");
        if (model.NewPassword != null || model.CurrentPassword != null || model.ConfirmPassword != null)
        {
            if (model.NewPassword == null)
                ModelState.AddModelError(nameof(model.NewPassword), "Vui lòng nhập mật khẩu mới.");
            if (Verify(user, model.CurrentPassword) == PasswordVerificationResult.Failed)
                ModelState.AddModelError(nameof(model.CurrentPassword), "Mật khẩu hiện tại không đúng.");
        }
        if (!ModelState.IsValid) return View(model);
        user.FullName = model.FullName!.Trim();
        if (model.NewPassword != null)
        {
            user.Password = hasher.HashPassword(user, model.NewPassword);
            user.SessionVersion = Guid.NewGuid();
        }
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateConcurrencyException) { return Challenge(); }
        var auth = await HttpContext.AuthenticateAsync();
        await IssueCookie(user, auth.Properties?.IsPersistent == true);
        TempData["Success"] = "Đã cập nhật thông tin tài khoản.";
        return RedirectToAction(nameof(Profile));
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home", new { area = "" });
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = 403;
        return View();
    }

    private Task<User?> CurrentAccount()
    {
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
        return db.Users.SingleOrDefaultAsync(u => u.Id == id);
    }

    private PasswordVerificationResult Verify(User? user, string? password) =>
        user is { IsPasswordHashed: true, Password: not null } && !string.IsNullOrEmpty(password)
            ? hasher.VerifyHashedPassword(user, user.Password, password)
            : PasswordVerificationResult.Failed;

    private Task IssueCookie(User user, bool persistent)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName ?? user.Email ?? ""),
            new Claim(ClaimTypes.Email, user.Email ?? ""),
            new Claim(ClaimTypes.Role, user.IsAdmin == true ? "Admin" : "User"),
            new Claim("version", user.SessionVersion.ToString())
        };
        var scheme = CookieAuthenticationDefaults.AuthenticationScheme;
        return HttpContext.SignInAsync(scheme, new ClaimsPrincipal(new ClaimsIdentity(claims, scheme)),
            new AuthenticationProperties { IsPersistent = persistent });
    }
}

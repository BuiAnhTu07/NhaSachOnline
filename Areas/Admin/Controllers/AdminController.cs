using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;

namespace NhaSachOnline.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
// Kiểm tra mã chống giả mạo cho toàn ứng dụng trong Program.cs.
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public abstract class AdminController(NhaSachOnlineContext db) : Controller
{
    protected NhaSachOnlineContext Db { get; } = db;

    // Chỉ phân trang sau khi lọc và sắp xếp ổn định theo khóa.
    protected async Task<List<T>> PageAsync<T>(IQueryable<T> query, int page)
    {
        const int size = 15;
        var total = await query.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)size));
        page = Math.Clamp(page, 1, pages);
        ViewData["Total"] = total;
        ViewData["Page"] = page;
        ViewData["Pages"] = pages;
        return await query.Skip((page - 1) * size).Take(size).ToListAsync();
    }
}

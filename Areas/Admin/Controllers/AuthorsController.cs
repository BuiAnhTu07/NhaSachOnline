using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Areas.Admin.ViewModels;
using NhaSachOnline.Models;

namespace NhaSachOnline.Areas.Admin.Controllers;

public class AuthorsController(NhaSachOnlineContext db) : AdminController(db)
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = Db.Authors.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(c => c.Name.Contains(search));
        }
        return View(await PageAsync(query.OrderBy(c => c.Name).ThenBy(c => c.Id)
            .Select(c => new CatalogEntry(c.Id, c.Name, c.Biography, c.Products.Count)), page));
    }

    [HttpPost]
    public async Task<IActionResult> Save(int id, string? name, string? biography)
    {
        name = name?.Trim();
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || name.Length > 150 || biography?.Length > 20000)
        {
            TempData["Error"] = "Thông tin tác giả không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }
        var item = id == 0 ? new Author() : await Db.Authors.FindAsync(id);
        if (item == null) return NotFound();
        item.Name = name;
        item.Biography = biography?.Trim();
        if (id == 0) Db.Authors.Add(item);
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = "Đã lưu tác giả.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Chưa thể lưu tác giả. Hãy kiểm tra lại dữ liệu.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await Db.Authors.FindAsync(id);
        if (item == null) return NotFound();
        if (await Db.Products.AnyAsync(p => p.AuthorId == id))
        {
            TempData["Error"] = "Vẫn còn sách thuộc tác giả này.";
            return RedirectToAction(nameof(Index));
        }
        Db.Authors.Remove(item);
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa tác giả.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Không thể xóa tác giả đang được sử dụng.";
        }
        return RedirectToAction(nameof(Index));
    }
}

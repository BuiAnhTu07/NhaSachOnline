using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Areas.Admin.ViewModels;
using NhaSachOnline.Models;

namespace NhaSachOnline.Areas.Admin.Controllers;

public class CategoriesController(NhaSachOnlineContext db) : AdminController(db)
{
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = Db.Categories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(c => c.Name.Contains(search));
        }
        return View(await PageAsync(query.OrderBy(c => c.Name).ThenBy(c => c.Id)
            .Select(c => new CatalogEntry(c.Id, c.Name, c.Description, c.Products.Count)), page));
    }

    [HttpPost]
    public async Task<IActionResult> Save(int id, string? name, string? description)
    {
        name = name?.Trim();
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(name) || name.Length > 100 || description?.Length > 500)
        {
            TempData["Error"] = "Thông tin thể loại không hợp lệ.";
            return RedirectToAction(nameof(Index));
        }
        if (await Db.Categories.AnyAsync(c => c.Id != id && c.Name == name))
        {
            TempData["Error"] = "Tên thể loại đã được sử dụng.";
            return RedirectToAction(nameof(Index));
        }
        var item = id == 0 ? new Category() : await Db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        item.Name = name;
        item.Description = description?.Trim();
        if (id == 0) Db.Categories.Add(item);
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = "Đã lưu thể loại.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Chưa thể lưu thể loại. Hãy kiểm tra lại dữ liệu.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await Db.Categories.FindAsync(id);
        if (item == null) return NotFound();
        if (await Db.Products.AnyAsync(p => p.CategoryId == id))
        {
            TempData["Error"] = "Vẫn còn sách thuộc thể loại này.";
            return RedirectToAction(nameof(Index));
        }
        Db.Categories.Remove(item);
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa thể loại.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Không thể xóa thể loại đang được sử dụng.";
        }
        return RedirectToAction(nameof(Index));
    }
}

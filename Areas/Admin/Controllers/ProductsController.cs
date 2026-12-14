using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Areas.Admin.Controllers;

public class ProductsController(NhaSachOnlineContext db) : AdminController(db)
{
    private IQueryable<Product> Books => Db.Products.AsNoTracking()
        .Include(p => p.Category).Include(p => p.Author);

    public async Task<IActionResult> Index(string? search, bool low = false, int page = 1)
    {
        var query = Books;
        if (low) query = query.Where(p => (p.Quantity ?? 0) <= 5);
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(p => (p.Name != null && p.Name.Contains(search)) ||
                (p.ISBN != null && p.ISBN.Contains(search)) ||
                (p.Author != null && p.Author.Name.Contains(search)) ||
                (p.Category != null && p.Category.Name.Contains(search)));
        }
        return View(await PageAsync(query.OrderByDescending(p => p.Id), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await Books.FirstOrDefaultAsync(p => p.Id == id);
        if (product == null) return NotFound();
        return View(product);
    }

    private async Task<IActionResult> FormAsync(BookFormViewModel model)
    {
        ViewBag.Categories = new SelectList(await Db.Categories.AsNoTracking()
            .OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        ViewBag.Authors = new SelectList(await Db.Authors.AsNoTracking()
            .OrderBy(a => a.Name).ToListAsync(), "Id", "Name");
        return View(model);
    }

    [HttpGet]
    public Task<IActionResult> Create() => FormAsync(new BookFormViewModel());

    [HttpPost]
    public Task<IActionResult> Create(BookFormViewModel model) => SaveBookAsync(new Product(), model);

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var p = await Db.Products.FindAsync(id);
        if (p == null) return NotFound();
        return await FormAsync(new BookFormViewModel
        {
            Id = p.Id, Name = p.Name ?? "", Price = p.Price, Quantity = p.Quantity,
            CategoryId = p.CategoryId, AuthorId = p.AuthorId, Image = p.Image,
            Publisher = p.Publisher, PublishYear = p.PublishYear, PageCount = p.PageCount,
            ISBN = p.ISBN, Description = p.Description, BookVersion = p.BookVersion
        });
    }

    [HttpPost]
    public async Task<IActionResult> Edit([FromRoute] int id, BookFormViewModel model)
    {
        if (id != model.Id || model.BookVersion is not { Length: 8 }) return BadRequest();
        var product = await Db.Products.FindAsync(id);
        if (product == null) return NotFound();
        Db.Entry(product).Property(p => p.BookVersion).OriginalValue = model.BookVersion;
        return await SaveBookAsync(product, model);
    }

    private async Task<IActionResult> SaveBookAsync(Product product, BookFormViewModel model)
    {
        if (model.CategoryId != null && !await Db.Categories.AnyAsync(c => c.Id == model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Thể loại không còn tồn tại.");
        if (model.AuthorId != null && !await Db.Authors.AnyAsync(a => a.Id == model.AuthorId))
            ModelState.AddModelError(nameof(model.AuthorId), "Tác giả không còn tồn tại.");
        if (model.Price is decimal price && price != decimal.Truncate(price))
            ModelState.AddModelError(nameof(model.Price), "Giá phải là số nguyên đồng.");
        var image = model.Image?.Trim();
        if (!string.IsNullOrEmpty(image) && Shop.Cover(image) == "/images/cover.svg" && image != "/images/cover.svg")
            ModelState.AddModelError(nameof(model.Image), "Hãy nhập đường dẫn ảnh bìa hợp lệ.");
        if (!ModelState.IsValid) return await FormAsync(model);

        var creating = product.Id == 0;
        product.Name = model.Name.Trim();
        product.Price = model.Price;
        product.Quantity = model.Quantity;
        product.CategoryId = model.CategoryId;
        product.AuthorId = model.AuthorId;
        product.Image = image;
        product.Publisher = model.Publisher?.Trim();
        product.PublishYear = model.PublishYear;
        product.PageCount = model.PageCount;
        product.Description = model.Description?.Trim();
        product.ISBN = model.ISBN?.Trim();

        if (creating) Db.Products.Add(product);
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = creating ? "Đã thêm sách." : "Đã cập nhật sách.";
            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "Sách đã thay đổi. Hãy kiểm tra tồn kho mới trước khi sửa tiếp.";
            return RedirectToAction(nameof(Edit), new { id = product.Id });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "Chưa thể lưu. Hãy kiểm tra thông tin sách, thể loại và tác giả.");
            return await FormAsync(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await Db.Products.FindAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id, byte[]? bookVersion)
    {
        if (bookVersion is not { Length: 8 }) return BadRequest();
        var product = await Db.Products.FindAsync(id);
        if (product == null) return NotFound();
        if (await Db.OrderLines.AnyAsync(l => l.ProductId == id))
        {
            TempData["Error"] = "Sách đã có trong đơn hàng. Đặt tồn kho bằng 0 nếu muốn ngừng bán.";
            return RedirectToAction(nameof(Index));
        }
        Db.Entry(product).Property(p => p.BookVersion).OriginalValue = bookVersion;
        Db.Products.Remove(product);
        try
        {
            await Db.SaveChangesAsync();
            TempData["Success"] = "Đã xóa sách.";
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "Sách đã thay đổi hoặc đang được sử dụng. Chưa xóa sách.";
        }
        return RedirectToAction(nameof(Index));
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NhaSachOnline.Models;
using NhaSachOnline.ViewModel;

namespace NhaSachOnline.Controllers;

public class ProductsController(NhaSachOnlineContext db) : Controller
{
    private IQueryable<Product> Books => db.Products.AsNoTracking()
        .Include(p => p.Category).Include(p => p.Author);

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? categoryId, int? authorId,
        string? sort, bool inStock = false, int page = 1)
    {
        const int pageSize = 12;
        var query = Books;
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            if (search.Length > 200) search = search[..200];
            // Tìm tiếng Việt có dấu hoặc không dấu, kể cả đ/d.
            const string collation = "Latin1_General_100_CI_AI";
            var term = search.Replace('đ', 'd').Replace('Đ', 'D');
            query = query.Where(p =>
                EF.Functions.Collate((p.Name ?? "").Replace("đ","d"), collation).Contains(term) ||
                (p.Author != null && EF.Functions.Collate(p.Author.Name.Replace("đ","d"), collation).Contains(term)) ||
                p.ISBN == term);
        }
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId);
        if (authorId.HasValue) query = query.Where(p => p.AuthorId == authorId);
        if (inStock) query = query.Where(p => p.Quantity > 0 && p.Price > 0);
        query = sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price == null).ThenBy(p => p.Price).ThenBy(p => p.Id),
            "price_desc" => query.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            "name" => query.OrderBy(p => p.Name).ThenBy(p => p.Id),
            _ => query.OrderByDescending(p => p.Id)
        };
        var total = await query.CountAsync();
        var pages = Math.Max(1, (int)Math.Ceiling((double)total / pageSize));
        page = Math.Clamp(page, 1, pages);
        return View(new BookListViewModel
        {
            Products = await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync(),
            Categories = await db.Categories.AsNoTracking().Where(c => c.Products.Any()).OrderBy(c => c.Name).ToListAsync(),
            Authors = await db.Authors.AsNoTracking().Where(a => a.Products.Any()).OrderBy(a => a.Name).ToListAsync(),
            Search = search, CategoryId = categoryId, AuthorId = authorId, Sort = sort,
            CurrentPage = page, TotalPages = pages, TotalProducts = total, InStock = inStock
        });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var book = await Books.SingleOrDefaultAsync(p => p.Id == id);
        if (book == null) return NotFound();
        ViewBag.RelatedBooks = await Books.Where(p => p.Id != id && p.CategoryId == book.CategoryId)
            .OrderByDescending(p => p.Quantity > 0).ThenByDescending(p => p.Id).Take(4).ToListAsync();
        return View(book);
    }
}

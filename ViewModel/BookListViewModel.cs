using NhaSachOnline.Models;
namespace NhaSachOnline.ViewModel;

public class BookListViewModel
{
    public List<Product> Products { get; set; } = [];
    public List<Category> Categories { get; set; } = [];
    public List<Author> Authors { get; set; } = [];
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    public string? Sort { get; set; }
    public bool InStock { get; set; }
    public int CurrentPage { get; set; }
    public int TotalPages { get; set; }
    public int TotalProducts { get; set; }
}

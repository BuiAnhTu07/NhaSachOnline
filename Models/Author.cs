using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.Models;

public class Author
{
    public int Id { get; set; }
    [Required, StringLength(150)]
    public string Name { get; set; } = "";
    public string? Biography { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

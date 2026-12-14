using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.Models;

public partial class Product
{
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    public string? Description { get; set; }
    [StringLength(200)]
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public int? PageCount { get; set; }
    [StringLength(30)]
    public string? ISBN { get; set; }
    [Timestamp]
    public byte[] BookVersion { get; set; } = null!;
    public Category? Category { get; set; }
    public Author? Author { get; set; }
}

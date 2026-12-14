using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.ViewModel;

public class BookFormViewModel
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Hãy nhập tên sách."), StringLength(200)]
    public string Name { get; set; } = "";
    [Required(ErrorMessage = "Hãy nhập giá bán.")]
    [Range(typeof(decimal), "1", "1000000000", ErrorMessage = "Giá bán từ 1 đến 1.000.000.000 đồng.")]
    public decimal? Price { get; set; }
    [Required(ErrorMessage = "Hãy nhập tồn kho.")]
    [Range(0, 1000000, ErrorMessage = "Tồn kho từ 0 đến 1.000.000 cuốn.")]
    public int? Quantity { get; set; }
    [StringLength(2048)]
    public string? Image { get; set; }
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    [StringLength(20000)]
    public string? Description { get; set; }
    [StringLength(200)]
    public string? Publisher { get; set; }
    [Range(1000, 2100, ErrorMessage = "Năm xuất bản phải từ 1000 đến 2100.")]
    public int? PublishYear { get; set; }
    [Range(1, 100000, ErrorMessage = "Số trang phải từ 1 đến 100.000.")]
    public int? PageCount { get; set; }
    [StringLength(30)]
    public string? ISBN { get; set; }
    public byte[]? BookVersion { get; set; }
}

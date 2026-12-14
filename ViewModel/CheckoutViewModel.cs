using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.ViewModel;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên người nhận.")]
    [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự.")]
    public string Fullname { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [RegularExpression(@"^(0|\+84)[0-9]{9}$",
        ErrorMessage = "Nhập số điện thoại Việt Nam, ví dụ 0912345678 hoặc +84912345678.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
    [StringLength(500, ErrorMessage = "Địa chỉ tối đa 500 ký tự.")]
    public string Address { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    public string? Note { get; set; }

    public Guid CheckoutKey { get; set; }

    // Số lượng lấy từ phiên, đơn giá lấy từ cơ sở dữ liệu.
    [BindNever, ValidateNever]
    public List<CartItemViewModel> Items { get; set; } = [];

    public decimal Total => Items.Sum(item => item.Total);
}

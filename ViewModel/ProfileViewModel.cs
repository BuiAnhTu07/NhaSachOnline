using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.ViewModel;

public class ProfileViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Họ tên từ 2 đến 50 ký tự.")]
    public string FullName { get; set; } = "";

    [BindNever]
    public string? Email { get; set; }

    [DataType(DataType.Password), StringLength(255)]
    public string? CurrentPassword { get; set; }
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu mới từ 8 đến 100 ký tự.")]
    public string? NewPassword { get; set; }
    [DataType(DataType.Password), Compare(nameof(NewPassword), ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string? ConfirmPassword { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace NhaSachOnline.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhạp Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ: vui lòng nhập lại")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}

using System.ComponentModel.DataAnnotations;

namespace MobileShoppeWeb.Models.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(30, ErrorMessage = "Tên đăng nhập tối đa 30 ký tự")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Mật khẩu tối đa 100 ký tự")]
        public string Password { get; set; } = string.Empty;

        // Dùng để chuyển hướng sau khi login (nếu có)
        public string? ReturnUrl { get; set; }
    }
}

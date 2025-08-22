using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore; // dùng cho [Index]

namespace MobileShoppeWeb.Models
{
    // TUỲ CHỌN: bật dòng dưới để tạo Unique Index cho Username (sau đó Add-Migration + Update-Database)
    [Index(nameof(Username), IsUnique = true)]
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập!")]
        [StringLength(30)]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu!")]
        [StringLength(255)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty; // Lưu ý: luôn hash ở Controller

        [Required(ErrorMessage = "Nhập họ tên!")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [RegularExpression("^(Admin|Employee)$", ErrorMessage = "Role chỉ được Admin hoặc Employee.")]
        [Display(Name = "Quyền")]
        public string Role { get; set; } = "Employee"; // Admin hoặc Employee

        [StringLength(20)]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ!")]
        [Display(Name = "Điện thoại")]
        public string? Phone { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ!")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Kích hoạt")]
        public bool Status { get; set; } = true; // true: active, false: khóa
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MobileShoppeWeb.Models
{
    public class Mobile
    {
        [Key]
        public int MobileID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số IMEI!")]
        [StringLength(16, MinimumLength = 15, ErrorMessage = "IMEI phải 15-16 ký tự số!")]
        public string IMEI { get; set; } = string.Empty;

        [Required(ErrorMessage = "Chọn mẫu điện thoại!")]
        public int ModelID { get; set; }

        [ForeignKey("ModelID")]
        [ValidateNever]
        public MobileModel MobileModel { get; set; } = null!;

        [Display(Name = "Tình trạng")]
        [Required]
        public string Status { get; set; } = "Not Sold";

        [Display(Name = "Bảo hành (tháng)")]
        [Range(0, 60, ErrorMessage = "Bảo hành tối đa 60 tháng!")]
        public int Warranty { get; set; } = 12;

        [Display(Name = "Giá bán (VNĐ)")]
        [Range(0, int.MaxValue, ErrorMessage = "Giá bán không hợp lệ!")]
        public int Price { get; set; }
    }
}

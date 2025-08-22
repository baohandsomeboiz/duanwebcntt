using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MobileShoppeWeb.Models
{
    public class MobileModel
    {
        [Key]
        public int ModelID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số hiệu mẫu điện thoại")]
        [Display(Name = "Số hiệu (Model Number)")]
        public string ModelNum { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải là số không âm")]
        [Display(Name = "Số lượng tồn")]
        public int AvailableQty { get; set; } = 0;

        [Display(Name = "Công ty")]
        public int CompID { get; set; }

        [ForeignKey("CompID")]
        [ValidateNever]
        public Company Company { get; set; }

        // ✅ thêm navigation property ngược để EF hiểu quan hệ 1-nhiều
        [ValidateNever]
        public ICollection<Mobile> Mobiles { get; set; } = new List<Mobile>();
    }
}

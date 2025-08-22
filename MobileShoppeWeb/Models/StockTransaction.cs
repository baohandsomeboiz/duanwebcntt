using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileShoppeWeb.Models
{
    public class StockTransaction
    {
        [Key]
        public int TransID { get; set; }

        [Required(ErrorMessage = "Chọn mẫu điện thoại!")]
        public int ModelID { get; set; }

        [Required(ErrorMessage = "Nhập số lượng!")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0!")]
        public int Quantity { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Nhập số tiền!")]
        [Range(0, int.MaxValue, ErrorMessage = "Số tiền không hợp lệ!")]
        public int Amount { get; set; }

        [ForeignKey("ModelID")]
        public MobileModel? MobileModel { get; set; } // Không có [NotMapped], không [Required]
    }
}

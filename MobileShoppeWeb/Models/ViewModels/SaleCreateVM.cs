using System.ComponentModel.DataAnnotations;

namespace MobileShoppeWeb.Models.ViewModels
{
    public class SaleCreateVM
    {
        // tìm máy
        [Required, StringLength(16, MinimumLength = 15)]
        public string IMEI { get; set; } = null!;

        // thông tin máy hiển thị
        public int? MobileID { get; set; }
        public string? ModelNum { get; set; }
        public string? CompanyName { get; set; }

        [Range(0, int.MaxValue)]
        public int Price { get; set; }

        // khách hàng
        [Required, StringLength(100)]
        public string CustomerName { get; set; } = null!;

        [Required, StringLength(20)]
        public string Phone { get; set; } = null!;

        [StringLength(100), EmailAddress]
        public string? Email { get; set; }

        [StringLength(200)]
        public string? Address { get; set; }
    }
}

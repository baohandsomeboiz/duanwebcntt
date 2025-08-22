using System;
using System.ComponentModel.DataAnnotations;

namespace MobileShoppeWeb.Models.ViewModels
{
    public class ImeiLookupVM
    {
        [Display(Name = "IMEI")]
        [Required, StringLength(16, MinimumLength = 15)]
        public string IMEI { get; set; } = string.Empty;

        // trạng thái tra cứu
        public bool Found { get; set; }
        public bool IsSold { get; set; }
        public string Message { get; set; } = string.Empty;

        // thông tin thiết bị
        public string? ModelNum { get; set; }
        public string? Company { get; set; }

        // thông tin khách hàng / hóa đơn (khi đã bán)
        public string? CustomerName { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public DateTime? SaleDate { get; set; }
        public int? SaleID { get; set; }
        public int? Price { get; set; }
    }
}

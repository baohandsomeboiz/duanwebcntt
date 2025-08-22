using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MobileShoppeWeb.Models
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Họ tên khách hàng")]
        public string FullName { get; set; } = null!;

        [Required, StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string Phone { get; set; } = null!;

        [StringLength(100)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [StringLength(200)]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Quan hệ: 1 khách hàng có nhiều hóa đơn (Sales)
        public ICollection<Sale>? Sales { get; set; }
    }
}

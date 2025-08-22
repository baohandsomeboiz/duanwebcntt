using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MobileShoppeWeb.Models
{
    public class Sale
    {
        [Key] public int SaleID { get; set; }

        [Required] public int MobileID { get; set; }
        [Required] public int CustomerID { get; set; }

        [Range(0, int.MaxValue)]
        public int Price { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(200)]
        public string? Note { get; set; }

        [ForeignKey(nameof(MobileID))] public Mobile Mobile { get; set; } = null!;
        [ForeignKey(nameof(CustomerID))] public Customer Customer { get; set; } = null!;
    }
}

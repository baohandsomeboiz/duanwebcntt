using System.ComponentModel.DataAnnotations;

namespace MobileShoppeWeb.Models.ViewModels
{
    public class CustomerListViewModel
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public DateTime CreatedDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class CustomerDetailsViewModel
    {
        public int CustomerID { get; set; }
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<SaleItemViewModel> Sales { get; set; } = new List<SaleItemViewModel>();
    }

    public class SaleItemViewModel
    {
        public int SaleID { get; set; }
        public string IMEI { get; set; } = "";
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
    }
}

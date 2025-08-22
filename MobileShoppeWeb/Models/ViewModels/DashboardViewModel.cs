namespace MobileShoppeWeb.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal RevenueToday { get; set; }
        public int Orders { get; set; }
        public int LowStock { get; set; }
        public int NewCustomers { get; set; }
    }
}

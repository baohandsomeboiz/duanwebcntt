namespace MobileShoppeWeb.Models.ViewModels
{
    public class InventoryDetailsVM
    {
        // Model điện thoại (mẫu)
        public MobileModel Model { get; set; } = null!;

        // Danh sách máy (IMEI) thuộc mẫu đó
        public List<Mobile> Mobiles { get; set; } = new();
    }
}

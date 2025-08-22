using System.ComponentModel.DataAnnotations;

namespace MobileShoppeWeb.Models
{
    public class Company
    {
        [Key] // Đánh dấu là Primary Key
        public int CompID { get; set; }

        public string CompName { get; set; }
    }
}

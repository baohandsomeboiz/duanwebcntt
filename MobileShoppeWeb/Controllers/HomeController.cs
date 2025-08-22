using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MobileShoppeWeb.Models;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Models.ViewModels;

namespace MobileShoppeWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MobileShoppeContext _context;

        public HomeController(ILogger<HomeController> logger, MobileShoppeContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var viewModel = new DashboardViewModel
            {
                // Doanh thu hôm nay
                RevenueToday = _context.Sales
                    .Where(s => s.Date >= today && s.Date < tomorrow)
                    .Sum(s => (decimal?)s.Price) ?? 0,

                // Ðõn hàng hôm nay
                Orders = _context.Sales
                    .Count(s => s.Date >= today && s.Date < tomorrow),

                // T?n kho = s? máy chýa bán
                LowStock = _context.Mobiles
                    .Count(m => m.Status == "Not Sold"),

                // Khách hàng m?i hôm nay
                NewCustomers = _context.Customers
                    .Count(c => c.CreatedDate >= today && c.CreatedDate < tomorrow)
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

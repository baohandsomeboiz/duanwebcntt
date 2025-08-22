using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Models.ViewModels;

namespace MobileShoppeWeb.Controllers
{
    public class CustomersController : Controller
    {
        private readonly MobileShoppeContext _context;

        public CustomersController(MobileShoppeContext context)
        {
            _context = context;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            var customers = await _context.Customers
                .Select(c => new CustomerListViewModel
                {
                    CustomerID = c.CustomerID,
                    FullName = c.FullName,
                    Email = c.Email,
                    CreatedDate = c.CreatedDate,
                    TotalOrders = c.Sales.Count,
                    TotalSpent = c.Sales.Sum(s => (decimal?)s.Price) ?? 0
                })
                .ToListAsync();

            return View(customers);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var customer = await _context.Customers
                .Include(c => c.Sales)
                .FirstOrDefaultAsync(c => c.CustomerID == id);

            if (customer == null) return NotFound();

            var viewModel = new CustomerDetailsViewModel
            {
                CustomerID = customer.CustomerID,
                FullName = customer.FullName,
                Email = customer.Email,
                Address = customer.Address,
                CreatedDate = customer.CreatedDate,
                Sales = customer.Sales.Select(s => new SaleItemViewModel
                {
                    SaleID = s.SaleID,
                    IMEI = s.Mobile != null ? s.Mobile.IMEI : "",   // ✅ lấy từ Mobile
                    Price = s.Price,
                    Date = s.Date
                }).ToList()
            };

            return View(viewModel);
        }
    }
}

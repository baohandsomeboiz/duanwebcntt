using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Models;
using MobileShoppeWeb.Models.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MobileShoppeWeb.Controllers
{
    public class SalesController : Controller
    {
        private readonly MobileShoppeContext _context;
        public SalesController(MobileShoppeContext context) => _context = context;

        // ====================== DANH SÁCH HÓA ĐƠN ======================
        // GET: /Sales
        public async Task<IActionResult> Index()
        {
            var data = await _context.Sales
                .Include(s => s.Mobile).ThenInclude(m => m.MobileModel).ThenInclude(mm => mm.Company)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.Date)
                .ToListAsync();

            return View(data);
        }

        // ====================== TẠO HÓA ĐƠN ======================
        // GET: /Sales/Create?imei=...
        public async Task<IActionResult> Create(string? imei)
        {
            var vm = new SaleCreateVM();

            if (!string.IsNullOrWhiteSpace(imei))
            {
                imei = imei.Trim();
                var mobile = await _context.Mobiles
                    .Include(m => m.MobileModel).ThenInclude(mm => mm.Company)
                    .FirstOrDefaultAsync(m => m.IMEI == imei);

                if (mobile == null)
                {
                    ModelState.AddModelError("IMEI", "Không tìm thấy IMEI này.");
                }
                else if (!string.Equals(mobile.Status, "Not Sold", StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError("IMEI", "Máy này đã bán hoặc không khả dụng.");
                }
                else
                {
                    vm.IMEI = imei;
                    vm.MobileID = mobile.MobileID;
                    vm.ModelNum = mobile.MobileModel.ModelNum;
                    vm.CompanyName = mobile.MobileModel.Company?.CompName;
                    vm.Price = mobile.Price;
                }
            }

            return View(vm);
        }

        // POST: /Sales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SaleCreateVM vm)
        {
            var mobile = await _context.Mobiles
                .Include(m => m.MobileModel)
                .FirstOrDefaultAsync(m => m.IMEI == vm.IMEI);

            if (mobile == null)
                ModelState.AddModelError("IMEI", "Không tìm thấy IMEI.");

            if (mobile != null && !string.Equals(mobile.Status, "Not Sold", StringComparison.OrdinalIgnoreCase))
                ModelState.AddModelError("IMEI", "Máy này đã bán hoặc không khả dụng.");

            if (!ModelState.IsValid)
                return View(vm);

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // tìm / tạo KH theo Phone
                var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == vm.Phone);
                if (customer == null)
                {
                    customer = new Customer
                    {
                        FullName = vm.CustomerName,
                        Phone = vm.Phone,
                        Email = vm.Email,
                        Address = vm.Address
                    };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }

                // tạo Sale
                var sale = new Sale
                {
                    MobileID = mobile!.MobileID,
                    CustomerID = customer.CustomerID,
                    Price = vm.Price,
                    Date = DateTime.Now
                };
                _context.Sales.Add(sale);

                // cập nhật máy & tồn kho
                mobile.Status = "Sold";
                var model = await _context.MobileModels.FirstAsync(x => x.ModelID == mobile.ModelID);
                if (model.AvailableQty > 0) model.AvailableQty -= 1;

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                return RedirectToAction(nameof(Details), new { id = sale.SaleID });
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                ModelState.AddModelError("", "Không thể tạo giao dịch: " + ex.Message);
                return View(vm);
            }
        }

        // ====================== CHI TIẾT HÓA ĐƠN ======================
        // GET: /Sales/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Mobile).ThenInclude(m => m.MobileModel).ThenInclude(mm => mm.Company)
                .Include(s => s.Customer)
                .FirstOrDefaultAsync(s => s.SaleID == id);

            if (sale == null) return NotFound();
            return View(sale);
        }

        // ====================== TRA CỨU IMEI / KHÁCH HÀNG ======================
        // GET: /Sales/ImeiLookup
        public IActionResult ImeiLookup() => View(new ImeiLookupVM());

        // POST: /Sales/ImeiLookup
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImeiLookup(ImeiLookupVM vm)
        {
            if (!ModelState.IsValid) return View(vm);
            await PopulateLookup(vm);
            return View(vm);
        }

        // Helper: nạp dữ liệu tra cứu vào ViewModel
        private async Task PopulateLookup(ImeiLookupVM vm)
        {
            vm.IMEI = vm.IMEI?.Trim();

            var mobile = await _context.Mobiles
                .Include(m => m.MobileModel).ThenInclude(mm => mm.Company)
                .FirstOrDefaultAsync(m => m.IMEI == vm.IMEI);

            if (mobile == null)
            {
                vm.Found = false;
                vm.Message = "Không tìm thấy IMEI trong hệ thống.";
                return;
            }

            vm.Found = true;
            vm.ModelNum = mobile.MobileModel.ModelNum;
            vm.Company = mobile.MobileModel.Company?.CompName;

            var sold = string.Equals(mobile.Status, "Sold", StringComparison.OrdinalIgnoreCase);
            vm.IsSold = sold;

            if (!sold)
            {
                vm.Message = "Máy chưa bán.";
                return;
            }

            // đã bán -> lấy thông tin khách hàng và hóa đơn gần nhất
            var sale = await _context.Sales
                .Where(s => s.MobileID == mobile.MobileID)
                .Include(s => s.Customer)
                .OrderByDescending(s => s.Date)
                .FirstOrDefaultAsync();

            if (sale != null)
            {
                vm.SaleID = sale.SaleID;
                vm.SaleDate = sale.Date;
                vm.Price = sale.Price;

                vm.CustomerName = sale.Customer?.FullName;
                vm.Phone = sale.Customer?.Phone;
                vm.Email = sale.Customer?.Email;

                vm.Message = "Đã bán.";
            }
            else
            {
                vm.Message = "Máy có trạng thái 'Sold' nhưng chưa tìm được hóa đơn.";
            }
        }
    }
}

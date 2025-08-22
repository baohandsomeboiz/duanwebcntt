using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Models;

namespace MobileShoppeWeb.Controllers
{
    public class StockTransactionsController : Controller
    {
        private readonly MobileShoppeContext _context;

        public StockTransactionsController(MobileShoppeContext context)
        {
            _context = context;
        }

        // GET: StockTransactions
        public async Task<IActionResult> Index()
        {
            var mobileShoppeContext = _context.StockTransactions
                .Include(s => s.MobileModel)
                .ThenInclude(m => m.Company);
            return View(await mobileShoppeContext.ToListAsync());
        }

        // GET: StockTransactions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockTransaction = await _context.StockTransactions
                .Include(s => s.MobileModel)
                .ThenInclude(m => m.Company)
                .FirstOrDefaultAsync(m => m.TransID == id);
            if (stockTransaction == null)
            {
                return NotFound();
            }

            return View(stockTransaction);
        }

        // GET: StockTransactions/Create
        public IActionResult Create()
        {
            ViewData["ModelID"] = new SelectList(
                _context.MobileModels.Include(m => m.Company)
                .Select(m => new { m.ModelID, Name = m.ModelNum + " (" + m.Company.CompName + ")" }),
                "ModelID", "Name"
            );
            return View();
        }

        // POST: StockTransactions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TransID,ModelID,Quantity,Amount")] StockTransaction stockTransaction)
        {
            if (ModelState.IsValid)
            {
                stockTransaction.Date = DateTime.Now; // Gán ngày nhập hàng tự động
                _context.Add(stockTransaction);

                // ---- CỘNG DỒN TỒN KHO ----
                var model = await _context.MobileModels.FindAsync(stockTransaction.ModelID);
                if (model != null)
                {
                    model.AvailableQty += stockTransaction.Quantity;
                    _context.Update(model);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Nếu có lỗi validate thì nạp lại dropdown + in rõ lỗi ra View
            var allErrors = ModelState.Values.SelectMany(v => v.Errors);
            string errString = string.Join("<br>", allErrors.Select(x => x.ErrorMessage));
            ViewBag.ErrorDebug = errString; // Gửi lỗi ra View

            ViewData["ModelID"] = new SelectList(
                _context.MobileModels.Include(m => m.Company)
                .Select(m => new { m.ModelID, Name = m.ModelNum + " (" + m.Company.CompName + ")" }),
                "ModelID", "Name", stockTransaction.ModelID
            );
            return View(stockTransaction);
        }

        // GET: StockTransactions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockTransaction = await _context.StockTransactions.FindAsync(id);
            if (stockTransaction == null)
            {
                return NotFound();
            }
            ViewData["ModelID"] = new SelectList(
                _context.MobileModels.Include(m => m.Company)
                .Select(m => new { m.ModelID, Name = m.ModelNum + " (" + m.Company.CompName + ")" }),
                "ModelID", "Name", stockTransaction.ModelID
            );
            return View(stockTransaction);
        }

        // POST: StockTransactions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TransID,ModelID,Quantity,Amount,Date")] StockTransaction stockTransaction)
        {
            if (id != stockTransaction.TransID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(stockTransaction);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StockTransactionExists(stockTransaction.TransID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ModelID"] = new SelectList(
                _context.MobileModels.Include(m => m.Company)
                .Select(m => new { m.ModelID, Name = m.ModelNum + " (" + m.Company.CompName + ")" }),
                "ModelID", "Name", stockTransaction.ModelID
            );
            return View(stockTransaction);
        }

        // GET: StockTransactions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var stockTransaction = await _context.StockTransactions
                .Include(s => s.MobileModel)
                .ThenInclude(m => m.Company)
                .FirstOrDefaultAsync(m => m.TransID == id);
            if (stockTransaction == null)
            {
                return NotFound();
            }

            return View(stockTransaction);
        }

        // POST: StockTransactions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var stockTransaction = await _context.StockTransactions.FindAsync(id);
            if (stockTransaction != null)
            {
                _context.StockTransactions.Remove(stockTransaction);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StockTransactionExists(int id)
        {
            return _context.StockTransactions.Any(e => e.TransID == id);
        }
    }
}

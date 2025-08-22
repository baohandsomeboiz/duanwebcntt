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
    public class MobilesController : Controller
    {
        private readonly MobileShoppeContext _context;

        public MobilesController(MobileShoppeContext context)
        {
            _context = context;
        }

        // GET: Mobiles
        public async Task<IActionResult> Index()
        {
            var mobileShoppeContext = _context.Mobiles
                .Include(m => m.MobileModel)
                .ThenInclude(mm => mm.Company);
            return View(await mobileShoppeContext.ToListAsync());
        }

        // GET: Mobiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var mobile = await _context.Mobiles
                .Include(m => m.MobileModel)
                .ThenInclude(mm => mm.Company)
                .FirstOrDefaultAsync(m => m.MobileID == id);
            if (mobile == null) return NotFound();

            return View(mobile);
        }

        // GET: Mobiles/Create
        public IActionResult Create()
        {
            LoadModelDropdown();
            return View();
        }

        // POST: Mobiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MobileID,IMEI,ModelID,Status,Warranty,Price")] Mobile mobile)
        {
            // Kiểm tra IMEI đã tồn tại chưa
            if (_context.Mobiles.Any(m => m.IMEI == mobile.IMEI))
            {
                ModelState.AddModelError("IMEI", "IMEI này đã tồn tại!");
            }

            // Trạng thái mặc định nếu chưa nhập
            if (string.IsNullOrEmpty(mobile.Status))
                mobile.Status = "Not Sold";

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(mobile);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    // Lỗi DB
                    ModelState.AddModelError("", "Lỗi khi lưu dữ liệu: " + ex.InnerException?.Message ?? ex.Message);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            }
            // Nạp lại dropdown nếu có lỗi
            LoadModelDropdown(mobile.ModelID);
            return View(mobile);
        }

        // GET: Mobiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var mobile = await _context.Mobiles.FindAsync(id);
            if (mobile == null) return NotFound();

            LoadModelDropdown(mobile.ModelID);
            return View(mobile);
        }

        // POST: Mobiles/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MobileID,IMEI,ModelID,Status,Warranty,Price")] Mobile mobile)
        {
            if (id != mobile.MobileID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mobile);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MobileExists(mobile.MobileID))
                        return NotFound();
                    else
                        throw;
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu dữ liệu: " + ex.InnerException?.Message ?? ex.Message);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                }
            }
            LoadModelDropdown(mobile.ModelID);
            return View(mobile);
        }

        // GET: Mobiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var mobile = await _context.Mobiles
                .Include(m => m.MobileModel)
                .ThenInclude(mm => mm.Company)
                .FirstOrDefaultAsync(m => m.MobileID == id);
            if (mobile == null) return NotFound();

            return View(mobile);
        }

        // POST: Mobiles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mobile = await _context.Mobiles.FindAsync(id);
            if (mobile != null)
            {
                _context.Mobiles.Remove(mobile);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MobileExists(int id)
        {
            return _context.Mobiles.Any(e => e.MobileID == id);
        }

        private void LoadModelDropdown(object selectedModelID = null)
        {
            // Dropdown Model: "ModelNum - CompName"
            var models = _context.MobileModels.Include(m => m.Company)
                .Select(m => new { m.ModelID, Name = m.ModelNum + " - " + m.Company.CompName }).ToList();
            ViewData["ModelID"] = new SelectList(models, "ModelID", "Name", selectedModelID);
        }
    }
}

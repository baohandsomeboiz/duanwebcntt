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
    public class MobileModelsController : Controller
    {
        private readonly MobileShoppeContext _context;

        public MobileModelsController(MobileShoppeContext context)
        {
            _context = context;
        }

        // GET: MobileModels
        public async Task<IActionResult> Index()
        {
            var mobileShoppeContext = _context.MobileModels.Include(m => m.Company);
            return View(await mobileShoppeContext.ToListAsync());
        }

        // GET: MobileModels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileModel = await _context.MobileModels
                .Include(m => m.Company)
                .FirstOrDefaultAsync(m => m.ModelID == id);
            if (mobileModel == null)
            {
                return NotFound();
            }

            return View(mobileModel);
        }

        // GET: MobileModels/Create
        public IActionResult Create()
        {
            ViewData["CompID"] = new SelectList(_context.Companies, "CompID", "CompName");
            return View();
        }

        // POST: MobileModels/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ModelID,ModelNum,AvailableQty,CompID")] MobileModel mobileModel)
        {
            Console.WriteLine("==> ĐÃ VÀO ACTION CREATE POST"); // Log vào đây

            if (ModelState.IsValid)
            {
                Console.WriteLine("==> MODELSTATE HỢP LỆ, SẼ LƯU DB");
                _context.Add(mobileModel);
                await _context.SaveChangesAsync();
                Console.WriteLine("==> ĐÃ LƯU DB");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                Console.WriteLine("==> MODELSTATE KHÔNG HỢP LỆ!!!");
                // In ra lỗi ModelState
                foreach (var key in ModelState.Keys)
                {
                    var state = ModelState[key];
                    foreach (var error in state.Errors)
                    {
                        Console.WriteLine($"Lỗi tại '{key}': {error.ErrorMessage}");
                    }
                }
            }
            ViewData["CompID"] = new SelectList(_context.Companies, "CompID", "CompName", mobileModel.CompID);
            return View(mobileModel);
        }

        // GET: MobileModels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileModel = await _context.MobileModels.FindAsync(id);
            if (mobileModel == null)
            {
                return NotFound();
            }
            ViewData["CompID"] = new SelectList(_context.Companies, "CompID", "CompName", mobileModel.CompID);
            return View(mobileModel);
        }

        // POST: MobileModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ModelID,ModelNum,AvailableQty,CompID")] MobileModel mobileModel)
        {
            if (id != mobileModel.ModelID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mobileModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MobileModelExists(mobileModel.ModelID))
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
            ViewData["CompID"] = new SelectList(_context.Companies, "CompID", "CompName", mobileModel.CompID);
            return View(mobileModel);
        }

        // GET: MobileModels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mobileModel = await _context.MobileModels
                .Include(m => m.Company)
                .FirstOrDefaultAsync(m => m.ModelID == id);
            if (mobileModel == null)
            {
                return NotFound();
            }

            return View(mobileModel);
        }

        // POST: MobileModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mobileModel = await _context.MobileModels.FindAsync(id);
            if (mobileModel != null)
            {
                _context.MobileModels.Remove(mobileModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MobileModelExists(int id)
        {
            return _context.MobileModels.Any(e => e.ModelID == id);
        }
    }
}

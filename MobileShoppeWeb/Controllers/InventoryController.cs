using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Models;
using MobileShoppeWeb.Models.ViewModels; // <-- BẮT BUỘC CÓ DÒNG NÀY

public class InventoryController : Controller
{
    private readonly MobileShoppeContext _context;
    public InventoryController(MobileShoppeContext context) => _context = context;

    // GET: /Inventory
    public async Task<IActionResult> Index(string? q)
    {
        var query = _context.MobileModels
            .Include(m => m.Company)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(m =>
                m.ModelNum.Contains(q) ||
                m.Company.CompName.Contains(q));
        }

        var list = await query
            .OrderBy(m => m.Company.CompName)
            .ThenBy(m => m.ModelNum)
            .ToListAsync();

        return View(list);
    }

    // GET: /Inventory/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var mm = await _context.MobileModels
            .Include(x => x.Company)
            .FirstOrDefaultAsync(x => x.ModelID == id);

        if (mm == null) return NotFound();

        var phones = await _context.Mobiles
            .Where(x => x.ModelID == id)
            .OrderByDescending(x => x.MobileID)
            .ToListAsync();

        var vm = new InventoryDetailsVM
        {
            Model = mm,
            Mobiles = phones
        };

        return View(vm); // => sẽ render Views/Inventory/Details.cshtml
    }
}

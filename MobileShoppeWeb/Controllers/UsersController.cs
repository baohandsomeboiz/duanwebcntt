using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Models;
using MobileShoppeWeb.Utils; // PasswordHasher

namespace MobileShoppeWeb.Controllers
{
    public class UsersController : Controller
    {
        private readonly MobileShoppeContext _context;

        public UsersController(MobileShoppeContext context)
        {
            _context = context;
        }

        // tiện ích nạp dropdown Role
        private void LoadRoles(string? selected = null)
        {
            ViewBag.Roles = new SelectList(new[] { "Admin", "Employee" }, selected);
        }

        // GET: Users
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .OrderByDescending(u => u.CreatedDate)
                .ToListAsync();
            return View(users);
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(m => m.UserID == id);
            if (user == null) return NotFound();

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            LoadRoles();
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Username,Password,FullName,Role,Phone,Email,Status")] User user)
        {
            // Kiểm tra trùng Username
            if (await _context.Users.AnyAsync(u => u.Username == user.Username))
            {
                ModelState.AddModelError(nameof(user.Username), "Tên đăng nhập đã tồn tại!");
            }

            if (!ModelState.IsValid)
            {
                LoadRoles(user.Role);
                return View(user);
            }

            try
            {
                // Hash password trước khi lưu
                if (!string.IsNullOrWhiteSpace(user.Password))
                {
                    user.Password = PasswordHasher.Hash(user.Password);
                }

                user.CreatedDate = DateTime.Now;
                _context.Add(user);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Không thể lưu dữ liệu: " + (ex.InnerException?.Message ?? ex.Message));
                LoadRoles(user.Role);
                return View(user);
            }
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FindAsync(id);
            if (user == null) return NotFound();

            // Không đưa password hash ra form; để trống Password khi edit
            user.Password = string.Empty;

            LoadRoles(user.Role);
            return View(user);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UserID,Username,Password,FullName,Role,Phone,Email,Status")] User form)
        {
            if (id != form.UserID) return NotFound();

            // Kiểm tra trùng Username (trừ chính mình)
            if (await _context.Users.AnyAsync(u => u.Username == form.Username && u.UserID != form.UserID))
            {
                ModelState.AddModelError(nameof(form.Username), "Tên đăng nhập đã được dùng bởi người khác!");
            }

            if (!ModelState.IsValid)
            {
                LoadRoles(form.Role);
                return View(form);
            }

            var dbUser = await _context.Users.FindAsync(id);
            if (dbUser == null) return NotFound();

            try
            {
                dbUser.Username = form.Username;
                dbUser.FullName = form.FullName;
                dbUser.Role = form.Role;
                dbUser.Phone = form.Phone;
                dbUser.Email = form.Email;
                dbUser.Status = form.Status;

                // Nếu người dùng nhập mật khẩu mới -> hash và cập nhật
                if (!string.IsNullOrWhiteSpace(form.Password))
                {
                    dbUser.Password = PasswordHasher.Hash(form.Password);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", "Không thể cập nhật: " + (ex.InnerException?.Message ?? ex.Message));
                LoadRoles(form.Role);
                return View(form);
            }
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var user = await _context.Users.FirstOrDefaultAsync(m => m.UserID == id);
            if (user == null) return NotFound();

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

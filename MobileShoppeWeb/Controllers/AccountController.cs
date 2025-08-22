using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using MobileShoppeWeb.Data;
using MobileShoppeWeb.Utils;
using MobileShoppeWeb.Models.ViewModels; // dùng LoginVM đã tách riêng

namespace MobileShoppeWeb.Controllers
{
    public class AccountController : Controller
    {
        private readonly MobileShoppeContext _context;
        public AccountController(MobileShoppeContext context) => _context = context;

        // GET: /Account/Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginVM());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginVM vm, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(vm);

            var username = vm.Username.Trim();
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Status);

            if (user == null || !PasswordHasher.Verify(vm.Password, user.Password))
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(vm);
            }

            // ⬇️ Nếu mật khẩu đang lưu chưa phải BCrypt (dữ liệu cũ), nâng cấp lên BCrypt ngay lần đăng nhập đầu
            if (!PasswordHasher.IsBCryptHash(user.Password))
            {
                user.Password = PasswordHasher.Hash(vm.Password);
                await _context.SaveChangesAsync();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.GivenName, string.IsNullOrWhiteSpace(user.FullName) ? user.Username : user.FullName),
                new Claim(ClaimTypes.Role, user.Role) // "Admin" hoặc "Employee"
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProps = new AuthenticationProperties
            {
                IsPersistent = false // đổi true nếu có "Ghi nhớ đăng nhập"
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProps);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/Denied
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Denied() => View();
    }
}

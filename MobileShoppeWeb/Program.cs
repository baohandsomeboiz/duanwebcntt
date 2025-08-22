using MobileShoppeWeb.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using MobileShoppeWeb.Utils;
using MobileShoppeWeb.Models;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<MobileShoppeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// MVC
builder.Services.AddControllersWithViews();

// Session (nếu dùng)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 🔐 Cookie Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthentication(); // quan trọng: trước Authorization
app.UseAuthorization();

// Route mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ====== Data migrations + FIX legacy password + seed admin ======
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MobileShoppeContext>();
    await db.Database.MigrateAsync();

    // 1) Re-hash toàn bộ user có mật khẩu legacy (không phải BCrypt)
    var legacyUsers = await db.Users
        .Where(u => u.Password != null
            && !u.Password.StartsWith("$2a$")
            && !u.Password.StartsWith("$2b$")
            && !u.Password.StartsWith("$2y$"))
        .ToListAsync();

    if (legacyUsers.Count > 0)
    {
        foreach (var u in legacyUsers)
        {
            // u.Password hiện đang là plain/legacy -> băm lại sang BCrypt
            u.Password = PasswordHasher.Hash(u.Password);
        }
        await db.SaveChangesAsync();
    }

    // 2) Seed admin nếu chưa có
    if (!await db.Users.AnyAsync(u => u.Username == "admin"))
    {
        var admin = new User
        {
            Username = "admin",
            Password = PasswordHasher.Hash("Admin@123"), // đổi sau khi test
            FullName = "System Administrator",
            Role = "Admin",
            Status = true,
            Email = "admin@example.com",
            Phone = "0900000000",
            CreatedDate = DateTime.Now
        };
        db.Users.Add(admin);
        await db.SaveChangesAsync();
    }
}


app.Run();

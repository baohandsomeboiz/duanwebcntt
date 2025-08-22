using Microsoft.EntityFrameworkCore;
using MobileShoppeWeb.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace MobileShoppeWeb.Data
{
    public class MobileShoppeContext : DbContext
    {
        public MobileShoppeContext(DbContextOptions<MobileShoppeContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }
        // Các DbSet khác bạn sẽ thêm sau
        public DbSet<MobileModel> MobileModels { get; set; }
        public DbSet<StockTransaction> StockTransactions { get; set; }

        public DbSet<Mobile> Mobiles { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Customer> Customers { get; set; } = default!;
        public DbSet<Sale> Sales { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .HasIndex(c => c.Phone)
                .IsUnique();

            modelBuilder.Entity<Sale>()
                .HasIndex(s => s.MobileID)
                .IsUnique();
        }



    }
}
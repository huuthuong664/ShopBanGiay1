using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using shopbangiay.Models;

namespace shopbangiay.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Các DbSet cho Model
        public DbSet<Shoe> Shoes { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cấu hình độ chính xác cho decimal
            builder.Entity<Shoe>()
                .Property(s => s.Price)
                .HasPrecision(18, 2);

            builder.Entity<CartItem>()
                .Property(ci => ci.Price)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .Property(o => o.OrderTotal)
                .HasPrecision(18, 2);

            builder.Entity<OrderDetail>()
                .Property(od => od.UnitPrice) // ✅ dùng UnitPrice
                .HasPrecision(18, 2);

            // ❌ Nếu TotalPrice chỉ là property get => không cần config
            // Nếu bạn lưu TotalPrice trong DB thì giữ lại dòng dưới:
            // builder.Entity<OrderDetail>().Property(od => od.TotalPrice).HasPrecision(18, 2);
        }
    }
}

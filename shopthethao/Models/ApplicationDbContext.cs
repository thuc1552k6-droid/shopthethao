using System.Data.Entity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace shopthethao.Models
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        // Kết nối trùng Web.config
        public ApplicationDbContext() : base("ShopDb", throwIfV1Schema: false)
        {
            // Log SQL vào cửa sổ Output khi Debug
            this.Database.Log = s => System.Diagnostics.Debug.WriteLine("EF-SQL: " + s);
        }

        public static ApplicationDbContext Create() => new ApplicationDbContext();

        // ===== Shop entities =====
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }   // đã có
        public DbSet<OrderStatusHistory> OrderStatusHistories { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Order (1) --- (N) OrderItem
            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .WillCascadeOnDelete(true);

            // Product (1) --- (N) OrderItem
            modelBuilder.Entity<OrderItem>()
                .HasRequired(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .WillCascadeOnDelete(false);

            // Nếu bạn muốn Order liên kết User
            // modelBuilder.Entity<Order>()
            //     .HasOptional(o => o.User)
            //     .WithMany()
            //     .HasForeignKey(o => o.UserId)
            //     .WillCascadeOnDelete(false);
        }
    }
}

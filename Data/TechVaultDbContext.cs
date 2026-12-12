using Microsoft.EntityFrameworkCore;
using TechVault.Data.Entities;
using TechVault.Data.Seed;

namespace TechVault.Data
{
    public class TechVaultDbContext : DbContext
    {
        public TechVaultDbContext(DbContextOptions<TechVaultDbContext> options)
            : base(options) { }

        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductSpec> ProductSpecs { get; set; }
        public virtual DbSet<DigitalLicenseKey> DigitalLicenseKeys { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderItem> OrderItems { get; set; }
        public virtual DbSet<WishlistItem> WishlistItems { get; set; }
        public virtual DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category (Self-Referencing 1-to-Many)
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(c => c.Slug).IsUnique();
                entity.HasOne(c => c.ParentCategory)
                      .WithMany(c => c.SubCategories)
                      .HasForeignKey(c => c.ParentCategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(p => p.SKU).IsUnique();
                entity.HasIndex(p => p.Slug).IsUnique();
                entity.HasOne(p => p.Category)
                      .WithMany(c => c.Products)
                      .HasForeignKey(p => p.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ProductSpec (1-to-Many Cascade)
            modelBuilder.Entity<ProductSpec>(entity =>
            {
                entity.HasOne(s => s.Product)
                      .WithMany(p => p.Specs)
                      .HasForeignKey(s => s.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // DigitalLicenseKey
            modelBuilder.Entity<DigitalLicenseKey>(entity =>
            {
                entity.HasIndex(k => k.LicenseKey).IsUnique();
                entity.HasOne(k => k.Product)
                      .WithMany(p => p.LicenseKeys)
                      .HasForeignKey(k => k.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(k => k.OrderItem)
                      .WithMany(oi => oi.AssignedKeys)
                      .HasForeignKey(k => k.OrderItemId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            // Order
            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasIndex(o => o.OrderNumber).IsUnique();
                entity.HasOne(o => o.User)
                      .WithMany(u => u.Orders)
                      .HasForeignKey(o => o.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // OrderItem
            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.HasOne(oi => oi.Order)
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey(oi => oi.OrderId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(oi => oi.Product)
                      .WithMany(p => p.OrderItems)
                      .HasForeignKey(oi => oi.ProductId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // WishlistItem (Many-to-Many Composite Primary Key)
            modelBuilder.Entity<WishlistItem>(entity =>
            {
                entity.HasKey(w => new { w.UserId, w.ProductId });
                entity.HasOne(w => w.User)
                      .WithMany(u => u.WishlistItems)
                      .HasForeignKey(w => w.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(w => w.Product)
                      .WithMany(p => p.WishlistItems)
                      .HasForeignKey(w => w.ProductId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Coupon
            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.HasIndex(c => c.Code).IsUnique();
            });

            TechVaultSeedData.Apply(modelBuilder);
        }
    }
}
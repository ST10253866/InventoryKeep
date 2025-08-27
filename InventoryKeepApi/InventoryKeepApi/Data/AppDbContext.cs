using Microsoft.EntityFrameworkCore;
using InventoryKeepApi.Models;

namespace InventoryKeepApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets (Tables)
        public DbSet<Company> Companies { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Rack> Racks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unique email for users
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            // Company relationships
            modelBuilder.Entity<Location>()
                .HasOne(l => l.Company)
                .WithMany(c => c.Locations)
                .HasForeignKey(l => l.CompanyId);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Company)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CompanyId);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Company)
                .WithMany(c => c.Users)
                .HasForeignKey(u => u.CompanyId);

            // Warehouse relationships
            modelBuilder.Entity<Warehouse>()
                .HasOne(w => w.Location)
                .WithMany(l => l.Warehouses)
                .HasForeignKey(w => w.LocationId);

            // Rack relationships
            modelBuilder.Entity<Rack>()
                .HasOne(r => r.Warehouse)
                .WithMany(w => w.Racks)
                .HasForeignKey(r => r.WarehouseId);

            // Inventory relationships
            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Product)
                .WithMany(p => p.Inventory)
                .HasForeignKey(i => i.ProductId);

            modelBuilder.Entity<Inventory>()
                .HasOne(i => i.Rack)
                .WithMany(r => r.Inventory)
                .HasForeignKey(i => i.RackId);

            // Optional: composite key for inventory uniqueness (product per rack)
            modelBuilder.Entity<Inventory>()
                .HasIndex(i => new { i.ProductId, i.RackId })
                .IsUnique();
        }
    }
}
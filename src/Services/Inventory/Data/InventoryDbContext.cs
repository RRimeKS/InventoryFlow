using InventoryFlow.Inventory.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Inventory.Api.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<InventoryLot> InventoryLots { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Stok eksiye düşmesin (Optional)
            // modelBuilder.Entity<InventoryLot>().ToTable("InventoryLots");
        }
    }
}

using InventoryFlow.Procurement.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Procurement.Api.Data
{
    public class ProcurementDbContext : DbContext
    {
        public ProcurementDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<InboundOrder> InboundOrders { get; set; }
        public DbSet<InboundOrderItem> InboundOrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InboundOrder>().HasMany(o => o.Items).WithOne().HasForeignKey(i => i.InboundOrderId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}

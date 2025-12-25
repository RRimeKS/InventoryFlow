using InventoryFlow.Sales.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryFlow.Sales.Api.Data
{
    public class SalesDbContext : DbContext
    {
        public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options)
        {
        }

        public DbSet<SalesOrder> Orders { get; set; }
        public DbSet<SalesOrderItem> OrderItems { get; set; }
    }
}
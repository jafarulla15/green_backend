using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Warehouses.Models
{
    public partial class WarehouseDbContext : DbContext
    {

        public WarehouseDbContext()
        {

        }
        public WarehouseDbContext(DbContextOptions<WarehouseDbContext> options)
            : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("WarehouseDbContext"));
            }
        }
        public virtual DbSet<Warehouse> Warehouse { get; set; }
        public virtual DbSet<WarehouseTransfer> WarehouseTransfer { get; set; }
        public virtual DbSet<WarehouseTransferDetails> WarehouseTransferDetails { get; set; }
        public virtual DbSet<WarehouseAdjustment> WarehouseAdjustment { get; set; }
        public virtual DbSet<WarehouseAdjustmentDetails> WarehouseAdjustmentDetails { get; set; }
        public virtual DbSet<StockAdjustment> StockAdjustment { get; set; }
        public virtual DbSet<StockAdjustmentType> StockAdjustmentType { get; set; }
        public virtual DbSet<Stock> Stock { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

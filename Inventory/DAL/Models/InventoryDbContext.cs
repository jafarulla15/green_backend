using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Models
{
    public partial class InventoryDbContext : DbContext
    {

        public InventoryDbContext()
        {

        }
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("InventoryDbContext"));
            }
        }
        public virtual DbSet<InventoryCategory> InventoryCategory { get; set; }
        public virtual DbSet<InventoryCollection> InventoryCollection { get; set; }
        public virtual DbSet<InventoryCustomer> InventoryCustomer { get; set; }
        public virtual DbSet<InventoryManufacturer> InventoryManufacturer { get; set; }
        public virtual DbSet<InventoryPayment> InventoryPayment { get; set; }
        public virtual DbSet<InventoryPriceSetting> InventoryPriceSetting { get; set; }
        public virtual DbSet<PriceType> PriceType { get; set; }
        public virtual DbSet<InventoryProduct> InventoryProduct { get; set; }
        public virtual DbSet<InventoryProductItem> InventoryProductItem { get; set; }
        public virtual DbSet<InventoryPurchase> InventoryPurchase { get; set; }
        public virtual DbSet<InventorySales> InventorySales { get; set; }
        public virtual DbSet<PurchaseItem> PurchaseItem { get; set; }
        public virtual DbSet<PurchaseReturn> PurchaseReturn { get; set; }
        public virtual DbSet<PurchaseReturnItem> PurchaseReturnItem { get; set; }
        public virtual DbSet<SalesItem> SalesItem { get; set; }
        public virtual DbSet<SalesReturn> SalesReturn { get; set; }
        public virtual DbSet<SalesReturnItem> SalesReturnItem { get; set; }
        public virtual DbSet<Supplier> Supplier { get; set; }
        public virtual DbSet<Unit> Unit { get; set; }
        public virtual DbSet<UnitConversion> UnitConversion { get; set; }
        public virtual DbSet<Vendor> Vendor { get; set; }
        public virtual DbSet<VATCollection> VATCollection { get; set; }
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

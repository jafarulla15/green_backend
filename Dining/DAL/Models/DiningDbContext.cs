using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Dining.Models
{
    public partial class DiningDbContext : DbContext
    {

        public DiningDbContext()
        {

        }
        public DiningDbContext(DbContextOptions<DiningDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("DiningDbContext"));
            }
        }
        public virtual DbSet<DiningBill> DiningBill { get; set; }
        public virtual DbSet<DiningBillCollection> DiningBillCollection { get; set; }
        public virtual DbSet<DiningBillDetails> DiningBillDetails { get; set; }
        public virtual DbSet<DiningBoarder> DiningBoarder { get; set; }
        //public virtual DbSet<DiningBoarderExternal> DiningBoarderExternal { get; set; }
        public virtual DbSet<DiningExpense> DiningExpense { get; set; }
        public virtual DbSet<DiningMeal> DiningMeal { get; set; }
        public virtual DbSet<DiningMealAttendance> DiningMealAttendance { get; set; }
        public virtual DbSet<DiningMealManage> DiningMealManage { get; set; }
        public virtual DbSet<DiningStockAdjustment> DiningStockAdjustment { get; set; }
        public virtual DbSet<DiningStockAdjustmentDetails> DiningStockAdjustmentDetails { get; set; }
        public virtual DbSet<DiningStockManage> DiningStockManage { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

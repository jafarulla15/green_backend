using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Expense.Models
{
    public partial class ExpenseDbContext : DbContext
    {

        public ExpenseDbContext()
        {

        }
        public ExpenseDbContext(DbContextOptions<ExpenseDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("ExpenseDbContext"));
            }
        }
        public virtual DbSet<ExpenseHead> ExpenseHead { get; set; }
        public virtual DbSet<ExpenseVoucher> ExpenseVoucher { get; set; }
        public virtual DbSet<FixedExpense> FixedExpense { get; set; }
        public virtual DbSet<FixedExpensePayable> FixedExpensePayable { get; set; }
        public virtual DbSet<FixedExpenseSetting> FixedExpenseSetting { get; set; }
        public virtual DbSet<GeneralExpense> GeneralExpense { get; set; }
        public virtual DbSet<PurchaseGood> PurchaseGood { get; set; }
        public virtual DbSet<PurchasedGoodsDetails> PurchasedGoodsDetails { get; set; }
        public virtual DbSet<StockProduct> StockProduct { get; set; }
        public virtual DbSet<ServiceProviders> ServiceProviders { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Finance.Models
{
    public partial class FinanceDbContext : DbContext
    {
        public FinanceDbContext()
        {

        }
        public FinanceDbContext(DbContextOptions<FinanceDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("FinanceDbContext"));
            }
        }
        public virtual DbSet<InitialValue> InitialValue { get; set; }
        public virtual DbSet<InitialValueTransaction> InitialValueTransaction { get; set; }
        public virtual DbSet<InitialValueDetails> InitialValueDetails { get; set; }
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
        public virtual DbSet<BankAccount> BankAccount { get; set; }
        public virtual DbSet<BankTransfer> BankTransfer { get; set; }
        public virtual DbSet<MobileBankingAccount> MobileBankingAccount { get; set; }
        public virtual DbSet<MobileBankingTransfer> MobileBankingTransfer { get; set; }
        public virtual DbSet<InternalTransfer> InternalTransfer { get; set; }
        public virtual DbSet<ExternalTransfer> ExternalTransfer { get; set; }
        public virtual DbSet<ExternalPerson> ExternalPerson { get; set; }
        public virtual DbSet<SupplierCompany> SupplierCompany { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

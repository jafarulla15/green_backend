using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace BalanceTransfer.Models
{
    public partial class BalanceTransferDbContext : DbContext
    {

        public BalanceTransferDbContext()
        {

        }
        public BalanceTransferDbContext(DbContextOptions<BalanceTransferDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("BalanceTransferDbContext"));
            }
        }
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

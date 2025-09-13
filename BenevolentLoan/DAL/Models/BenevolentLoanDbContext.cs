using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace BenevolentLoan.Models
{
    public partial class BenevolentLoanDbContext : DbContext
    {
        public BenevolentLoanDbContext()
        {

        }
        public BenevolentLoanDbContext(DbContextOptions<BenevolentLoanDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("BenevolentLoanDbContext"));
            }
        }
        public virtual DbSet<PaymentInstallment> PaymentInstallment { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

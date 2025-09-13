using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Fee.Models
{
    public partial class FeeDbContext : DbContext
    {

        public FeeDbContext()
        {

        }
        public FeeDbContext(DbContextOptions<FeeDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("FeeDbContext"));
            }
        }
        public virtual DbSet<Fees> Fees { get; set; }
        public virtual DbSet<FeeCollection> FeeCollection { get; set; }
        public virtual DbSet<FeeCollectionDetails> FeeCollectionDetails { get; set; }
        public virtual DbSet<FeeDeduction> FeeDeduction { get; set; }
        public virtual DbSet<FeeDeductionDetails> FeeDeductionDetails { get; set; }
        public virtual DbSet<FeePayable> FeePayable { get; set; }
        public virtual DbSet<FeeSetting> FeeSetting { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

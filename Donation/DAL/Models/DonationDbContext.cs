using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Donation.Models
{
    public partial class DonationDbContext : DbContext
    {

        public DonationDbContext()
        {

        }
        public DonationDbContext(DbContextOptions<DonationDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("DonationDbContext"));
            }
        }
        public virtual DbSet<DonationHead> DonationHead { get; set; }
        public virtual DbSet<Donor> Donor { get; set; }
        public virtual DbSet<DonationSetting> DonationSetting { get; set; }
        public virtual DbSet<DonationPayable> DonationPayable { get; set; }        
        public virtual DbSet<DonationCollection> DonationCollection { get; set; }
        public virtual DbSet<DonationCollectionDetails> DonationCollectionDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

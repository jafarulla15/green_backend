using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Hostel.Models
{
    public partial class HostelDbContext : DbContext
    {

        public HostelDbContext()
        {

        }
        public HostelDbContext(DbContextOptions<HostelDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("HostelDbContext"));
            }
        }
        public virtual DbSet<HostelBoarder> HostelBoarder { get; set; }
        public virtual DbSet<HostelSeatAllocationAndVacant> HostelSeatAllocationAndVacant { get; set; }
        public virtual DbSet<HostelName> HostelName { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

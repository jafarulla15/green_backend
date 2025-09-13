using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Holiday.Models
{
    public partial class HolidayDbContext : DbContext
    {
        public HolidayDbContext()
        {

        }
        public HolidayDbContext(DbContextOptions<HolidayDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("HolidayDbContext"));
            }
        }
        public DbSet<HolidayName> HolidayName { get; set; }
        public DbSet<HolidaySetting> HolidaySetting { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

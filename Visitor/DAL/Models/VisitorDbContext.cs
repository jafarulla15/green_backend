using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Visitor.Models
{
    public partial class VisitorDbContext : DbContext
    {

        public VisitorDbContext()
        {

        }
        public VisitorDbContext(DbContextOptions<VisitorDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("VisitorDbContext"));
            }
        }
        public DbSet<Visitors> Visitors { get; set; }
        public DbSet<VisitorAppointment> VisitorAppointment { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

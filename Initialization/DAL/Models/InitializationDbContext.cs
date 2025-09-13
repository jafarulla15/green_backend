using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Initialization.Models
{
    public partial class InitializationDbContext : DbContext
    {

        public InitializationDbContext()
        {

        }
        public InitializationDbContext(DbContextOptions<InitializationDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("InitializationDbContext"));
            }
        }
        public virtual DbSet<InitialValue> InitialValue { get; set; }
        public virtual DbSet<InitialValueTransaction> InitialValueTransaction { get; set; }
        public virtual DbSet<InitialValueDetails> InitialValueDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

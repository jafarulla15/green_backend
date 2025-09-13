using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace DeviceIntegration.Models
{
    public partial class DeviceIntegrationDbContext : DbContext
    {

        public DeviceIntegrationDbContext()
        {

        }
        public DeviceIntegrationDbContext(DbContextOptions<DeviceIntegrationDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("DeviceIntegrationDbContext"));
            }
        }
        public virtual DbSet<BiometricInfo> BiometricInfo { get; set; }
        public virtual DbSet<BiometricInfoDetails> BiometricInfoDetails { get; set; }
        public virtual DbSet<BiometricLog> BiometricLog { get; set; }
        public virtual DbSet<BiometricDevice> BiometricDevice { get; set; }
        public virtual DbSet<BiometricDeviceCommunication> BiometricDeviceCommunication { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

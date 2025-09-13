using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace GreeenLeaf_IdentityServer.Models
{
    public partial class UserDbContext : DbContext
    {

        public UserDbContext()
        {

        }
        public UserDbContext(DbContextOptions<UserDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("UserDbContext"));
            }
        }
        public DbSet<User> User { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

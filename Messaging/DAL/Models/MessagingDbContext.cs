using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Messaging.Models
{
    public partial class MessagingDbContext : DbContext
    {

        public MessagingDbContext()
        {

        }
        public MessagingDbContext(DbContextOptions<MessagingDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("MessagingDbContext"));
            }
        }
        public virtual DbSet<MessageApiSetting> MessageApiSetting{ get; set; }
        public virtual DbSet<MessageHistory> MessageHistory { get; set; }
        public virtual DbSet<MessagePurchase> MessagePurchase { get; set; }
        public virtual DbSet<MessageSetting> MessageSetting { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

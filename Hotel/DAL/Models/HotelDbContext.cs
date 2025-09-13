using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Models
{
    public partial class HotelDbContext : DbContext
    {

        public HotelDbContext()
        {

        }
        public HotelDbContext(DbContextOptions<HotelDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("HotelDbContext"));
            }
        }
        public virtual DbSet<HotelName> HotelName { get; set; }
        public virtual DbSet<HotelFloor> HotelFloor { get; set; }
        public virtual DbSet<HotelRoom> HotelRoom { get; set; }
        public virtual DbSet<HotelSeat> HotelSeat { get; set; }
        public virtual DbSet<HotelAgent> HotelAgent { get; set; }
        public virtual DbSet<HotelReservation> HotelReservation { get; set; }
        public virtual DbSet<HotelTravelerDetails> HotelTravelerDetails { get; set; }
        public virtual DbSet<HotelCheckInCheckOutHistory> HotelCheckInCheckOutHistory { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Library.Models
{
    public partial class LibraryDbContext : DbContext
    {

        public LibraryDbContext()
        {

        }
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("LibraryDbContext"));
            }
        }
        public virtual DbSet<BookCategory> BookCategory { get; set; }
        public virtual DbSet<LibraryBook> LibraryBook { get; set; }
        public virtual DbSet<LibraryBookIssue> LibraryBookIssue { get; set; }
        public virtual DbSet<LibraryMember> LibraryMember { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

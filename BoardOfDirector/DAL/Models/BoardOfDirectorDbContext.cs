using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace BoardOfDirector.Models
{
    public partial class BoardOfDirectorDbContext : DbContext
    {

        public BoardOfDirectorDbContext()
        {

        }
        public BoardOfDirectorDbContext(DbContextOptions<BoardOfDirectorDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("BoardOfDirectorDbContext"));
            }
        }
        public DbSet<SyndicateMember> SyndicateMember { get; set; }
        public DbSet<SyndicateMeeting> SyndicateMeeting { get; set; }
        public DbSet<SyndicateBoardSession> SyndicateBoardSession { get; set; }
        public DbSet<SyndicateElection> SyndicateElection { get; set; }
        public DbSet<MemberDesignation> MemberDesignation { get; set; }
        //public DbSet<SyndicateMemberDetails> SyndicateMemberDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

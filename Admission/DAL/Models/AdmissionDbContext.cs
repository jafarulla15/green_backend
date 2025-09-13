using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Admission.Models
{
    public partial class AdmissionDbContext : DbContext
    {
        public AdmissionDbContext()
        {

        }
        public AdmissionDbContext(DbContextOptions<AdmissionDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("AdmissionDbContext"));
            }
        }

        public virtual DbSet<Student> Applicants { get; set; }
        public virtual DbSet<StudentGurdian> StudentGurdian { get; set; }
        public virtual DbSet<StudentDocument> StudentDocument { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

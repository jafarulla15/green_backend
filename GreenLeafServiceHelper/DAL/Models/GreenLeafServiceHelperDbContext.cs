using GreenLeafServiceHelper.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace GreenLeafServiceHelper.Models
{
    public partial class GreenLeafServiceHelperDbContext : DbContext
    {

        public GreenLeafServiceHelperDbContext()
        {

        }
        public GreenLeafServiceHelperDbContext(DbContextOptions<GreenLeafServiceHelperDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("GreenLeafServiceHelperDbContext"));
            }
        }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<MessageSetting> MessageSetting { get; set; }
        public DbSet<MessagePurchase> MessagePurchase { get; set; }
        public DbSet<MessageApiSetting> MessageApiSetting { get; set; }
        public DbSet<MessageHistory> MessageHistory { get; set; }
        public DbSet<ReportTemplate> Report { get; set; }
        public DbSet<Exceptions> Exceptions { get; set; }
        public DbSet<CodeGenerate> CodeGenerate { get; set; }
        public virtual DbSet<AcademicInstitute> AcademicInstitute { get; set; }
        public DbSet<AcademicYear> AcademicYear { get; set; }
        public virtual DbSet<Campus> Campus { get; set; }
        public virtual DbSet<Country> Country { get; set; }
        public virtual DbSet<DecisionMaking> DecisionMaking { get; set; }
        public virtual DbSet<Designation> Designation { get; set; }
        public virtual DbSet<District> District { get; set; }
        public virtual DbSet<DistrictPostOffice> DistrictPostOffice { get; set; }
        public virtual DbSet<DistrictUpazila> DistrictUpazila { get; set; }
        public virtual DbSet<DistrictUpazilaUnion> DistrictUpazilaUnion { get; set; }
        public virtual DbSet<Division> Division { get; set; }
        public virtual DbSet<EducationBoard> EducationBoard { get; set; }
        public virtual DbSet<Institute> Institute { get; set; }
        public virtual DbSet<LoginInfo> LoginInfo { get; set; }
        public virtual DbSet<MonthlyIncome> MonthlyIncome { get; set; }
        public virtual DbSet<Profession> Profession { get; set; }
        public virtual DbSet<RelationShip> RelationShip { get; set; }
        public virtual DbSet<Subject> Subject { get; set; }
    }
}

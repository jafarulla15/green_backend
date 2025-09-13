using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace ServiceHelper.Models
{
    public partial class ServiceHelperDbContext : DbContext
    {

        public ServiceHelperDbContext()
        {

        }
        public ServiceHelperDbContext(DbContextOptions<ServiceHelperDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("ServiceHelperDbContext"));
            }
        }
        public DbSet<User> User { get; set; }
        public DbSet<LoginInfo> LoginInfo { get; set; }
        public DbSet<UserRole> UserRole { get; set; }
        public DbSet<UserRoleManage> UserRoleManage { get; set; }
        public DbSet<PasswordChangeRequest> PasswordChangeRequest { get; set; }
        public DbSet<UserCreateRequest> UserCreateRequest { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<SupplierCompany> SupplierCompany { get; set; }
        public DbSet<ReportTemplate> Report { get; set; }
        public DbSet<Exceptions> Exceptions { get; set; }
        public DbSet<CodeGenerate> CodeGenerate { get; set; }
        public DbSet<AcademicInstitute> AcademicInstitute { get; set; }
        public DbSet<AcademicYear> AcademicYear { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<DecisionMaking> DecisionMaking { get; set; }
        public DbSet<Designation> Designation { get; set; }
        public DbSet<District> District { get; set; }
        public DbSet<DistrictPostOffice> DistrictPostOffice { get; set; }
        public DbSet<DistrictUpazila> DistrictUpazila { get; set; }
        public DbSet<DistrictUpazilaUnion> DistrictUpazilaUnion { get; set; }
        public DbSet<Division> Division { get; set; }
        public DbSet<EducationBoard> EducationBoard { get; set; }
        public DbSet<NonEmployee> NonEmployee { get; set; }
        public DbSet<Institute> Institute { get; set; }
        public DbSet<Campus> Campus { get; set; }
        public DbSet<MonthlyIncome> MonthlyIncome { get; set; }
        public DbSet<Profession> Profession { get; set; }
        public DbSet<RelationShip> RelationShip { get; set; }
        public DbSet<HolidayName> HolidayName { get; set; }
        public DbSet<HolidaySetting> HolidaySetting { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace HumanResource.Models
{
    public partial class HumanResourceDbContext : DbContext
    {

        public HumanResourceDbContext()
        {

        }
        public HumanResourceDbContext(DbContextOptions<HumanResourceDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("HumanResourceDbContext"));
            }
        }
        public virtual DbSet<EmployeeAttendanceDetails> EmployeeAttendanceDetails { get; set; }
        public virtual DbSet<EmployeeType> EmployeeType { get; set; }
        public virtual DbSet<Designation> Designation { get; set; }
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<BiometricInfo> BiometricInfo { get; set; }
        public virtual DbSet<EmployeeAcquiredLeave> EmployeeAcquiredLeave { get; set; }
        public virtual DbSet<EmployeeAcquiredLeaveName> EmployeeAcquiredLeaveName { get; set; }
        public virtual DbSet<EmployeeAcquiredLeaveSetting> EmployeeAcquiredLeaveSetting { get; set; }
        public DbSet<EmployeeLeaveApplicationSetting> EmployeeLeaveApplicationSetting { get; set; }
        public virtual DbSet<EmployeeAddress> EmployeeAddress { get; set; }
        public virtual DbSet<EmployeeAllowanceName> EmployeeAllowanceName { get; set; }
        public virtual DbSet<EmployeeAllowancePayable> EmployeeAllowancePayable { get; set; }
        public virtual DbSet<EmployeeAllowanceSetting> EmployeeAllowanceSetting { get; set; }
        public virtual DbSet<EmployeeAllowanceSettingDetails> EmployeeAllowanceSettingDetails { get; set; }
        public virtual DbSet<EmployeeAttendance> EmployeeAttendance { get; set; }
        public virtual DbSet<EmployeeAvailedLeave> EmployeeAvailedLeave { get; set; }
        public virtual DbSet<EmployeeBasicInfo> EmployeeBasicInfo { get; set; }
        public virtual DbSet<EmployeeDocument> EmployeeDocument { get; set; }
        public virtual DbSet<EmployeeEduQual> EmployeeEduQual { get; set; }
        public virtual DbSet<EmployeeLeaveApplication> EmployeeLeaveApplication { get; set; }
        public virtual DbSet<EmployeePayScale> EmployeePayScale { get; set; }
        public virtual DbSet<EmployeeProvidentFund> EmployeeProvidentFund { get; set; }
        public virtual DbSet<EmployeeProvidentFundName> EmployeeProvidentFundName { get; set; }
        public virtual DbSet<EmployeeProvidentFundSetting> EmployeeProvidentFundSetting { get; set; }
        public virtual DbSet<EmployeeRefPersonDetails> EmployeeRefPersonDetails { get; set; }
        public virtual DbSet<EmployeeSalaryAllowancePayment> EmployeeSalaryAllowancePayment { get; set; }
        public virtual DbSet<EmployeeSalaryPayable> EmployeeSalaryPayable { get; set; }
        public virtual DbSet<EmployeeSalarySetting> EmployeeSalarySetting { get; set; }
        public virtual DbSet<EmployeeAttendanceTimeSchedule> EmployeeAttendanceTimeSchedule { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

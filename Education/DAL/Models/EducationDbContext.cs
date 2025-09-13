using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Education.Models
{
    public partial class EducationDbContext : DbContext
    {
        public EducationDbContext()
        {

        }
        public EducationDbContext(DbContextOptions<EducationDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("EducationDbContext"));
            }
        }
        //public virtual DbSet<Student> Applicants { get; set; }
        public virtual DbSet<StudentGurdian> StudentGurdian { get; set; }
        public virtual DbSet<StudentDocument> StudentDocument { get; set; }
        public virtual DbSet<ClassGroup> ClassGroup { get; set; }
        public virtual DbSet<ClassName> ClassName { get; set; }
        public virtual DbSet<ClassPeriod> ClassPeriod { get; set; }
        public virtual DbSet<ClassRoutine> ClassRoutine { get; set; }
        public virtual DbSet<ClassRoutineDetails> ClassRoutineDetails { get; set; }
        public virtual DbSet<ClassSetting> ClassSetting { get; set; }
        public virtual DbSet<ClassSubject> ClassSubject { get; set; }
        public virtual DbSet<ClassWorkAndHomeWork> ClassWorkAndHomeWork { get; set; }
        public virtual DbSet<ShiftSection> ShiftSection { get; set; }
        public virtual DbSet<Student> Student { get; set; }
        public virtual DbSet<StudentAttendance> StudentAttendance { get; set; }
        public virtual DbSet<StudentLeaveApplication> StudentLeaveApplication { get; set; }
        public virtual DbSet<StudentLeaveApplicationSetting> StudentLeaveApplicationSetting { get; set; }
        public virtual DbSet<Syllabus> Syllabus { get; set; }
        public virtual DbSet<Subject> Subject { get; set; }
        public virtual DbSet<Fees> Fees { get; set; }
        public virtual DbSet<FeeCollection> FeeCollection { get; set; }
        public virtual DbSet<FeeCollectionDetails> FeeCollectionDetails { get; set; }
        public virtual DbSet<FeeDeduction> FeeDeduction { get; set; }
        public virtual DbSet<FeeDeductionDetails> FeeDeductionDetails { get; set; }
        public virtual DbSet<FeePayable> FeePayable { get; set; }
        public virtual DbSet<FeeSetting> FeeSetting { get; set; }
        public virtual DbSet<Donor> SWDonor { get; set; }
        public virtual DbSet<DonationSetting> SWDonationSetting { get; set; }
        public virtual DbSet<DonationHead> SWDonationHead { get; set; }
        public virtual DbSet<DonationDistribution> SWDonationDistribution { get; set; }
        public virtual DbSet<DonationDistributionDetails> SWDonationDistributionDetails { get; set; }
        public virtual DbSet<DonationPayable> SWDonationPayable { get; set; }
        public virtual DbSet<DonationCollection> SWDonationCollection { get; set; }
        public virtual DbSet<DonationCollectionDetails> SWDonationCollectionDetails { get; set; }
        public virtual DbSet<DonationCandidate> SWDonationCandidate { get; set; }
        public virtual DbSet<DonationAllocation> SWDonationAllocation { get; set; }
        public virtual DbSet<DonationAllocationDetails> SWDonationAllocationDetails { get; set; }
        public virtual DbSet<SwAllocationPayable> SWAllocationPayable { get; set; }
        public virtual DbSet<CharacterReport> CharacterReport { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

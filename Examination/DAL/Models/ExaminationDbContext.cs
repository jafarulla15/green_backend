using Common.EntityModels;
using Microsoft.EntityFrameworkCore;

namespace Examination.Models
{
    public partial class ExaminationDbContext : DbContext
    {

        public ExaminationDbContext()
        {

        }
        public ExaminationDbContext(DbContextOptions<ExaminationDbContext> options)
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
                optionsBuilder.UseSqlServer(configuration.GetConnectionString("ExaminationDbContext"));
            }
        }
        public virtual DbSet<ExamApplicable> ExamApplicable { get; set; }
        public virtual DbSet<ExamineCommittee> ExamineCommittee { get; set; }
        public virtual DbSet<Examiner> Examiner { get; set; }        
        //public virtual DbSet<ExaminerDetails> ExaminerDetails { get; set; }
        public virtual DbSet<ExamineSetting> ExamineSetting { get; set; }
        public virtual DbSet<ExamName> ExamName { get; set; }
        public virtual DbSet<ExamObtainedMark> ExamObtainedMark { get; set; }
        public virtual DbSet<ExamQuestion> ExamQuestion { get; set; }
        public virtual DbSet<ExamRoutine> ExamRoutine { get; set; }
        public virtual DbSet<ExamSchedule> ExamSchedule { get; set; }
        public virtual DbSet<ExamSetting> ExamSetting { get; set; }
        public virtual DbSet<ExamSettingDetails> ExamSettingDetails { get; set; }
        public virtual DbSet<ExamineSettingDetails> ExamineSettingDetails { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}

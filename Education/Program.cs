using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Education.BLL;
using Education.Models;
using Education.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<AddressFormater, AddressFormater>();
builder.Services.AddScoped<IRepository<ClassGroup>, Repository<ClassGroup>>();
builder.Services.AddScoped<IRepository<ClassName>, Repository<ClassName>>();
builder.Services.AddScoped<IRepository<ClassPeriod>, Repository<ClassPeriod>>();
builder.Services.AddScoped<IRepository<ClassRoutine>, Repository<ClassRoutine>>();
builder.Services.AddScoped<IRepository<ClassRoutineDetails>, Repository<ClassRoutineDetails>>();
builder.Services.AddScoped<IRepository<ClassSetting>, Repository<ClassSetting>>();
builder.Services.AddScoped<IRepository<ClassSubject>, Repository<ClassSubject>>();
builder.Services.AddScoped<IRepository<ClassWorkAndHomeWork>, Repository<ClassWorkAndHomeWork>>();
builder.Services.AddScoped<IRepository<ShiftSection>, Repository<ShiftSection>>();
builder.Services.AddScoped<IRepository<StudentAttendance>, Repository<StudentAttendance>>();
builder.Services.AddScoped<IRepository<StudentDocument>, Repository<StudentDocument>>();
builder.Services.AddScoped<IRepository<StudentLeaveApplication>, Repository<StudentLeaveApplication>>();
builder.Services.AddScoped<IRepository<StudentLeaveApplicationSetting>, Repository<StudentLeaveApplicationSetting>>();
builder.Services.AddScoped<IRepository<Student>, Repository<Student>>();
builder.Services.AddScoped<IRepository<StudentGurdian>, Repository<StudentGurdian>>();
builder.Services.AddScoped<IRepository<Syllabus>, Repository<Syllabus>>();
builder.Services.AddScoped<IRepository<Subject>, Repository<Subject>>();
builder.Services.AddScoped<IRepository<Fees>, Repository<Fees>>();
builder.Services.AddScoped<IRepository<FeeSetting>, Repository<FeeSetting>>();
builder.Services.AddScoped<IRepository<FeePayable>, Repository<FeePayable>>();
builder.Services.AddScoped<IRepository<FeeCollection>, Repository<FeeCollection>>();
builder.Services.AddScoped<IRepository<FeeCollectionDetails>, Repository<FeeCollectionDetails>>();
builder.Services.AddScoped<IRepository<FeeDeduction>, Repository<FeeDeduction>>();
builder.Services.AddScoped<IRepository<FeeDeductionDetails>, Repository<FeeDeductionDetails>>();
builder.Services.AddScoped<IRepository<Donor>, Repository<Donor>>();
builder.Services.AddScoped<IRepository<DonationSetting>, Repository<DonationSetting>>();
builder.Services.AddScoped<IRepository<DonationPayable>, Repository<DonationPayable>>();
builder.Services.AddScoped<IRepository<DonationHead>, Repository<DonationHead>>();
builder.Services.AddScoped<IRepository<DonationDistribution>, Repository<DonationDistribution>>();
builder.Services.AddScoped<IRepository<DonationDistributionDetails>, Repository<DonationDistributionDetails>>();
builder.Services.AddScoped<IRepository<DonationCollection>, Repository<DonationCollection>>();
builder.Services.AddScoped<IRepository<DonationCollectionDetails>, Repository<DonationCollectionDetails>>();
builder.Services.AddScoped<IRepository<DonationCandidate>, Repository<DonationCandidate>>();
builder.Services.AddScoped<IRepository<DonationAllocation>, Repository<DonationAllocation>>();
builder.Services.AddScoped<IRepository<DonationAllocationDetails>, Repository<DonationAllocationDetails>>();
builder.Services.AddScoped<IRepository<SwAllocationPayable>, Repository<SwAllocationPayable>>();

builder.Services.AddScoped<ClassGroupBLL>();
builder.Services.AddScoped<ClassNameBLL>();
builder.Services.AddScoped<ClassPeriodBLL>();
builder.Services.AddScoped<ClassRoutineBLL>();
builder.Services.AddScoped<EntireClassInClassRoutineBLL>();
builder.Services.AddScoped<ClassSettingBLL>();
builder.Services.AddScoped<ClassSubjectBLL>();
builder.Services.AddScoped<ClassWorkAndHomeWorkBLL>();
builder.Services.AddScoped<ShiftSectionBLL>();
builder.Services.AddScoped<StudentAttendenceBLL>();
builder.Services.AddScoped<StudentDocumentBLL>();
builder.Services.AddScoped<StudentLeaveApplicationBLL>();
builder.Services.AddScoped<StudentLeaveApplicationSettingBLL>();
builder.Services.AddScoped<StudentBLL>();
builder.Services.AddScoped<SyllabusBLL>();
builder.Services.AddScoped<SubjectBLL>();
builder.Services.AddScoped<EducationDataListBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
builder.Services.AddScoped<ApplicantBLL>();
builder.Services.AddScoped<ApplicantDocumentBLL>();
builder.Services.AddScoped<ReportBLL>();
builder.Services.AddScoped<FeesBLL>();
builder.Services.AddScoped<FeeAdditionBLL>();
builder.Services.AddScoped<FeeCollectionBLL>();
builder.Services.AddScoped<FeeDeductionBLL>();
builder.Services.AddScoped<FeePayableBLL>();
builder.Services.AddScoped<FeeSettingsBLL>();
builder.Services.AddScoped<StudentStatementBLL>();
builder.Services.AddScoped<SwDonationAllocationBLL>();
builder.Services.AddScoped<SwDonationCandidateBLL>();
builder.Services.AddScoped<SwDonationCollectionBLL>();
builder.Services.AddScoped<SwDonationDistributionBLL>();
builder.Services.AddScoped<SwDonationHeadBLL>();
builder.Services.AddScoped<SwDonationSettingBLL>();
builder.Services.AddScoped<SwDonorBLL>();
builder.Services.AddScoped<SwDonationPayableBLL>();
builder.Services.AddScoped<SWDonationAllocationPayableBLL>();

// Add services to the container.
builder.Services.AddDbContext<EducationDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("EducationDbContext"), b => b.MigrationsAssembly("Education")));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    //o.Authority = "http://identityserver.gwaybd.com";
    o.Authority = "https://localhost:7001";
    o.Audience = "userApi";
    o.RequireHttpsMetadata = false;
    o.SaveToken = true;
});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

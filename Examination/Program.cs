using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Examination.BLL;
using Examination.Models;
using Examination.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<AddressFormater, AddressFormater>();
builder.Services.AddScoped<IRepository<ExamApplicable>, Repository<ExamApplicable>>();
builder.Services.AddScoped<IRepository<ExamineCommittee>, Repository<ExamineCommittee>>();
builder.Services.AddScoped<IRepository<Examiner>, Repository<Examiner>>();
//builder.Services.AddScoped<IRepository<ExaminerDetails>, Repository<ExaminerDetails>>();
builder.Services.AddScoped<IRepository<ExamineSetting>, Repository<ExamineSetting>>();
builder.Services.AddScoped<IRepository<ExamName>, Repository<ExamName>>();
builder.Services.AddScoped<IRepository<ExamObtainedMark>, Repository<ExamObtainedMark>>();
builder.Services.AddScoped<IRepository<ExamQuestion>, Repository<ExamQuestion>>();
builder.Services.AddScoped<IRepository<ExamRoutine>, Repository<ExamRoutine>>();
builder.Services.AddScoped<IRepository<ExamSchedule>, Repository<ExamSchedule>>();
builder.Services.AddScoped<IRepository<ExamSetting>, Repository<ExamSetting>>();
builder.Services.AddScoped<IRepository<ExamSettingDetails>, Repository<ExamSettingDetails>>();
builder.Services.AddScoped<IRepository<ExamineSettingDetails>, Repository<ExamineSettingDetails>>();

builder.Services.AddScoped<ExamApplicableBLL>();
builder.Services.AddScoped<ExamineCommitteeBLL>();
builder.Services.AddScoped<ExaminerBLL>();
//builder.Services.AddScoped<ExaminerDetailsBLL>();
builder.Services.AddScoped<ExamineSettingBLL>();
builder.Services.AddScoped<ExamineSettingDetailsBLL>();
builder.Services.AddScoped<ExamNameBLL>();
builder.Services.AddScoped<ExamObtainedMarkBLL>();
builder.Services.AddScoped<ExamObtainedMarkDetailsBLL>();
builder.Services.AddScoped<ExamQuestionBLL>();
builder.Services.AddScoped<ExamScheduleBLL>();
builder.Services.AddScoped<ExamSettingBLL>();
builder.Services.AddScoped<ExamSettingDetailsBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
// Add services to the container.
builder.Services.AddDbContext<ExaminationDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("ExaminationDbContext"), b => b.MigrationsAssembly("Examination")));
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

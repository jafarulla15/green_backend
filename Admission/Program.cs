using Admission.BLL;
using Admission.Models;
using Admission.Repository;
using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<Student>, Repository<Student>>();
builder.Services.AddScoped<IRepository<StudentGurdian>, Repository<StudentGurdian>>();
builder.Services.AddScoped<IRepository<StudentDocument>, Repository<StudentDocument>>();

builder.Services.AddScoped<ApplicantBLL>();
builder.Services.AddScoped<ApplicantDocumentBLL>();
builder.Services.AddScoped<ReportBLL>();

builder.Services.AddDbContext<AdmissionDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("AdmissionDbContext"), b => b.MigrationsAssembly("Admission")));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.Authority = "https://localhost:7090";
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

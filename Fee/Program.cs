using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Fee.BLL;
using Fee.Models;
using Fee.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<Fees>, Repository<Fees>>();
builder.Services.AddScoped<IRepository<FeeSetting>, Repository<FeeSetting>>();
builder.Services.AddScoped<IRepository<FeePayable>, Repository<FeePayable>>();
builder.Services.AddScoped<IRepository<FeeCollection>, Repository<FeeCollection>>();
builder.Services.AddScoped<IRepository<FeeCollectionDetails>, Repository<FeeCollectionDetails>>();
builder.Services.AddScoped<IRepository<FeeDeduction>, Repository<FeeDeduction>>();
builder.Services.AddScoped<IRepository<FeeDeductionDetails>, Repository<FeeDeductionDetails>>();

builder.Services.AddScoped<FeesBLL>();
builder.Services.AddScoped<FeeAdditionBLL>();
builder.Services.AddScoped<FeeCollectionBLL>();
builder.Services.AddScoped<FeeDeductionBLL>();
builder.Services.AddScoped<FeePayableBLL>();
builder.Services.AddScoped<FeeSettingsBLL>();
builder.Services.AddScoped<StudentLedgerBLL>();
builder.Services.AddScoped<StudentStatementBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<FeeDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("FeeDbContext"), b => b.MigrationsAssembly("Fee")));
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

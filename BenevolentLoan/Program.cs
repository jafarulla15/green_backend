using BenevolentLoan.BLL;
using BenevolentLoan.Models;
using BenevolentLoan.Repository;
using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<PaymentInstallment>, Repository<PaymentInstallment>>();

builder.Services.AddScoped<PaymentInstallmentBLL>();
// Add services to the container.
builder.Services.AddDbContext<BenevolentLoanDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("BenevolentLoanDbContext"), b => b.MigrationsAssembly("BenevolentLoan")));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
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

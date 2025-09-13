using BalanceTransfer.BLL;
using BalanceTransfer.Models;
using BalanceTransfer.Repository;
using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<BankAccount>, Repository<BankAccount>>();
builder.Services.AddScoped<IRepository<BankTransfer>, Repository<BankTransfer>>();
builder.Services.AddScoped<IRepository<MobileBankingAccount>, Repository<MobileBankingAccount>>();
builder.Services.AddScoped<IRepository<MobileBankingTransfer>, Repository<MobileBankingTransfer>>();
builder.Services.AddScoped<IRepository<InternalTransfer>, Repository<InternalTransfer>>();
builder.Services.AddScoped<IRepository<ExternalTransfer>, Repository<ExternalTransfer>>();
builder.Services.AddScoped<IRepository<ExternalPerson>, Repository<ExternalPerson>>();
builder.Services.AddScoped<IRepository<SupplierCompany>, Repository<SupplierCompany>>();

builder.Services.AddScoped<BankAccountBLL>();
builder.Services.AddScoped<BankTransferBLL>();
builder.Services.AddScoped<InternalTransferBLL>();
builder.Services.AddScoped<MobileBankingAccountBLL>();
builder.Services.AddScoped<MobileBankTransferBLL>();
builder.Services.AddScoped<ExternalTransferBLL>();
builder.Services.AddScoped<BalanceCheckerBLL>();
builder.Services.AddScoped<ExternalPersonBLL>();
builder.Services.AddScoped<SupplierCompanyBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<BalanceTransferDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("BalanceTransferDbContext"), b => b.MigrationsAssembly("BalanceTransfer")));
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
// Add services to the container.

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

using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Expense.BLL;
using Expense.Models;
using Expense.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<ExpenseHead>, Repository<ExpenseHead>>();
builder.Services.AddScoped<IRepository<ExpenseVoucher>, Repository<ExpenseVoucher>>();
builder.Services.AddScoped<IRepository<FixedExpense>, Repository<FixedExpense>>();
builder.Services.AddScoped<IRepository<FixedExpensePayable>, Repository<FixedExpensePayable>>();
builder.Services.AddScoped<IRepository<FixedExpenseSetting>, Repository<FixedExpenseSetting>>();
builder.Services.AddScoped<IRepository<FixedExpenseSetting>, Repository<FixedExpenseSetting>>();
builder.Services.AddScoped<IRepository<GeneralExpense>, Repository<GeneralExpense>>();
builder.Services.AddScoped<IRepository<StockProduct>, Repository<StockProduct>>();
builder.Services.AddScoped<IRepository<PurchaseGood>, Repository<PurchaseGood>>();
builder.Services.AddScoped<IRepository<PurchasedGoodsDetails>, Repository<PurchasedGoodsDetails>>();
builder.Services.AddScoped<IRepository<ServiceProviders>, Repository<ServiceProviders>>();

builder.Services.AddScoped<ExpenseHeadBLL>();
builder.Services.AddScoped<ExpenseVoucherBLL>();
builder.Services.AddScoped<FixedExpenseBLL>();
builder.Services.AddScoped<FixedExpensePayableBLL>();
builder.Services.AddScoped<FixedExpenseSettingBLL>();
builder.Services.AddScoped<GeneralExpenseBLL>();
builder.Services.AddScoped<PurchaseGoodsBLL>();
builder.Services.AddScoped<StockProductBLL>();
builder.Services.AddScoped<ServiceProviderBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
// Add services to the container.
builder.Services.AddDbContext<ExpenseDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("ExpenseDbContext"), b => b.MigrationsAssembly("Expense")));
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

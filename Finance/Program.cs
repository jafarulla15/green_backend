using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Finance.BLL;
using Finance.Models;
using Finance.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<InitialValue>, Repository<InitialValue>>();
builder.Services.AddScoped<IRepository<InitialValueDetails>, Repository<InitialValueDetails>>();
builder.Services.AddScoped<IRepository<InitialValueTransaction>, Repository<InitialValueTransaction>>();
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
builder.Services.AddScoped<IRepository<BankAccount>, Repository<BankAccount>>();
builder.Services.AddScoped<IRepository<BankTransfer>, Repository<BankTransfer>>();
builder.Services.AddScoped<IRepository<MobileBankingAccount>, Repository<MobileBankingAccount>>();
builder.Services.AddScoped<IRepository<MobileBankingTransfer>, Repository<MobileBankingTransfer>>();
builder.Services.AddScoped<IRepository<InternalTransfer>, Repository<InternalTransfer>>();
builder.Services.AddScoped<IRepository<ExternalTransfer>, Repository<ExternalTransfer>>();
builder.Services.AddScoped<IRepository<ExternalPerson>, Repository<ExternalPerson>>();
builder.Services.AddScoped<IRepository<SupplierCompany>, Repository<SupplierCompany>>();

builder.Services.AddScoped<InitialValueBLL>();
builder.Services.AddScoped<InitialValueTransactionBLL>();
builder.Services.AddScoped<ExpenseHeadBLL>();
builder.Services.AddScoped<ExpenseVoucherBLL>();
builder.Services.AddScoped<FixedExpenseBLL>();
builder.Services.AddScoped<FixedExpensePayableBLL>();
builder.Services.AddScoped<FixedExpenseSettingBLL>();
builder.Services.AddScoped<GeneralExpenseBLL>();
builder.Services.AddScoped<PurchaseGoodsBLL>();
builder.Services.AddScoped<StockProductBLL>();
builder.Services.AddScoped<ServiceProviderBLL>();
builder.Services.AddScoped<StudentLedgerBLL>();
builder.Services.AddScoped<BankAccountBLL>();
builder.Services.AddScoped<BankTransferBLL>();
builder.Services.AddScoped<InternalTransferBLL>();
builder.Services.AddScoped<MobileBankingAccountBLL>();
builder.Services.AddScoped<MobileBankTransferBLL>();
builder.Services.AddScoped<ExternalTransferBLL>();
builder.Services.AddScoped<BalanceCheckerBLL>();
builder.Services.AddScoped<ExternalPersonBLL>();
builder.Services.AddScoped<SupplierCompanyBLL>();
builder.Services.AddScoped<CashBookBLL>();
builder.Services.AddScoped<JournalBLL>();
builder.Services.AddScoped<PersonalLedgerBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<FinanceDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("FinanceDbContext"), b => b.MigrationsAssembly("Finance")));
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

builder.Services.AddAuthorization();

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

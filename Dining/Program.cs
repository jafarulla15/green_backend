using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Dining.BLL;
using Dining.Models;
using Dining.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<DiningBill>, Repository<DiningBill>>();
builder.Services.AddScoped<IRepository<DiningBillDetails>, Repository<DiningBillDetails>>();
builder.Services.AddScoped<IRepository<DiningBillCollection>, Repository<DiningBillCollection>>();
builder.Services.AddScoped<IRepository<DiningBoarder>, Repository<DiningBoarder>>();
//builder.Services.AddScoped<IRepository<DiningBoarderExternal>, Repository<DiningBoarderExternal>>();
builder.Services.AddScoped<IRepository<DiningExpense>, Repository<DiningExpense>>();
builder.Services.AddScoped<IRepository<DiningMeal>, Repository<DiningMeal>>();
builder.Services.AddScoped<IRepository<DiningMealAttendance>, Repository<DiningMealAttendance>>();
builder.Services.AddScoped<IRepository<DiningMealManage>, Repository<DiningMealManage>>();
builder.Services.AddScoped<IRepository<DiningStockAdjustment>, Repository<DiningStockAdjustment>>();
builder.Services.AddScoped<IRepository<DiningStockAdjustmentDetails>, Repository<DiningStockAdjustmentDetails>>();
builder.Services.AddScoped<IRepository<DiningStockManage>, Repository<DiningStockManage>>();

builder.Services.AddScoped<DiningBillBLL>();
builder.Services.AddScoped<DiningBillCollectionBLL>();
builder.Services.AddScoped<DiningBoarderBLL>();
//builder.Services.AddScoped<DiningBoarderExternalBLL>();
builder.Services.AddScoped<DiningExpenseBLL>();
builder.Services.AddScoped<DiningMealAttendanceBLL>();
builder.Services.AddScoped<DiningMealBLL>();
builder.Services.AddScoped<DiningMealManageBLL>();
builder.Services.AddScoped<DiningStockAdjustmentBLL>();
builder.Services.AddScoped<DiningStockManageBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<DiningDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("DiningDbContext"), b => b.MigrationsAssembly("Dining")));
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

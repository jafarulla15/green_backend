using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Warehouses.BLL;
using Warehouses.Models;
using Warehouses.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<Warehouse>, Repository<Warehouse>>();
builder.Services.AddScoped<IRepository<StockAdjustment>, Repository<StockAdjustment>>();
builder.Services.AddScoped<IRepository<StockAdjustmentType>, Repository<StockAdjustmentType>>();
builder.Services.AddScoped<IRepository<Stock>, Repository<Stock>>();
builder.Services.AddScoped<IRepository<WarehouseTransfer>, Repository<WarehouseTransfer>>();
builder.Services.AddScoped<IRepository<WarehouseAdjustment>, Repository<WarehouseAdjustment>>();

builder.Services.AddScoped<WarehouseBLL>();
builder.Services.AddScoped<StockAdjustmentBLL>();
builder.Services.AddScoped<StockAdjustmentTypeBLL>();
builder.Services.AddScoped<StocksBLL>();
builder.Services.AddScoped<WarehouseTransferBLL>();
builder.Services.AddScoped<WarehouseAdjustmentBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

builder.Services.AddDbContext<WarehouseDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("WarehouseDbContext"), b => b.MigrationsAssembly("Warehouses")));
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

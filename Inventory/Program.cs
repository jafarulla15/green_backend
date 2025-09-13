using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Inventory.BLL;
using Inventory.Models;
using Inventory.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<InventoryCategory>, Repository<InventoryCategory>>();
builder.Services.AddScoped<IRepository<InventoryCollection>, Repository<InventoryCollection>>();
builder.Services.AddScoped<IRepository<InventoryCustomer>, Repository<InventoryCustomer>>();
builder.Services.AddScoped<IRepository<InventoryManufacturer>, Repository<InventoryManufacturer>>();
builder.Services.AddScoped<IRepository<InventoryPayment>, Repository<InventoryPayment>>();
builder.Services.AddScoped<IRepository<InventoryPriceSetting>, Repository<InventoryPriceSetting>>();
builder.Services.AddScoped<IRepository<PriceType>, Repository<PriceType>>();
builder.Services.AddScoped<IRepository<InventoryProduct>, Repository<InventoryProduct>>();
builder.Services.AddScoped<IRepository<InventoryProductItem>, Repository<InventoryProductItem>>();
builder.Services.AddScoped<IRepository<InventoryPurchase>, Repository<InventoryPurchase>>();
builder.Services.AddScoped<IRepository<InventorySales>, Repository<InventorySales>>();
builder.Services.AddScoped<IRepository<PurchaseItem>, Repository<PurchaseItem>>();
builder.Services.AddScoped<IRepository<PurchaseReturn>, Repository<PurchaseReturn>>();
builder.Services.AddScoped<IRepository<PurchaseReturnItem>, Repository<PurchaseReturnItem>>();
builder.Services.AddScoped<IRepository<SalesItem>, Repository<SalesItem>>();
builder.Services.AddScoped<IRepository<SalesReturn>, Repository<SalesReturn>>();
builder.Services.AddScoped<IRepository<SalesReturnItem>, Repository<SalesReturnItem>>();
builder.Services.AddScoped<IRepository<Supplier>, Repository<Supplier>>();
builder.Services.AddScoped<IRepository<Unit>, Repository<Unit>>();
builder.Services.AddScoped<IRepository<UnitConversion>, Repository<UnitConversion>>();
builder.Services.AddScoped<IRepository<Vendor>, Repository<Vendor>>();
builder.Services.AddScoped<IRepository<VATCollection>, Repository<VATCollection>>();
builder.Services.AddScoped<IRepository<Warehouse>, Repository<Warehouse>>();
builder.Services.AddScoped<IRepository<StockAdjustment>, Repository<StockAdjustment>>();
builder.Services.AddScoped<IRepository<StockAdjustmentType>, Repository<StockAdjustmentType>>();
builder.Services.AddScoped<IRepository<Stock>, Repository<Stock>>();
builder.Services.AddScoped<IRepository<WarehouseTransfer>, Repository<WarehouseTransfer>>();
builder.Services.AddScoped<IRepository<WarehouseAdjustment>, Repository<WarehouseAdjustment>>();

builder.Services.AddScoped<InventoryCategoryBLL>();
builder.Services.AddScoped<InventoryCollectionBLL>();
builder.Services.AddScoped<InventoryCustomerBLL>();
builder.Services.AddScoped<InventoryCustomerLedgerBLL>();
builder.Services.AddScoped<InventoryManufacturerBLL>();
builder.Services.AddScoped<InventoryPaymentBLL>();
builder.Services.AddScoped<InventoryProductBLL>();
builder.Services.AddScoped<InventoryProductItemBLL>();
builder.Services.AddScoped<InventoryPriceSettingBLL>();
builder.Services.AddScoped<InventoryPurchasesBLL>();
builder.Services.AddScoped<InventorySalesBLL>();
builder.Services.AddScoped<PurchaseReturnBLL>();
builder.Services.AddScoped<SupplierBLL>();
builder.Services.AddScoped<SalesReturnBLL>();
builder.Services.AddScoped<SupplierLedgerBLL>();
builder.Services.AddScoped<UnitBLL>();
builder.Services.AddScoped<UnitConversionBLL>();
builder.Services.AddScoped<VendorBLL>();
builder.Services.AddScoped<WarehouseBLL>();
builder.Services.AddScoped<StockAdjustmentBLL>();
builder.Services.AddScoped<StockAdjustmentTypeBLL>();
builder.Services.AddScoped<StocksBLL>();
builder.Services.AddScoped<WarehouseTransferBLL>();
builder.Services.AddScoped<WarehouseAdjustmentBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

builder.Services.AddDbContext<InventoryDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("InventoryDbContext"), b => b.MigrationsAssembly("Inventory")));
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

using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Donation.BLL;
using Donation.Models;
using Donation.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<Donor>, Repository<Donor>>();
builder.Services.AddScoped<IRepository<DonationSetting>, Repository<DonationSetting>>();
builder.Services.AddScoped<IRepository<DonationPayable>, Repository<DonationPayable>>();
builder.Services.AddScoped<IRepository<DonationHead>, Repository<DonationHead>>();
builder.Services.AddScoped<IRepository<DonationCollection>, Repository<DonationCollection>>();
builder.Services.AddScoped<IRepository<DonationCollectionDetails>, Repository<DonationCollectionDetails>>();

builder.Services.AddScoped<DonationCollectionBLL>();
builder.Services.AddScoped<DonationHeadBLL>();
builder.Services.AddScoped<DonationPayableBLL>();
builder.Services.AddScoped<DonationSettingBLL>();
builder.Services.AddScoped<DonorBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<DonationDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("DonationDbContext"), b => b.MigrationsAssembly("Donation")));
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

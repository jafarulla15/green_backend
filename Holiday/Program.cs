using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Holiday.BLL;
using Holiday.Models;
using Holiday.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<HolidayName>, Repository<HolidayName>>();
builder.Services.AddScoped<IRepository<HolidaySetting>, Repository<HolidaySetting>>();

builder.Services.AddScoped<HolidayNameBLL>();
builder.Services.AddScoped<HolidaySettingBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
// Add services to the container.
builder.Services.AddDbContext<HolidayDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("HolidayDbContext"), b => b.MigrationsAssembly("Holiday")));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.Authority = "https://localhost:7090";
    o.Audience = "userApi";
    o.RequireHttpsMetadata = false;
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

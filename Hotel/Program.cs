using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Hotel.BLL;
using Hotel.Models;
using Hotel.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<HotelName>, Repository<HotelName>>();
builder.Services.AddScoped<IRepository<HotelFloor>, Repository<HotelFloor>>();
builder.Services.AddScoped<IRepository<HotelRoom>, Repository<HotelRoom>>();
builder.Services.AddScoped<IRepository<HotelSeat>, Repository<HotelSeat>>();
builder.Services.AddScoped<IRepository<HotelAgent>, Repository<HotelAgent>>();
builder.Services.AddScoped<IRepository<HotelReservation>, Repository<HotelReservation>>();

builder.Services.AddScoped<HotelNameBLL>();
builder.Services.AddScoped<HotelFloorBLL>();
builder.Services.AddScoped<HotelRoomBLL>();
builder.Services.AddScoped<HotelSeatBLL>();
builder.Services.AddScoped<HotelAgentBLL>();
builder.Services.AddScoped<HotelReservationBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<HotelDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("HotelDbContext"), b => b.MigrationsAssembly("Hotel")));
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

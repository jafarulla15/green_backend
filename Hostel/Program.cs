using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Hostel.BLL;
using Hostel.Models;
using Hostel.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<HostelName>, Repository<HostelName>>();
builder.Services.AddScoped<IRepository<HostelBoarder>, Repository<HostelBoarder>>();
builder.Services.AddScoped<IRepository<HostelSeatAllocationAndVacant>, Repository<HostelSeatAllocationAndVacant>>();

builder.Services.AddScoped<HostelBLL>();
builder.Services.AddScoped<HostelBoarderBLL>();
builder.Services.AddScoped<HostelSeatAllocationAndVacantBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<HostelDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("HostelDbContext"), b => b.MigrationsAssembly("Hostel")));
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

using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Initialization.BLL;
using Initialization.Models;
using Initialization.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<InitialValue>, Repository<InitialValue>>();
builder.Services.AddScoped<IRepository<InitialValueDetails>, Repository<InitialValueDetails>>();
builder.Services.AddScoped<IRepository<InitialValueTransaction>, Repository<InitialValueTransaction>>();

builder.Services.AddScoped<InitialValueBLL>();
builder.Services.AddScoped<InitialValueTransactionBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

// Add services to the container.
builder.Services.AddDbContext<InitializationDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("InitializationDbContext"), b => b.MigrationsAssembly("Initialization")));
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

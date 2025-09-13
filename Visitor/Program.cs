using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Visitor.BLL;
using Visitor.Models;
using Visitor.Repository;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<Visitors>, Repository<Visitors>>();
builder.Services.AddScoped<IRepository<VisitorAppointment>, Repository<VisitorAppointment>>();

builder.Services.AddScoped<VisitorBLL>();
builder.Services.AddScoped<VisitorAppointmentBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
// Add services to the container.
builder.Services.AddDbContext<VisitorDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("VisitorDbContext"), b => b.MigrationsAssembly("Visitor")));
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

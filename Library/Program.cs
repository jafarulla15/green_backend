using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Library.BLL;
using Library.Models;
using Library.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<BookCategory>, Repository<BookCategory>>();
builder.Services.AddScoped<IRepository<LibraryBook>, Repository<LibraryBook>>();
builder.Services.AddScoped<IRepository<LibraryBookIssue>, Repository<LibraryBookIssue>>();
builder.Services.AddScoped<IRepository<LibraryMember>, Repository<LibraryMember>>();

builder.Services.AddScoped<BookCategoryBLL>();
builder.Services.AddScoped<LibraryBookBLL>();
builder.Services.AddScoped<LibraryBookIssueBLL>();
builder.Services.AddScoped<LibraryMemberBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
// Add services to the container.
builder.Services.AddDbContext<LibraryDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("LibraryDbContext"), b => b.MigrationsAssembly("Library")));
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

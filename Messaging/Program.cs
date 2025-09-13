using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Messaging.BLL;
using Messaging.Models;
using Messaging.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<MessagePurchase>, Repository<MessagePurchase>>();
builder.Services.AddScoped<IRepository<MessageApiSetting>, Repository<MessageApiSetting>>();
builder.Services.AddScoped<IRepository<MessageHistory>, Repository<MessageHistory>>();
builder.Services.AddScoped<IRepository<MessageSetting>, Repository<MessageSetting>>();

builder.Services.AddScoped<InstantMessageBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
builder.Services.AddScoped<MessageApiSettingBLL>();
builder.Services.AddScoped<MessageHistoryBLL>();
builder.Services.AddScoped<MessagePurchaseBLL>();
builder.Services.AddScoped<MessageSettingBLL>();
builder.Services.AddScoped<SendMobileSMSBLL>();
// Add services to the container.
builder.Services.AddDbContext<MessagingDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("MessagingDbContext"), b => b.MigrationsAssembly("Messaging")));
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

using BioMetrixCore;
using BioMetrixCore.Utilities;
using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using DeviceIntegration.BLL;
using DeviceIntegration.Models;
using DeviceIntegration.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<ZkemClient, ZkemClient>();
builder.Services.AddScoped<DeviceInterectionHelper, DeviceInterectionHelper>();
builder.Services.AddScoped<IRepository<BiometricInfo>, Repository<BiometricInfo>>();
builder.Services.AddScoped<IRepository<BiometricDevice>, Repository<BiometricDevice>>();
builder.Services.AddScoped<IRepository<BiometricLog>, Repository<BiometricLog>>();
builder.Services.AddScoped<IRepository<BiometricDeviceCommunication>, Repository<BiometricDeviceCommunication>>();
builder.Services.AddScoped<IRepository<BiometricInfoDetails>, Repository<BiometricInfoDetails>>();

builder.Services.AddScoped<BiometricDeviceBLL>();
builder.Services.AddScoped<BiometricLogBLL>();
builder.Services.AddScoped<BiometricDeviceCommunicationBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
builder.Services.AddScoped<BiometricInfoBLL>();

builder.Services.AddDbContext<DeviceIntegrationDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("DeviceIntegrationDbContext"), b => b.MigrationsAssembly("DeviceIntegration")));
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
//Specific time auto event fire
//builder.Services.AddQuartz(q =>
//{
//    q.UseMicrosoftDependencyInjectionScopedJobFactory();
//    var jobKey = new JobKey("QuartzScheduer");
//    q.AddJob<QuartzScheduer>(opts => opts.WithIdentity(jobKey));
//    q.AddTrigger(opts => opts
//        .ForJob(jobKey)
//        .WithSimpleSchedule(x => x
//        .WithIntervalInMinutes(1)
//        .RepeatForever()
//        ));
//});

//builder.Services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);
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

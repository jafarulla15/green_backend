using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using HumanResource.Models;
using MassTransit;
using GreenPipes;
using CommonBLL;
using Common.Repository;
using Common.EntityModels;
using HumanResource.Repository;
using HumanResource.BLL;
using Common.MessageBroker;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<AddressFormater, AddressFormater>();
builder.Services.AddScoped<IRepository<EmployeeAcquiredLeave>, Repository<EmployeeAcquiredLeave>>();
builder.Services.AddScoped<IRepository<EmployeeAcquiredLeaveName>, Repository<EmployeeAcquiredLeaveName>>();
builder.Services.AddScoped<IRepository<EmployeeAcquiredLeaveSetting>, Repository<EmployeeAcquiredLeaveSetting>>();
builder.Services.AddScoped<IRepository<EmployeeAddress>, Repository<EmployeeAddress>>();
builder.Services.AddScoped<IRepository<EmployeeAllowanceName>, Repository<EmployeeAllowanceName>>();
builder.Services.AddScoped<IRepository<EmployeeAllowanceSetting>, Repository<EmployeeAllowanceSetting>>();
builder.Services.AddScoped<IRepository<EmployeeAllowancePayable>, Repository<EmployeeAllowancePayable>>();
builder.Services.AddScoped<IRepository<EmployeeAllowanceSettingDetails>, Repository<EmployeeAllowanceSettingDetails>>();
builder.Services.AddScoped<IRepository<EmployeeAttendance>, Repository<EmployeeAttendance>>();
builder.Services.AddScoped<IRepository<EmployeeAttendanceDetails>, Repository<EmployeeAttendanceDetails>>();
builder.Services.AddScoped<IRepository<EmployeeAttendanceTimeSchedule>, Repository<EmployeeAttendanceTimeSchedule>>();
builder.Services.AddScoped<IRepository<EmployeeAvailedLeave>, Repository<EmployeeAvailedLeave>>();
builder.Services.AddScoped<IRepository<EmployeeBasicInfo>, Repository<EmployeeBasicInfo>>();
builder.Services.AddScoped<IRepository<Employee>, Repository<Employee>>();
builder.Services.AddScoped<IRepository<EmployeeDocument>, Repository<EmployeeDocument>>();
builder.Services.AddScoped<IRepository<EmployeeEduQual>, Repository<EmployeeEduQual>>();
builder.Services.AddScoped<IRepository<EmployeeLeaveApplication>, Repository<EmployeeLeaveApplication>>();
builder.Services.AddScoped<IRepository<EmployeeLeaveApplicationSetting>, Repository<EmployeeLeaveApplicationSetting>>();
builder.Services.AddScoped<IRepository<EmployeeProvidentFund>, Repository<EmployeeProvidentFund>>();
builder.Services.AddScoped<IRepository<EmployeeProvidentFundName>, Repository<EmployeeProvidentFundName>>();
builder.Services.AddScoped<IRepository<EmployeeProvidentFundSetting>, Repository<EmployeeProvidentFundSetting>>();
builder.Services.AddScoped<IRepository<EmployeeRefPersonDetails>, Repository<EmployeeRefPersonDetails>>();
builder.Services.AddScoped<IRepository<EmployeeSalaryAllowancePayment>, Repository<EmployeeSalaryAllowancePayment>>();
builder.Services.AddScoped<IRepository<EmployeeSalarySetting>, Repository<EmployeeSalarySetting>>();
builder.Services.AddScoped<IRepository<EmployeeSalaryPayable>, Repository<EmployeeSalaryPayable>>();
builder.Services.AddScoped<IRepository<EmployeeType>, Repository<EmployeeType>>();
builder.Services.AddScoped<IRepository<Designation>, Repository<Designation>>();

builder.Services.AddScoped<EmployeeAcquiredLeaveBLL>();
builder.Services.AddScoped<EmployeeAcquiredLeaveNameBLL>();
builder.Services.AddScoped<EmployeeAcquiredLeaveSettingBLL>();
builder.Services.AddScoped<EmployeeAddressBLL>();
builder.Services.AddScoped<EmployeeAllowanceNameBLL>();
builder.Services.AddScoped<EmployeeAllowancePayableBLL>();
builder.Services.AddScoped<EmployeeAllowanceSettingBLL>();
builder.Services.AddScoped<EmployeeAttendanceBLL>();
builder.Services.AddScoped<EmployeeAttendanceTimeScheduleBLL>();
builder.Services.AddScoped<EmployeeAvailedLeaveBLL>();
builder.Services.AddScoped<EmployeeBasicInfoBLL>();
builder.Services.AddScoped<EmployeeBLL>();
builder.Services.AddScoped<EmployeeDocumentsBLL>();
builder.Services.AddScoped<EmployeeEduQualBLL>();
builder.Services.AddScoped<EmployeeLeaveApplicationBLL>();
builder.Services.AddScoped<EmployeeLeaveApplicationSettingBLL>();
builder.Services.AddScoped<EmployeeProvidentFundBLL>();
builder.Services.AddScoped<EmployeeProvidentFundNameBLL>();
builder.Services.AddScoped<EmployeeProvidentFundSettingBLL>();
builder.Services.AddScoped<EmployeeRefPersonDetailsBLL>();
builder.Services.AddScoped<EmployeeSalaryAllowancePaymentBLL>();
builder.Services.AddScoped<EmployeeSalaryAllowanceStatementBLL>();
builder.Services.AddScoped<EmployeeSalaryPayableBLL>();
builder.Services.AddScoped<EmployeeSalarySettingBLL>();
builder.Services.AddScoped<EmployeeTypeBLL>();
builder.Services.AddScoped<DesignationBLL>();
builder.Services.AddScoped<CommonOperationBLL>();

builder.Services.AddDbContext<HumanResourceDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("HumanResourceDbContext"), b => b.MigrationsAssembly("HumanResource")));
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
});
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<RabbitmqConsumer>();

    x.AddBus(provider => Bus.Factory.CreateUsingRabbitMq(cfg =>
    {
        // configure health checks for this bus instance
        cfg.UseHealthCheck(provider);

        cfg.Host("rabbitmq://localhost");

        cfg.ReceiveEndpoint("userId_queue", ep =>
        {
            ep.PrefetchCount = 16;
            ep.UseMessageRetry(r => r.Interval(2, 100));

            ep.ConfigureConsumer<RabbitmqConsumer>(provider);
        });
    }));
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

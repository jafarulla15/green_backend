using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using ServiceHelper.BLL;
using ServiceHelper.Common;
using ServiceHelper.Models;
using ServiceHelper.Repository;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddScoped<IRabbitManager, RabbitManager>();
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<AddressFormaterForHelper, AddressFormaterForHelper>();
builder.Services.AddScoped<IRepository<User>, Repository<User>>();
builder.Services.AddScoped<IRepository<UserCreateRequest>, Repository<UserCreateRequest>>();
builder.Services.AddScoped<IRepository<UserRole>, Repository<UserRole>>();
builder.Services.AddScoped<IRepository<UserRoleManage>, Repository<UserRoleManage>>();
builder.Services.AddScoped<IRepository<PasswordChangeRequest>, Repository<PasswordChangeRequest>>();
builder.Services.AddScoped<IRepository<LoginInfo>, Repository<LoginInfo>>();
builder.Services.AddScoped<IRepository<Institute>, Repository<Institute>>();
builder.Services.AddScoped<IRepository<Campus>, Repository<Campus>>();
builder.Services.AddScoped<IRepository<Designation>, Repository<Designation>>();
builder.Services.AddScoped<IRepository<EducationBoard>, Repository<EducationBoard>>();
builder.Services.AddScoped<IRepository<Country>, Repository<Country>>();
builder.Services.AddScoped<IRepository<District>, Repository<District>>();
builder.Services.AddScoped<IRepository<DistrictUpazila>, Repository<DistrictUpazila>>();
builder.Services.AddScoped<IRepository<DistrictPostOffice>, Repository<DistrictPostOffice>>();
builder.Services.AddScoped<IRepository<Profession>, Repository<Profession>>();
builder.Services.AddScoped<IRepository<NonEmployee>, Repository<NonEmployee>>();
builder.Services.AddScoped<IRepository<AcademicInstitute>, Repository<AcademicInstitute>>();
builder.Services.AddScoped<IRepository<AcademicYear>, Repository<AcademicYear>>();
builder.Services.AddScoped<IRepository<CodeGenerate>, Repository<CodeGenerate>>();
builder.Services.AddScoped<IRepository<ReportTemplate>, Repository<ReportTemplate>>();
builder.Services.AddScoped<IRepository<NonEmployee>, Repository<NonEmployee>>();
builder.Services.AddScoped<IRepository<MonthlyIncome>, Repository<MonthlyIncome>>();
builder.Services.AddScoped<IRepository<Division>, Repository<Division>>();
builder.Services.AddScoped<IRepository<RelationShip>, Repository<RelationShip>>();
builder.Services.AddScoped<IRepository<DecisionMaking>, Repository<DecisionMaking>>();
builder.Services.AddScoped<IRepository<Exceptions>, Repository<Exceptions>>();
builder.Services.AddScoped<IRepository<HolidayName>, Repository<HolidayName>>();
builder.Services.AddScoped<IRepository<HolidaySetting>, Repository<HolidaySetting>>();

builder.Services.AddScoped<AcademicInstituteBLL>();
builder.Services.AddScoped<AcademicYearBLL>();
builder.Services.AddScoped<CampusesBLL>();
builder.Services.AddScoped<CodeGenerateBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
builder.Services.AddScoped<CommonServiceBLL>();
builder.Services.AddScoped<DecisionMakingBLL>();
builder.Services.AddScoped<EducationBoardBLL>();
builder.Services.AddScoped<ExceptionLoggerBLL>();
builder.Services.AddScoped<ExceptionLoggerBLL>();
builder.Services.AddScoped<InstituteBLL>();
builder.Services.AddScoped<MonthlyIncomeBLL>();
builder.Services.AddScoped<NonEmployeeBLL>();
builder.Services.AddScoped<ReportTemplateBLL>();
builder.Services.AddScoped<ServiceHelperCommonDataListBLL>();
builder.Services.AddScoped<UserBLL>();
builder.Services.AddScoped<UserCreateRequestBLL>();
builder.Services.AddScoped<UserRoleBLL>();
builder.Services.AddScoped<UserRoleDistributionBLL>();
builder.Services.AddScoped<UserRoleManageBLL>();
builder.Services.AddScoped<HolidayNameBLL>();
builder.Services.AddScoped<HolidaySettingBLL>();
builder.Services.AddScoped<GlobalExceptionHandaler>();
// Add services to the container.
builder.Services.AddDbContext<ServiceHelperDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("ServiceHelperDbContext"), b => b.MigrationsAssembly("ServiceHelper")));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    //o.Authority = "http://identityserver.gwaybd.com";
    o.Authority = "https://localhost:7001/";
    o.Audience = "userApi";
    o.RequireHttpsMetadata = false;
    o.SaveToken = true;
});
//builder.Services.AddMassTransit(x =>
//{
//    x.AddBus(provider => Bus.Factory.CreateUsingRabbitMq(cfg =>
//    {
//        // configure health checks for this bus instance
//        // x.AddConsumer<RabbitmqConsumer>();
//        cfg.UseHealthCheck(provider);

//        cfg.Host("rabbitmq://localhost");
//        //cfg.ReceiveEndpoint("userId_queue", ep =>
//        //{
//        //    ep.PrefetchCount = 16;
//        //    ep.UseMessageRetry(r => r.Interval(2, 100));

//        //    ep.ConfigureConsumer<RabbitmqConsumer>(provider);
//        //});
//    }));
//});
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//use global exception
app.UseMiddleware<GlobalExceptionHandaler>();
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

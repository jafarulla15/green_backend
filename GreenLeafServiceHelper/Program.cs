using CommonBLL;
using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Models;
using GreenLeafServiceHelper.Repository;
using GreenLeafServiceHelperBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<Campus>, Repository<Campus>>();
builder.Services.AddScoped<IRepository<Country>, Repository<Country>>();
builder.Services.AddScoped<IRepository<Institute>, Repository<Institute>>();
builder.Services.AddScoped<IRepository<District>, Repository<District>>();
builder.Services.AddScoped<IRepository<DistrictUpazila>, Repository<DistrictUpazila>>();
builder.Services.AddScoped<CampusesBLL>();
builder.Services.AddCors();
//builder.Services.AddAuthentication("Bearer")
//    .AddIdentityServerAuthentication("Bearer", options =>
//    {
//        options.ApiName = "User";
//        options.Authority = "https://localhost:70001";
//    });
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(o =>
{
    o.Authority = "https://localhost:7001";
    o.Audience = "userApi";
    o.RequireHttpsMetadata = false;
});
//builder.Services.AddMassTransit(x =>
//{
//    x.AddConsumer<OrderConsumer>();

//    x.AddBus(provider => Bus.Factory.CreateUsingRabbitMq(cfg =>
//    {
//        // configure health checks for this bus instance
//        //cfg.UseHealthCheck(provider);

//        cfg.Host("rabbitmq://localhost");

//        cfg.ReceiveEndpoint("order-queue", ep =>
//        {
//            ep.PrefetchCount = 16;
//            ep.UseMessageRetry(r => r.Interval(2, 100));

//            ep.ConfigureConsumer<OrderConsumer>(provider);
//        });
//    }));
//});
//builder.Services.AddMassTransitHostedService();
builder.Services.AddDbContext<GreenLeafServiceHelperDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("GreenLeafServiceHelperDbContext"), b => b.MigrationsAssembly("GreenLeafServiceHelper")));
//builder.Services.AddSingleton<IConnectionProvider>(new ConnectionProvider("amqp://guest:guest@localhost:5672"));
//builder.Services.AddSingleton<ISubscriber>(x => new Subscriber(x.GetService<IConnectionProvider>(),
//    "exchange name",
//    "queue name",
//    "routing key",
//    ExchangeType.Topic));
//builder.Services.AddScoped<IPublisher>(x => new Publisher(x.GetService<IConnectionProvider>(),
//    "exchange name",
//    ExchangeType.Topic));
//builder.Services.AddAuthentication(x =>
//{
//    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//})
//             .AddJwtBearer(x =>
//             {
//                 x.SaveToken = false;
//                 x.RequireHttpsMetadata = false;

//                 x.TokenValidationParameters = new TokenValidationParameters
//                 {
//                     ValidateIssuer = false,
//                     ValidateAudience = false,
//                     ClockSkew = TimeSpan.Zero,
//                     ValidateIssuerSigningKey = true,
//                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["GreenleafServiceSetting:GreenleafServiceSequrity"].ToString()))
//                 };
//             });
//builder.Services.AddMassTransit(x =>
//{
//    x.AddBus(provider => Bus.Factory.CreateUsingRabbitMq(config =>
//    {
//        config.UseHealthCheck(provider);
//        config.Host(new Uri("rabbitmq://localhost"), h =>
//        {
//            h.Username("guest");
//            h.Password("guest");
//        });
//    }));
//});
//builder.Services.AddMassTransitHostedService();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();
app.UseCors(options => options
               .WithOrigins(app.Configuration["GreenleafServiceSetting:GreenleafServiceHost"].ToString())
               .AllowAnyMethod()
               .AllowAnyHeader());
app.UseHttpsRedirection();

//app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
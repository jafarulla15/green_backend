using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System.Text;

IConfiguration configuration = new ConfigurationBuilder()
                            .AddJsonFile("routing_configuration.json")
                            //.AddJsonFile("routing_configuration_live.json")
                            .Build();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
             .AddJwtBearer(x =>
             {
                 x.Authority = builder.Configuration["Jwt:Authority"];
                 x.Audience = builder.Configuration["Jwt:Audience"];
                 x.SaveToken = false;
                 x.RequireHttpsMetadata = false;

                 x.TokenValidationParameters = new TokenValidationParameters
                 {
                     ValidateIssuer = false,
                     ValidateAudience = false,
                     ClockSkew = TimeSpan.Zero,
                     ValidateIssuerSigningKey = true,
                     IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["GatewaySetting:Sequrity"].ToString()))
                 };
             });
builder.Services.AddCors();
builder.Services.AddOcelot(configuration);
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
app.UseCors(options => options
                           .WithOrigins(app.Configuration["GatewaySetting:Host1"].ToString(), app.Configuration["GatewaySetting:Host"].ToString())
                           .AllowAnyMethod()
                           .AllowAnyHeader());
app.UseOcelot().Wait();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();


using BoardOfDirector.BLL;
using BoardOfDirector.Models;
using BoardOfDirector.Repository;
using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<TokenExtracter, TokenExtracter>();
builder.Services.AddScoped<IRepository<SyndicateMember>, Repository<SyndicateMember>>();
//builder.Services.AddScoped<IRepository<SyndicateMemberDetails>, Repository<SyndicateMemberDetails>>();
builder.Services.AddScoped<IRepository<MemberDesignation>, Repository<MemberDesignation>>();
builder.Services.AddScoped<IRepository<SyndicateMeeting>, Repository<SyndicateMeeting>>();
builder.Services.AddScoped<IRepository<SyndicateBoardSession>, Repository<SyndicateBoardSession>>();
builder.Services.AddScoped<IRepository<SyndicateElection>, Repository<SyndicateElection>>();

builder.Services.AddScoped<MemberDesignationBLL>();
builder.Services.AddScoped<SyndicateElectionBLL>();
builder.Services.AddScoped<SyndicateMeetingBLL>();
builder.Services.AddScoped<SyndicateBoardSessionBLL>();
builder.Services.AddScoped<SyndicateMemberBLL>();
builder.Services.AddScoped<CommonOperationBLL>();
// Add services to the container.
builder.Services.AddDbContext<BoardOfDirectorDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("BoardOfDirectorDbContext"), b => b.MigrationsAssembly("BoardOfDirector")));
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

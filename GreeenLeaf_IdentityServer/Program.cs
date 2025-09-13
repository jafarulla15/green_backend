using Common.EntityModels;
using GreeenLeaf_IdentityServer.Config;
using GreeenLeaf_IdentityServer.Models;
using GreeenLeaf_IdentityServer.Repository;
using IdentityServer4.Services;
using IdentityServer4.Validation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IRepository<User>, Repository<User>>();

builder.Services.AddDbContext<UserDbContext>(options => options
            .UseSqlServer(builder.Configuration.GetConnectionString("UserDbContext"), b => b.MigrationsAssembly("ServiceHelper")));

//add identity server 4
builder.Services.AddIdentityServer()
        .AddDeveloperSigningCredential()
        .AddOperationalStore(options =>
                {
                    options.EnableTokenCleanup = true;
                    options.TokenCleanupInterval = 300; // interval in seconds
                })
        .AddInMemoryIdentityResources(Config.GetIdentityResources())
        .AddInMemoryApiResources(Config.GetApiResources())
        .AddInMemoryClients(Config.GetClients())
        .AddProfileService<ProfileService>();
builder.Services.AddTransient<IResourceOwnerPasswordValidator, ResourceOwnerPasswordValidator>();
builder.Services.AddTransient<IProfileService, ProfileService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(options => options
                           .AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader());
app.UseStaticFiles();
app.UseRouting();
app.UseIdentityServer();

app.Run();


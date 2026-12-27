using ghost_004.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// adding user secrets to configurations
// Note: appsettings.json is added by defult, no seprate add needed

//builder.Configuration.AddUserSecrets<Program>();
//builder.Configuration.AddJsonFile("gConfig.json");

// Register service   -- simple service that utilize configs. and using logging services
//builder.Services.AddTransient<AppDbContext>();

// 1. Register the DbContext with DI
// var conn = builder.Configuration.GetValue<string>("ConnectionStrings:conn-01");


string? connectionString = builder.Configuration.GetConnectionString("conn-01");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));


using IHost host = builder.Build();

var appDbContext = host.Services.GetRequiredService<AppDbContext>();



//Console.WriteLine(connectionString);
//Console.WriteLine("done!");
// Get service MessageService from DI
//var srv = host.Services.GetRequiredService<IMsgService>(); 


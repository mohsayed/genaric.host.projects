using ghost_004.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Models;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// adding user secrets to configurations
// Note: appsettings.json is added by defult, no seprate add needed
builder.Configuration.AddUserSecrets<Program>();

// var conn = builder.Configuration.GetValue<string>("ConnectionStrings:conn-01");


string? connectionString = builder.Configuration.GetConnectionString("conn-01");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));


using IHost host = builder.Build();

var appDbContext = host.Services.GetRequiredService<AppDbContext>();


Author au = new Author
{
    FirstName = "Ahmed",
    LastName = "Hassan",
};

appDbContext.Authors.Add(au);
appDbContext.SaveChanges();

var authList = appDbContext.Authors.ToList();
foreach (Author author in authList)
{
    Console.WriteLine($"Auther id {author.Id} : {author.FirstName} {author.LastName}");
    Console.WriteLine();
}



Console.WriteLine("ok done !!");






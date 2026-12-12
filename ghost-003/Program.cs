using ghost_003.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// adding user secrets to configurations
// Note: appsettings.json is added by defult, no seprate add needed
builder.Configuration.AddUserSecrets<Program>();
builder.Configuration.AddJsonFile("gConfig.json");

// Register service   -- simple service that utilize configs. and using logging services
builder.Services.AddTransient<IMsgService, MsgService>();


using IHost host = builder.Build();


// Get service MessageService from DI
var srv = host.Services.GetRequiredService<IMsgService>(); 
srv.SayHellow();

// reading from configuration appsetings.json + user secrets and print out
int interval = builder.Configuration.GetValue<int>("Monitoring:IntervalSeconds");  // from appsetting
var value1 = builder.Configuration.GetValue<string>("coco");
var value2 = builder.Configuration.GetValue<string>("pw");

// getting values that were stored in gConfigs.json and added to configuration at early lines here.
var test1 = builder.Configuration.GetValue<int>("test1");
var test2 = builder.Configuration.GetValue<string>("test2");

Console.WriteLine($"Interval: {interval} value1(coco) {value1} value(pw) {value2}");
Console.WriteLine($"test1: {test1} test2: {test2}");




Console.WriteLine("done");






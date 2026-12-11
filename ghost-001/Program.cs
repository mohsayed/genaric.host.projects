using ghost_001.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


HostApplicationBuilderSettings settings = new()
{
    Args = args,
    Configuration = new ConfigurationManager(),
    ContentRootPath = Directory.GetCurrentDirectory(),
    
};

//settings.Configuration.AddJsonFile("hostsettings.json", optional: true);
//settings.Configuration.AddEnvironmentVariables(prefix: "PREFIX_");
settings.Configuration.AddCommandLine(args);
settings.Configuration.AddUserSecrets<Program>();


//HostApplicationBuilder builder2 = Host.CreateDefaultBuilder;
HostApplicationBuilder builder = Host.CreateApplicationBuilder(settings);


// builder.Logging.AddConsole();

// Register service
builder.Services.AddTransient<IMsgService, MsgService>();
builder.Services.AddHostedService<MonitoringWorker>();

using IHost host = builder.Build();
var x = host.Services.GetService<IMsgService>();   // return null if service not registerd
var srv = host.Services.GetRequiredService<IMsgService>(); // through error if service not registerd
// srv.SayHellow();

// // Application code should start here.
// Console.WriteLine("done");

// int interval = builder.Configuration
//     .GetValue<int>("Monitoring:IntervalSeconds");

// Console.WriteLine($"Interval: {interval}");

await host.RunAsync();
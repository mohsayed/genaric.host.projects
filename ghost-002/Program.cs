using Microsoft.Extensions.Hosting;
using ghost_002.Services;
using Microsoft.Extensions.DependencyInjection;

var settings = new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory
};

HostApplicationBuilder builder = Host.CreateApplicationBuilder(settings);
builder.Services.AddHostedService<MonitoringWorker>();

using IHost host = builder.Build();


await host.RunAsync();
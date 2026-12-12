using ghost_003.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);


// Register service   -- very simple service demo
builder.Services.AddTransient<IMsgService, MsgService>();


using IHost host = builder.Build();


// GetRequierdSevic through error if service not registerd
var srv = host.Services.GetRequiredService<IMsgService>(); 
srv.SayHellow();


Console.WriteLine("done");






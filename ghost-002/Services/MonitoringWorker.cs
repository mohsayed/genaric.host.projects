using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ghost_002.Services;

public class MonitoringWorker : BackgroundService
{
    private readonly ILogger<MonitoringWorker> _logger;
    private readonly IConfiguration _confg;

    public MonitoringWorker(
        ILogger<MonitoringWorker> logger, IConfiguration configuration)
    {
        _logger = logger;
        _confg = configuration;

    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        int interval = _confg.GetValue<int>("Monitoring:IntervalSeconds");
        Console.WriteLine($"Interval from worker2: {interval}");
        
        while (!stoppingToken.IsCancellationRequested)
        {
            Console.WriteLine();
            _logger.LogInformation(
                "Monitoring application is running: {Time}",
                DateTime.Now);

            await Task.Delay(
                TimeSpan.FromSeconds(interval),
                stoppingToken);
        }
    }
}
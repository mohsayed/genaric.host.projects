using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ghost_003.Services;

public interface IMsgService
{
    void SayHellow();
}

public class MsgService : IMsgService
{
    private readonly ILogger<MsgService> _logger;
    private readonly IConfiguration _confg;


    public MsgService(ILogger<MsgService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _confg = configuration;
    }
    public void SayHellow()
    {
        int interval = _confg.GetValue<int>("Monitoring:IntervalSeconds");
        Console.WriteLine("msg-service 3   =>   Hellow there !!!");

        _logger.LogInformation("Message Service application is running: {value1} ", DateTime.Now);
        _logger.LogInformation("Interval from configuration: {value1} ... time {value2}", interval, DateTime.Now);
        _logger.LogCritical(" be carfull ");
    }
}

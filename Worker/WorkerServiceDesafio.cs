using MassTransit;

namespace Worker;

public class WorkerServiceDesafio(
    ILogger<WorkerServiceDesafio> _logger, 
    IBusControl _busControl
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
        
        await _busControl.StartAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
            }
            await Task.Delay(1000, stoppingToken);
        }
        await _busControl.StopAsync(stoppingToken);
    }
}

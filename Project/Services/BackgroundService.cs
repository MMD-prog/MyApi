using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class NotificationBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public NotificationBackgroundService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();

            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

            await emailService.SendAsync(
                "estefanmousa@gmail.com",
                "Server Status",
                "Server is running"
            );

            Console.WriteLine("Sent");

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
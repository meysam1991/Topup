using MassTransit;

namespace Topup.Api
{
    public class MassTransitHostedService : IHostedService
    {
        private readonly IBusControl _busControl;
        private readonly ILogger<MassTransitHostedService> _logger;

        public MassTransitHostedService(IBusControl busControl, ILogger<MassTransitHostedService> logger)
        {
            _busControl = busControl;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("🚀 Starting MassTransit bus...");
            await _busControl.StartAsync(cancellationToken);
            _logger.LogInformation("✅ MassTransit bus started successfully");
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("🛑 Stopping MassTransit bus...");
            await _busControl.StopAsync(cancellationToken);
            _logger.LogInformation("✅ MassTransit bus stopped");
        }
    }
}

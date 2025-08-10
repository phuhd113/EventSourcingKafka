using CQRS.Core.Consumers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Post.Query.Infrastructure.Consumers
{
    public class ConsumerHostedService : IHostedService
    {
        private readonly ILogger<ConsumerHostedService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public ConsumerHostedService(ILogger<ConsumerHostedService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Event Consumer Service running.");

            // Tạo một Task mới để chạy consumer ở chế độ nền.
            Task.Run(() =>
            {
                try
                {
                    // Sử dụng Service Provider để lấy một instance của IEventConsumer.
                    using var scope = _serviceProvider.CreateScope();
                    var eventConsumer = scope.ServiceProvider.GetRequiredService<IEventConsumer>();
                    var topic = Environment.GetEnvironmentVariable("KAFKA_TOPIC");

                    // Gọi phương thức Consume để bắt đầu lắng nghe.
                    eventConsumer.Consume(topic);
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, "Error while consuming events, service will be stopped.");
                }
            }, cancellationToken);

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Event Consumer Service Stopped.");
            return Task.CompletedTask;
        }
    }
}

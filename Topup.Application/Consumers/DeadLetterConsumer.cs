using MassTransit;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topup.Application.Consumers
{
    public class DeadLetterConsumer : IConsumer<object>
    {
        private readonly ILogger<DeadLetterConsumer> _logger;

        public DeadLetterConsumer(ILogger<DeadLetterConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<object> context)
        {
            _logger.LogError("Dead Letter - Message Type: {Type}, Message: {@Message}",
                context.Message.GetType().Name, context.Message);
            return Task.CompletedTask;
        }
    }
}

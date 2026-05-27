using FGC.IntegrationEvents;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace FCG.NotificationsFunction.Consumers;

public class UserCreatedConsumer : IConsumer<UserCreatedEvent>
{
    private readonly ILogger<UserCreatedConsumer> _logger;

    public UserCreatedConsumer(ILogger<UserCreatedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<UserCreatedEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation(
            "[Azure Function] Email de boas-vindas enviado para {Email} (UserId: {UserId})",
            evt.Email, evt.UserId);
        return Task.CompletedTask;
    }
}

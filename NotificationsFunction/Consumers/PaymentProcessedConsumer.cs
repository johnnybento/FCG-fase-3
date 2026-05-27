using FGC.IntegrationEvents;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace FCG.NotificationsFunction.Consumers;

public class PaymentProcessedConsumer : IConsumer<PaymentProcessedEvent>
{
    private readonly ILogger<PaymentProcessedConsumer> _logger;

    public PaymentProcessedConsumer(ILogger<PaymentProcessedConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<PaymentProcessedEvent> context)
    {
        var evt = context.Message;
        if (!evt.Approved)
        {
            _logger.LogWarning(
                "[Azure Function] Pagamento reprovado para UserId: {UserId}, GameId: {GameId}",
                evt.UserId, evt.GameId);
            return Task.CompletedTask;
        }

        _logger.LogInformation(
            "[Azure Function] Email de confirmacao de compra enviado para UserId: {UserId}, GameId: {GameId}",
            evt.UserId, evt.GameId);
        return Task.CompletedTask;
    }
}

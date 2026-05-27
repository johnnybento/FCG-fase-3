using FGC.IntegrationEvents;
using MassTransit;

namespace FGC.NotificationsAPI.Application.Messaging;

public sealed class PaymentProcessedConsumer : IConsumer<PaymentProcessedEvent>
{
    public Task Consume(ConsumeContext<PaymentProcessedEvent> context)
    {
        var message = context.Message;
        if (!message.Approved)
            return Task.CompletedTask;

        Console.WriteLine($"Email de confirmação de compra enviado para usuário {message.UserId}");
        return Task.CompletedTask;
    }
}

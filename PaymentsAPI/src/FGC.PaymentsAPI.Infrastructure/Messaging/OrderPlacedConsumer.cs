using FGC.PaymentsAPI.Application.Abstractions;
using FGC.IntegrationEvents;
using FGC.PaymentsAPI.Domain.Services;
using MassTransit;

namespace FGC.PaymentsAPI.Infrastructure.Messaging;

public sealed class OrderPlacedConsumer : IConsumer<OrderPlacedEvent>
{
    private readonly IPaymentProcessor _paymentProcessor;
    private readonly IIntegrationEventPublisher _publisher;

    public OrderPlacedConsumer(IPaymentProcessor paymentProcessor, IIntegrationEventPublisher publisher)
    {
        _paymentProcessor = paymentProcessor;
        _publisher = publisher;
    }

    public async Task Consume(ConsumeContext<OrderPlacedEvent> context)
    {
        var message = context.Message;
        var approved = _paymentProcessor.Evaluate(message.Price);
        await _publisher.PublishAsync(
            new PaymentProcessedEvent(message.UserId, message.GameId, approved),
            context.CancellationToken);
    }
}

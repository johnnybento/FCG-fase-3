using FGC.IntegrationEvents;
using MassTransit;
using Microsoft.Extensions.Configuration;

namespace FGC.PaymentsAPI.Infrastructure.Messaging;

public static class MassTransitConfiguration
{
    public static void ConfigureRabbitMq(
        IRabbitMqBusFactoryConfigurator cfg,
        IBusRegistrationContext context,
        IConfiguration configuration)
    {
        var host = configuration["RabbitMQ:Host"] ?? "localhost";
        var user = configuration["RabbitMQ:Username"] ?? "guest";
        var password = configuration["RabbitMQ:Password"] ?? "guest";
        var vhost = configuration["RabbitMQ:VirtualHost"] ?? "/";
        var orderPlacedQueue = configuration["RabbitMQ:OrderPlacedQueue"] ?? "order-placed-queue";
        var orderPlacedEntityName = configuration["RabbitMQ:OrderPlacedEntityName"] ?? "order-placed";
        var paymentProcessedEntityName = configuration["RabbitMQ:PaymentProcessedEntityName"] ?? "payment-processed";

        cfg.Host(host, vhost, h =>
        {
            h.Username(user);
            h.Password(password);
        });

        cfg.Message<OrderPlacedEvent>(x => x.SetEntityName(orderPlacedEntityName));
        cfg.Message<PaymentProcessedEvent>(x => x.SetEntityName(paymentProcessedEntityName));

        cfg.ReceiveEndpoint(orderPlacedQueue, e =>
        {
            e.ConfigureConsumer<OrderPlacedConsumer>(context);
        });
    }
}

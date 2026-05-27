using FGC.IntegrationEvents;
using FGC.NotificationsAPI.Application.Messaging;
using MassTransit;
using Microsoft.Extensions.Configuration;

namespace FGC.NotificationsAPI.Infrastructure.Messaging;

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
        var userCreatedQueue = configuration["RabbitMQ:UserCreatedQueue"] ?? "user-created-queue";
        var paymentProcessedQueue = configuration["RabbitMQ:PaymentProcessedQueue"] ?? "payment-processed-notifications-queue";
        var userCreatedEntityName = configuration["RabbitMQ:UserCreatedEntityName"] ?? "user-created";
        var paymentProcessedEntityName = configuration["RabbitMQ:PaymentProcessedEntityName"] ?? "payment-processed";

        cfg.Host(host, vhost, h =>
        {
            h.Username(user);
            h.Password(password);
        });

        cfg.Message<UserCreatedEvent>(x => x.SetEntityName(userCreatedEntityName));
        cfg.Message<PaymentProcessedEvent>(x => x.SetEntityName(paymentProcessedEntityName));

        cfg.ReceiveEndpoint(userCreatedQueue, e =>
        {
            e.ConfigureConsumeTopology = false;
            e.Bind(userCreatedEntityName, x =>
            {
                x.ExchangeType = "fanout";
                x.Durable = true;
            });
            e.ConfigureConsumer<UserCreatedConsumer>(context);
        });

        cfg.ReceiveEndpoint(paymentProcessedQueue, e =>
        {
            e.ConfigureConsumeTopology = false;
            e.Bind(paymentProcessedEntityName, x =>
            {
                x.ExchangeType = "fanout";
                x.Durable = true;
            });
            e.ConfigureConsumer<PaymentProcessedConsumer>(context);
        });
    }
}

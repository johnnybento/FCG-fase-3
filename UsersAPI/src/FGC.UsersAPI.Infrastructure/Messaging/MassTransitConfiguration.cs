using FGC.IntegrationEvents;
using MassTransit;
using Microsoft.Extensions.Configuration;

namespace FGC.UsersAPI.Infrastructure.Messaging;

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
        var userCreatedEntityName = configuration["RabbitMQ:UserCreatedEntityName"] ?? "user-created";

        cfg.Host(host, vhost, h =>
        {
            h.Username(user);
            h.Password(password);
        });

        cfg.Message<UserCreatedEvent>(x => x.SetEntityName(userCreatedEntityName));
    }
}

using FCG.NotificationsFunction.Consumers;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Grafana.Loki;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .UseSerilog((context, _, loggerConfig) =>
    {
        var lokiUrl = context.Configuration["Loki:Url"] ?? "http://localhost:3100";

        loggerConfig
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.GrafanaLoki(
                lokiUrl,
                labels: new[] { new LokiLabel { Key = "app", Value = "notifications-function" } });
    })
    .ConfigureServices((context, services) =>
    {
        var cfg = context.Configuration;

        services.AddMassTransit(x =>
        {
            x.AddConsumer<UserCreatedConsumer>();
            x.AddConsumer<PaymentProcessedConsumer>();

            x.UsingRabbitMq((ctx, rabbitCfg) =>
            {
                var host = cfg["RabbitMQ:Host"] ?? "localhost";
                var user = cfg["RabbitMQ:Username"] ?? "guest";
                var pass = cfg["RabbitMQ:Password"] ?? "guest";
                var vhost = cfg["RabbitMQ:VirtualHost"] ?? "/";

                rabbitCfg.Host(host, vhost, h =>
                {
                    h.Username(user);
                    h.Password(pass);
                });

                rabbitCfg.ReceiveEndpoint("user-created-queue", e =>
                {
                    e.ConfigureConsumeTopology = false;
                    e.Bind("user-created", x =>
                    {
                        x.ExchangeType = "fanout";
                        x.Durable = true;
                    });
                    e.ConfigureConsumer<UserCreatedConsumer>(ctx);
                });

                rabbitCfg.ReceiveEndpoint("payment-processed-notifications-queue", e =>
                {
                    e.ConfigureConsumeTopology = false;
                    e.Bind("payment-processed", x =>
                    {
                        x.ExchangeType = "fanout";
                        x.Durable = true;
                    });
                    e.ConfigureConsumer<PaymentProcessedConsumer>(ctx);
                });
            });
        });
    })
    .Build();

host.Run();

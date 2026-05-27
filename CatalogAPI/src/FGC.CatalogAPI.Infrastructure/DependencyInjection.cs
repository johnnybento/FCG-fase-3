using FGC.CatalogAPI.Application.Abstractions;
using FGC.CatalogAPI.Domain.Repositories;
using FGC.CatalogAPI.Infrastructure.Caching;
using FGC.CatalogAPI.Infrastructure.Messaging;
using FGC.CatalogAPI.Infrastructure.Persistence;
using FGC.CatalogAPI.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FGC.CatalogAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<CatalogDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("CatalogDatabase")));

        var redisConnection = configuration["Redis:ConnectionString"] ?? "localhost:6379";
        services.AddStackExchangeRedisCache(options =>
        {
            options.Configuration = redisConnection;
            options.InstanceName = "fcg:";
        });

        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IUserGameLibraryRepository, UserGameLibraryRepository>();
        services.AddScoped<IIntegrationEventPublisher, MassTransitEventPublisher>();
        services.AddScoped<IGameCacheService, GameCacheService>();
        services.AddScoped<IGameReviewRepository, GameReviewRepository>();

        services.AddMassTransit(x =>
        {
            x.AddConsumer<PaymentProcessedConsumer>();
            x.SetKebabCaseEndpointNameFormatter();
            x.UsingRabbitMq((context, cfg) =>
                MassTransitConfiguration.ConfigureRabbitMq(cfg, context, configuration));
        });

        return services;
    }
}

using FGC.UsersAPI.Application.Abstractions;
using FGC.UsersAPI.Domain.Repositories;
using FGC.UsersAPI.Infrastructure.Messaging;
using FGC.UsersAPI.Infrastructure.Persistence;
using FGC.UsersAPI.Infrastructure.Repositories;
using FGC.UsersAPI.Infrastructure.Services;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FGC.UsersAPI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<UsersDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("UsersDatabase")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IJwtService, JwtService>();
        services.AddScoped<IIntegrationEventPublisher, MassTransitEventPublisher>();

        services.AddMassTransit(x =>
        {
            x.SetKebabCaseEndpointNameFormatter();
            x.UsingRabbitMq((context, cfg) =>
                MassTransitConfiguration.ConfigureRabbitMq(cfg, context, configuration));
        });

        return services;
    }
}

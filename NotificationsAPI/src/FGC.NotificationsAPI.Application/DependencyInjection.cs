using FGC.NotificationsAPI.Application.Abstractions;
using FGC.NotificationsAPI.Application.Notifications;
using Microsoft.Extensions.DependencyInjection;

namespace FGC.NotificationsAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IWelcomeEmailSender, ConsoleWelcomeEmailSender>();
        return services;
    }
}

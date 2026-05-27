using FGC.PaymentsAPI.Domain.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FGC.PaymentsAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPaymentProcessor, PaymentProcessor>();
        return services;
    }
}

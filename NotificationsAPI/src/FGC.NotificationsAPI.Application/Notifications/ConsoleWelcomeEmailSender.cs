using FGC.NotificationsAPI.Application.Abstractions;

namespace FGC.NotificationsAPI.Application.Notifications;

public sealed class ConsoleWelcomeEmailSender : IWelcomeEmailSender
{
    public Task SendWelcomeEmailAsync(string email, Guid userId, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"Email de boas-vindas enviado para {email}");
        return Task.CompletedTask;
    }
}

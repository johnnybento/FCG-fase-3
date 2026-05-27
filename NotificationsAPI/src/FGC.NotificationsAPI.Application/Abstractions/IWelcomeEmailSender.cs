namespace FGC.NotificationsAPI.Application.Abstractions;

public interface IWelcomeEmailSender
{
    Task SendWelcomeEmailAsync(string email, Guid userId, CancellationToken cancellationToken = default);
}

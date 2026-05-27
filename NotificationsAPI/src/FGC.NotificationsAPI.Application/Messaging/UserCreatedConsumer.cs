using FGC.NotificationsAPI.Application.Abstractions;
using FGC.IntegrationEvents;
using MassTransit;

namespace FGC.NotificationsAPI.Application.Messaging;

public sealed class UserCreatedConsumer : IConsumer<UserCreatedEvent>
{
    private readonly IWelcomeEmailSender _welcomeEmailSender;

    public UserCreatedConsumer(IWelcomeEmailSender welcomeEmailSender)
    {
        _welcomeEmailSender = welcomeEmailSender;
    }

    public Task Consume(ConsumeContext<UserCreatedEvent> context)
    {
        var message = context.Message;
        return _welcomeEmailSender.SendWelcomeEmailAsync(message.Email, message.UserId, context.CancellationToken);
    }
}

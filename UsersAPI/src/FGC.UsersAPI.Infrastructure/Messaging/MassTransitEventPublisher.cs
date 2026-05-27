using FGC.UsersAPI.Application.Abstractions;
using FGC.IntegrationEvents;
using MassTransit;

namespace FGC.UsersAPI.Infrastructure.Messaging;

public class MassTransitEventPublisher : IIntegrationEventPublisher
{
    private const string UserCreatedUrn = "urn:message:FGC.IntegrationEvents:UserCreatedEvent";

    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitEventPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken) where T : class
    {
        var messageTypeUrn = integrationEvent switch
        {
            UserCreatedEvent => UserCreatedUrn,
            _ => MessageUrn.ForTypeString(typeof(T))
        };

        return _publishEndpoint.Publish((object)integrationEvent, context =>
        {
            context.Headers.Set(MessageHeaders.MessageType, messageTypeUrn);
            context.SupportedMessageTypes = new[] { messageTypeUrn };
        }, cancellationToken);
    }
}

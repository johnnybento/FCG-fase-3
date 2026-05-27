namespace FGC.IntegrationEvents;

public record UserCreatedEvent(Guid UserId, string Email);

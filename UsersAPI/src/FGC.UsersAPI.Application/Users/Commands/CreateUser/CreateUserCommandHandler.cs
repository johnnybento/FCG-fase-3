using FGC.UsersAPI.Application.Abstractions;
using FGC.IntegrationEvents;
using FGC.UsersAPI.Domain.Entities;
using FGC.UsersAPI.Domain.Exceptions;
using FGC.UsersAPI.Domain.Repositories;
using FGC.UsersAPI.Domain.ValueObjects;
using MediatR;

namespace FGC.UsersAPI.Application.Users.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserResponseDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IIntegrationEventPublisher _eventPublisher;

    public CreateUserCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IIntegrationEventPublisher eventPublisher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _eventPublisher = eventPublisher;
    }

    public async Task<CreateUserResponseDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await _users.EmailExistsAsync(request.Email.Trim().ToLowerInvariant()))
            throw new DomainException("Email already registered.");

        var email = Email.Create(request.Email);
        StrongPassword.EnsureValid(request.Password);
        var hash = _passwordHasher.Hash(request.Password);
        var user = User.Create(request.Name, email, hash);

        await _users.AddAsync(user);

        await _eventPublisher.PublishAsync(
            new UserCreatedEvent(user.Id, user.Email.Value),
            cancellationToken);

        return new CreateUserResponseDto(user.Id, user.Name, user.Email.Value, user.CreatedAt);
    }
}

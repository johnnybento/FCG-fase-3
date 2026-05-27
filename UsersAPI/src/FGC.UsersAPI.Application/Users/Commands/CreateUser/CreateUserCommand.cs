using MediatR;

namespace FGC.UsersAPI.Application.Users.Commands.CreateUser;

public record CreateUserCommand(string Name, string Email, string Password) : IRequest<CreateUserResponseDto>;

public record CreateUserResponseDto(Guid Id, string Name, string Email, DateTime CreatedAt);

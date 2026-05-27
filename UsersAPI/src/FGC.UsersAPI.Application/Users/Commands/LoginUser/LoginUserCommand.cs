using MediatR;

namespace FGC.UsersAPI.Application.Users.Commands.LoginUser;

public record LoginUserCommand(string Email, string Password) : IRequest<LoginUserResponseDto>;

public record LoginUserResponseDto(string Token, Guid UserId, string Email);

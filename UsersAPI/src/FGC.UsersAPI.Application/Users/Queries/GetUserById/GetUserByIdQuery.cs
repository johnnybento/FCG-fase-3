using MediatR;

namespace FGC.UsersAPI.Application.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid UserId) : IRequest<UserDto?>;

public record UserDto(Guid Id, string Name, string Email, DateTime CreatedAt);

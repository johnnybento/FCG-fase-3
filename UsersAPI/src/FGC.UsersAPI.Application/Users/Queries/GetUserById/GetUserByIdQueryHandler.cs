using FGC.UsersAPI.Domain.Repositories;
using MediatR;

namespace FGC.UsersAPI.Application.Users.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IUserRepository _users;

    public GetUserByIdQueryHandler(IUserRepository users)
    {
        _users = users;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(request.UserId);
        if (user == null)
            return null;

        return new UserDto(user.Id, user.Name, user.Email.Value, user.CreatedAt);
    }
}

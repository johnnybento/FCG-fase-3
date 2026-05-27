using FGC.UsersAPI.Application.Abstractions;
using FGC.UsersAPI.Domain.Exceptions;
using FGC.UsersAPI.Domain.Repositories;
using MediatR;

namespace FGC.UsersAPI.Application.Users.Commands.LoginUser;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginUserResponseDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginUserCommandHandler(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<LoginUserResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email);
        if (user == null)
            throw new DomainException("Invalid credentials.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new DomainException("Invalid credentials.");

        var token = _jwtService.GenerateToken(user);
        return new LoginUserResponseDto(token, user.Id, user.Email.Value);
    }
}

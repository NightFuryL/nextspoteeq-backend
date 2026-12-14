using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Services;
using NextSpoteeq.Shared.DTOs.Auth;

namespace NextSpoteeq.Server.Features.Auth.Command.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IMapper _mapper;

    public RegisterCommandHandler(
        NextSpoteeqDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        IJwtTokenService jwtTokenService,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _mapper = mapper;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var trimmedEmail = request.Email.Trim();
        var normalizedEmail = trimmedEmail.ToLowerInvariant();
        var trimmedUsername = request.Username.Trim();
        var normalizedUsername = trimmedUsername.ToLowerInvariant();

        var emailExists = await _dbContext.Users
            .AnyAsync(u => u.Email.ToLower() == normalizedEmail, cancellationToken);
        if (emailExists)
        {
            throw new InvalidOperationException($"User with email '{trimmedEmail}' already exists.");
        }

        var usernameExists = await _dbContext.Users
            .AnyAsync(u => u.Username.ToLower() == normalizedUsername, cancellationToken);
        if (usernameExists)
        {
            throw new InvalidOperationException($"User with username '{trimmedUsername}' already exists.");
        }

        var user = _mapper.Map<User>(request);
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenService.CreateToken(user);
        var userProfile = _mapper.Map<UserProfileDto>(user);

        return new AuthResponse(token, userProfile);
    }
}

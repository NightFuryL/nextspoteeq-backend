using MediatR;
using NextSpoteeq.Shared.DTOs.Auth;

namespace NextSpoteeq.Server.Features.Auth.Command.Login;

public record LoginCommand(string EmailOrUsername, string Password) : IRequest<AuthResponse>;

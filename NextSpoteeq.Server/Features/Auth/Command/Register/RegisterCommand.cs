using MediatR;
using NextSpoteeq.Shared.DTOs.Auth;

namespace NextSpoteeq.Server.Features.Auth.Command.Register;

public record RegisterCommand(string Username, string Email, string Password) : IRequest<AuthResponse>;

using MediatR;
using NextSpoteeq.Shared.DTOs.Auth;

namespace NextSpoteeq.Server.Features.Auth.Query.GetCurrentUser;

public record GetCurrentUserQuery(long UserId) : IRequest<UserProfileDto?>;

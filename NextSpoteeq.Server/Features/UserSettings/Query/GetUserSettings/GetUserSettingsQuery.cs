using MediatR;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Server.Features.UserSettings.Query.GetUserSettings;

public record GetUserSettingsQuery(long UserId) : IRequest<UserSettingsDto?>;


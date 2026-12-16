using MediatR;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;

public record UpdateUserSettingsCommand(long UserId, string Theme, int Volume) : IRequest<UserSettingsDto?>;

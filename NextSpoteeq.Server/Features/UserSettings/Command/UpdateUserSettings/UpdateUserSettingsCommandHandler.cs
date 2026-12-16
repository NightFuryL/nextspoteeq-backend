using AutoMapper;
using MediatR;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;

public class UpdateUserSettingsCommandHandler : IRequestHandler<UpdateUserSettingsCommand, UserSettingsDto?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public UpdateUserSettingsCommandHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<UserSettingsDto?> Handle(
        UpdateUserSettingsCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users.FindAsync([request.UserId], cancellationToken);

        if (user is null)
        {
            return null;
        }

        user.Theme = request.Theme.Trim().ToLowerInvariant();
        user.Volume = request.Volume;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserSettingsDto>(user);
    }
}



using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.UserSettings;

namespace NextSpoteeq.Server.Features.UserSettings.Query.GetUserSettings;

public class GetUserSettingsQueryHandler : IRequestHandler<GetUserSettingsQuery, UserSettingsDto?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetUserSettingsQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<UserSettingsDto?> Handle(
        GetUserSettingsQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(u => u.Id == request.UserId)
            .ProjectTo<UserSettingsDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}


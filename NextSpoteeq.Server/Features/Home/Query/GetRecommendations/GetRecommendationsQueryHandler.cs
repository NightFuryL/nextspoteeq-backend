using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Server.Features.Home.Query.GetRecommendations;

public class GetRecommendationsQueryHandler : IRequestHandler<GetRecommendationsQuery, List<RecommendedTrackDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetRecommendationsQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<List<RecommendedTrackDto>> Handle(GetRecommendationsQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Tracks
            .AsNoTracking()
            .OrderByDescending(t => t.LikedTracks.Count)
            .ThenByDescending(t => t.Id)
            .Take(request.Limit)
            .ProjectTo<RecommendedTrackDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

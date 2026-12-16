using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Features.Catalog.Query.GetAllTracks;

public sealed class GetAllTracksQueryHandler
    : IRequestHandler<GetAllTracksQuery, List<TrackCatalogDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetAllTracksQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<List<TrackCatalogDto>> Handle(
        GetAllTracksQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Tracks
            .AsNoTracking()
            .OrderBy(track => track.Title)
            .ThenBy(track => track.Id)
            .ProjectTo<TrackCatalogDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

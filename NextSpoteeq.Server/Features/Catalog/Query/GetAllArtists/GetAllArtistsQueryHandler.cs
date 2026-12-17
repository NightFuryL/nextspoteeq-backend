using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Features.Catalog.Query.GetAllArtists;

public sealed class GetAllArtistsQueryHandler
    : IRequestHandler<GetAllArtistsQuery, List<ArtistCatalogDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetAllArtistsQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<List<ArtistCatalogDto>> Handle(
        GetAllArtistsQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Artists
            .AsNoTracking()
            .OrderBy(artist => artist.Name)
            .ThenBy(artist => artist.Id)
            .ProjectTo<ArtistCatalogDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

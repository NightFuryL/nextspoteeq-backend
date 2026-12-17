using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Catalog;

namespace NextSpoteeq.Server.Features.Catalog.Query.GetAllAlbums;

public sealed class GetAllAlbumsQueryHandler
    : IRequestHandler<GetAllAlbumsQuery, List<AlbumCatalogDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetAllAlbumsQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<List<AlbumCatalogDto>> Handle(
        GetAllAlbumsQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Albums
            .AsNoTracking()
            .OrderBy(album => album.Title)
            .ThenBy(album => album.Id)
            .ProjectTo<AlbumCatalogDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

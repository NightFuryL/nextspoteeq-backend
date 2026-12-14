using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Server.Features.Home.Query.GetNewReleases;

public class GetNewReleasesQueryHandler : IRequestHandler<GetNewReleasesQuery, List<AlbumCardDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetNewReleasesQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<List<AlbumCardDto>> Handle(GetNewReleasesQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Albums
            .AsNoTracking()
            .OrderByDescending(a => a.ReleaseDate)
            .ThenByDescending(a => a.Id)
            .Take(request.Limit)
            .ProjectTo<AlbumCardDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

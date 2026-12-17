using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;

public class GetPodcastsQueryHandler : IRequestHandler<GetPodcastsQuery, PageResponse<PodcastDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetPodcastsQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<PageResponse<PodcastDto>> Handle(
        GetPodcastsQuery request,
        CancellationToken cancellationToken)
    {
        var query = _dbContext.Podcasts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Q))
        {
            var pattern = BuildContainsPattern(request.Q);
            query = query.Where(p =>
                EF.Functions.ILike(p.Title, pattern) ||
                EF.Functions.ILike(p.Author, pattern));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(p => p.Title)
            .ThenBy(p => p.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<PodcastDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PageResponse<PodcastDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    private static string BuildContainsPattern(string value)
    {
        var escaped = value
            .Trim()
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_");

        return $"%{escaped}%";
    }
}

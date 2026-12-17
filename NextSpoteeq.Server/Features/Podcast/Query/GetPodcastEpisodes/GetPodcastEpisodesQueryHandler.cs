using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;

public class GetPodcastEpisodesQueryHandler : IRequestHandler<GetPodcastEpisodesQuery, PageResponse<PodcastEpisodeDto>?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetPodcastEpisodesQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<PageResponse<PodcastEpisodeDto>?> Handle(
        GetPodcastEpisodesQuery request,
        CancellationToken cancellationToken)
    {
        var podcastExists = await _dbContext.Podcasts
            .AsNoTracking()
            .AnyAsync(p => p.Id == request.PodcastId, cancellationToken);

        if (!podcastExists)
        {
            return null;
        }

        var query = _dbContext.PodcastEpisodes
            .AsNoTracking()
            .Where(e => e.PodcastId == request.PodcastId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(e => e.PublishedAt)
            .ThenByDescending(e => e.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<PodcastEpisodeDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new PageResponse<PodcastEpisodeDto>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}

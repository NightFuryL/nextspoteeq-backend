using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;

public class GetEpisodeByIdQueryHandler : IRequestHandler<GetEpisodeByIdQuery, PodcastEpisodeDto?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetEpisodeByIdQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<PodcastEpisodeDto?> Handle(
        GetEpisodeByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.PodcastEpisodes
            .AsNoTracking()
            .Where(e => e.Id == request.EpisodeId)
            .ProjectTo<PodcastEpisodeDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

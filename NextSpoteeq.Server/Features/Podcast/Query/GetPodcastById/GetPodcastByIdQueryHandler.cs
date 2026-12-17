using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;

public class GetPodcastByIdQueryHandler : IRequestHandler<GetPodcastByIdQuery, PodcastDetailsDto?>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetPodcastByIdQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<PodcastDetailsDto?> Handle(
        GetPodcastByIdQuery request,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Podcasts
            .AsNoTracking()
            .Where(p => p.Id == request.PodcastId)
            .ProjectTo<PodcastDetailsDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

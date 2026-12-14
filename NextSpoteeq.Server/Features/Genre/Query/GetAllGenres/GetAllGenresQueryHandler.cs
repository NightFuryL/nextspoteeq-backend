using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.DTOs.Genre;

namespace NextSpoteeq.Server.Features.Genre.Query.GetAllGenres;

public class GetAllGenresQueryHandler : IRequestHandler<GetAllGenresQuery, List<GenreDto>>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetAllGenresQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<List<GenreDto>> Handle(GetAllGenresQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .ProjectTo<GenreDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}

using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NextSpoteeq.Data;
using NextSpoteeq.Shared.Common;
using NextSpoteeq.Shared.DTOs.Search;

namespace NextSpoteeq.Server.Features.Search.Query.SearchCatalog;

public class SearchCatalogQueryHandler : IRequestHandler<SearchCatalogQuery, SearchResponseDto>
{
    private readonly NextSpoteeqDbContext _dbContext;
    private readonly IMapper _mapper;

    public SearchCatalogQueryHandler(NextSpoteeqDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<SearchResponseDto> Handle(SearchCatalogQuery request, CancellationToken cancellationToken)
    {
        var q = request.Q?.Trim();
        var genre = request.Genre?.Trim();
        var artist = request.Artist?.Trim();

        var qPattern = string.IsNullOrWhiteSpace(q) ? null : BuildContainsPattern(q);
        var genrePattern = string.IsNullOrWhiteSpace(genre) ? null : BuildContainsPattern(genre);
        var artistPattern = string.IsNullOrWhiteSpace(artist) ? null : BuildContainsPattern(artist);

        var tracksQuery = _dbContext.Tracks.AsNoTracking();

        if (qPattern is not null)
        {
            tracksQuery = tracksQuery.Where(t =>
                EF.Functions.ILike(t.Title, qPattern) ||
                (t.Album != null && EF.Functions.ILike(t.Album.Title, qPattern)) ||
                (t.Genre != null && EF.Functions.ILike(t.Genre.Name, qPattern)) ||
                t.TrackArtists.Any(ta => EF.Functions.ILike(ta.Artist.Name, qPattern)));
        }

        if (request.GenreId.HasValue)
        {
            tracksQuery = tracksQuery.Where(t => t.GenreId == request.GenreId.Value);
        }

        if (genrePattern is not null)
        {
            tracksQuery = tracksQuery.Where(t => t.Genre != null && EF.Functions.ILike(t.Genre.Name, genrePattern));
        }

        if (request.ArtistId.HasValue)
        {
            tracksQuery = tracksQuery.Where(t => t.TrackArtists.Any(ta => ta.ArtistId == request.ArtistId.Value));
        }

        if (artistPattern is not null)
        {
            tracksQuery = tracksQuery.Where(t => t.TrackArtists.Any(ta => EF.Functions.ILike(ta.Artist.Name, artistPattern)));
        }

        var totalTracks = await tracksQuery.CountAsync(cancellationToken);

        var tracks = await tracksQuery
            .OrderBy(t => t.Title)
            .ThenBy(t => t.Id)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ProjectTo<TrackSearchDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        var artistsQuery = _dbContext.Artists.AsNoTracking();

        if (qPattern is not null)
        {
            artistsQuery = artistsQuery.Where(a => EF.Functions.ILike(a.Name, qPattern));
        }

        if (request.ArtistId.HasValue)
        {
            artistsQuery = artistsQuery.Where(a => a.Id == request.ArtistId.Value);
        }

        if (artistPattern is not null)
        {
            artistsQuery = artistsQuery.Where(a => EF.Functions.ILike(a.Name, artistPattern));
        }

        if (request.GenreId.HasValue)
        {
            artistsQuery = artistsQuery.Where(a => a.TrackArtists.Any(ta => ta.Track.GenreId == request.GenreId.Value));
        }

        if (genrePattern is not null)
        {
            artistsQuery = artistsQuery.Where(a => a.TrackArtists.Any(ta => ta.Track.Genre != null && EF.Functions.ILike(ta.Track.Genre.Name, genrePattern)));
        }

        var artists = await artistsQuery
            .OrderBy(a => a.Name)
            .ThenBy(a => a.Id)
            .Take(request.PageSize)
            .ProjectTo<ArtistSearchDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        var albumsQuery = _dbContext.Albums.AsNoTracking();

        if (qPattern is not null)
        {
            albumsQuery = albumsQuery.Where(a =>
                EF.Functions.ILike(a.Title, qPattern) ||
                EF.Functions.ILike(a.Artist.Name, qPattern));
        }

        if (request.ArtistId.HasValue)
        {
            albumsQuery = albumsQuery.Where(a => a.ArtistId == request.ArtistId.Value);
        }

        if (artistPattern is not null)
        {
            albumsQuery = albumsQuery.Where(a => EF.Functions.ILike(a.Artist.Name, artistPattern));
        }

        if (request.GenreId.HasValue)
        {
            albumsQuery = albumsQuery.Where(a => a.Tracks.Any(t => t.GenreId == request.GenreId.Value));
        }

        if (genrePattern is not null)
        {
            albumsQuery = albumsQuery.Where(a => a.Tracks.Any(t => t.Genre != null && EF.Functions.ILike(t.Genre.Name, genrePattern)));
        }

        var albums = await albumsQuery
            .OrderByDescending(a => a.ReleaseDate)
            .ThenBy(a => a.Title)
            .Take(request.PageSize)
            .ProjectTo<AlbumSearchDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return new SearchResponseDto
        {
            Tracks = new PageResponse<TrackSearchDto>
            {
                Items = tracks,
                TotalCount = totalTracks,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            },
            Artists = artists,
            Albums = albums
        };
    }

    private static string BuildContainsPattern(string value)
    {
        var escaped = value
            .Replace(@"\", @"\\")
            .Replace("%", @"\%")
            .Replace("_", @"\_");

        return $"%{escaped}%";
    }
}

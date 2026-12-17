using AutoMapper;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Server.Features.Auth.Command.Login;
using NextSpoteeq.Server.Features.Auth.Command.Register;
using NextSpoteeq.Shared.DTOs.Auth;
using NextSpoteeq.Shared.DTOs.Catalog;
using NextSpoteeq.Shared.DTOs.Genre;
using NextSpoteeq.Shared.DTOs.Home;
using NextSpoteeq.Shared.DTOs.Search;
using NextSpoteeq.Shared.DTOs.UserSettings;
using NextSpoteeq.Shared.DTOs.Podcast;

namespace NextSpoteeq.Server.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Genre, GenreDto>();

        CreateMap<Album, AlbumCardDto>()
            .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist.Name));

        CreateMap<Track, RecommendedTrackDto>()
            .ForMember(dest => dest.AlbumTitle, opt => opt.MapFrom(src => src.Album != null ? src.Album.Title : null))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.Album != null ? src.Album.CoverUrl : null))
            .ForMember(dest => dest.GenreName, opt => opt.MapFrom(src => src.Genre != null ? src.Genre.Name : null))
            .ForMember(dest => dest.ArtistNames, opt => opt.MapFrom(src => src.TrackArtists.Select(ta => ta.Artist.Name).ToList()))
            .ForMember(dest => dest.LikesCount, opt => opt.MapFrom(src => src.LikedTracks.Count));

        CreateMap<RegisterRequest, RegisterCommand>();

        CreateMap<LoginRequest, LoginCommand>();

        CreateMap<RegisterCommand, User>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username.Trim()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Trim().ToLowerInvariant()))
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
            .ForMember(dest => dest.Theme, opt => opt.MapFrom(_ => "dark"))
            .ForMember(dest => dest.Volume, opt => opt.MapFrom(_ => 75))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTimeOffset.UtcNow))
            .ForMember(dest => dest.Playlists, opt => opt.Ignore())
            .ForMember(dest => dest.LikedTracks, opt => opt.Ignore());

        CreateMap<User, UserProfileDto>();

        CreateMap<User, UserSettingsDto>()
            .ForMember(dest => dest.Theme, opt => opt.MapFrom(src => src.Theme))
            .ForMember(dest => dest.Volume, opt => opt.MapFrom(src => src.Volume));

        CreateMap<Track, TrackSearchDto>()
            .ForMember(dest => dest.AlbumTitle, opt => opt.MapFrom(src => src.Album != null ? src.Album.Title : null))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.Album != null ? src.Album.CoverUrl : null))
            .ForMember(dest => dest.GenreName, opt => opt.MapFrom(src => src.Genre != null ? src.Genre.Name : null))
            .ForMember(dest => dest.ArtistNames, opt => opt.MapFrom(src => src.TrackArtists.Select(ta => ta.Artist.Name).ToList()));

        CreateMap<TrackArtist, TrackArtistCatalogDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ArtistId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Artist.Name));

        CreateMap<Track, TrackCatalogDto>()
            .ForMember(dest => dest.AlbumTitle, opt => opt.MapFrom(src => src.Album != null ? src.Album.Title : null))
            .ForMember(dest => dest.CoverUrl, opt => opt.MapFrom(src => src.Album != null ? src.Album.CoverUrl : null))
            .ForMember(
                dest => dest.Artists,
                opt => opt.MapFrom(src => src.TrackArtists
                    .OrderBy(trackArtist => trackArtist.Artist.Name)
                    .ThenBy(trackArtist => trackArtist.ArtistId)));

        CreateMap<Album, AlbumCatalogDto>()
            .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist.Name));

        CreateMap<Artist, ArtistCatalogDto>();

        CreateMap<Artist, ArtistSearchDto>();

        CreateMap<Album, AlbumSearchDto>()
            .ForMember(dest => dest.ArtistName, opt => opt.MapFrom(src => src.Artist.Name));

        CreateMap<Podcast, PodcastDto>()
            .ForMember(dest => dest.EpisodesCount, opt => opt.MapFrom(src => src.Episodes.Count));

        CreateMap<PodcastEpisode, PodcastEpisodeDto>();

        CreateMap<Podcast, PodcastDetailsDto>()
            .ForMember(
                dest => dest.Episodes,
                opt => opt.MapFrom(src => src.Episodes
                    .OrderByDescending(e => e.PublishedAt)
                    .ThenByDescending(e => e.Id)));
    }
}

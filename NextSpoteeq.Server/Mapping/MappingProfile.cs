using AutoMapper;
using NextSpoteeq.Data.Entities;
using NextSpoteeq.Shared.DTOs.Genre;
using NextSpoteeq.Shared.DTOs.Home;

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
    }
}

using MediatR;
using NextSpoteeq.Shared.DTOs.Home;

namespace NextSpoteeq.Server.Features.Home.Query.GetRecommendations;

public record GetRecommendationsQuery(int Limit = 10) : IRequest<List<RecommendedTrackDto>>;

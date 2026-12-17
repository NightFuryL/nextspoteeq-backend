using FluentValidation;
using NextSpoteeq.Shared.Common;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;

public class GetPodcastEpisodesQueryValidator : AbstractValidator<GetPodcastEpisodesQuery>
{
    public GetPodcastEpisodesQueryValidator()
    {
        RuleFor(x => x.PodcastId)
            .GreaterThan(0)
            .WithMessage("Podcast ID must be greater than 0.");

        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("PageNumber must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PaginationQuery.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {PaginationQuery.MaxPageSize}.");
    }
}

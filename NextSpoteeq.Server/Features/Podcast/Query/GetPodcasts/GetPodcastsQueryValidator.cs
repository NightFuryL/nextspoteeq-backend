using FluentValidation;
using NextSpoteeq.Shared.Common;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;

public class GetPodcastsQueryValidator : AbstractValidator<GetPodcastsQuery>
{
    public GetPodcastsQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("PageNumber must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PaginationQuery.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {PaginationQuery.MaxPageSize}.");

        RuleFor(x => x.Q)
            .MaximumLength(100)
            .WithMessage("Search query must not exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Q));
    }
}

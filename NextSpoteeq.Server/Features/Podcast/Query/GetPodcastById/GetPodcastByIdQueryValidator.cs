using FluentValidation;

namespace NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;

public class GetPodcastByIdQueryValidator : AbstractValidator<GetPodcastByIdQuery>
{
    public GetPodcastByIdQueryValidator()
    {
        RuleFor(x => x.PodcastId)
            .GreaterThan(0)
            .WithMessage("Podcast ID must be greater than 0.");
    }
}

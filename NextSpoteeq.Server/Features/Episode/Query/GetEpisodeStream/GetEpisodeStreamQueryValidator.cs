using FluentValidation;

namespace NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;

public class GetEpisodeStreamQueryValidator : AbstractValidator<GetEpisodeStreamQuery>
{
    public GetEpisodeStreamQueryValidator()
    {
        RuleFor(x => x.EpisodeId)
            .GreaterThan(0)
            .WithMessage("Episode ID must be greater than 0.");
    }
}

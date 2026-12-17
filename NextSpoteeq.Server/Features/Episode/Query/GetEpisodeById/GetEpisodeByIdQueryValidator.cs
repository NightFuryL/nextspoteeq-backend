using FluentValidation;

namespace NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;

public class GetEpisodeByIdQueryValidator : AbstractValidator<GetEpisodeByIdQuery>
{
    public GetEpisodeByIdQueryValidator()
    {
        RuleFor(x => x.EpisodeId)
            .GreaterThan(0)
            .WithMessage("Episode ID must be greater than 0.");
    }
}

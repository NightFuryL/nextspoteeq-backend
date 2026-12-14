using FluentValidation;

namespace NextSpoteeq.Server.Features.Home.Query.GetNewReleases;

public class GetNewReleasesQueryValidator : AbstractValidator<GetNewReleasesQuery>
{
    public GetNewReleasesQueryValidator()
    {
        RuleFor(x => x.Limit)
            .InclusiveBetween(1, 50)
            .WithMessage("Limit must be between 1 and 50");
    }
}

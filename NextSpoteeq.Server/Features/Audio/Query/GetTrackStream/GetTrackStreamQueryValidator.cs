using FluentValidation;

namespace NextSpoteeq.Server.Features.Audio.Query.GetTrackStream;

public sealed class GetTrackStreamQueryValidator : AbstractValidator<GetTrackStreamQuery>
{
    public GetTrackStreamQueryValidator()
    {
        RuleFor(x => x.TrackId)
            .GreaterThan(0)
            .WithMessage("Track ID must be greater than 0.");
    }
}

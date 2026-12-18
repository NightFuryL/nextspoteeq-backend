using FluentValidation;

namespace NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;

public sealed class AddTrackToFavoritesCommandValidator
    : AbstractValidator<AddTrackToFavoritesCommand>
{
    public AddTrackToFavoritesCommandValidator()
    {
        RuleFor(command => command.UserId)
            .GreaterThan(0).WithMessage("UserId must be greater than 0.");

        RuleFor(command => command.TrackId)
            .GreaterThan(0).WithMessage("TrackId must be greater than 0.");
    }
}

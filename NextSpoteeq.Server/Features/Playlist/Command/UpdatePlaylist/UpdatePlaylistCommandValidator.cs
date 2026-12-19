using FluentValidation;

namespace NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;

public sealed class UpdatePlaylistCommandValidator
    : AbstractValidator<UpdatePlaylistCommand>
{
    public UpdatePlaylistCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("Playlist Id must be greater than 0.");

        RuleFor(command => command.UserId)
            .GreaterThan(0).WithMessage("UserId must be greater than 0.");

        RuleFor(command => command.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.")
            .Must(title => !string.IsNullOrWhiteSpace(title))
            .WithMessage("Title must not contain only whitespace.");
    }
}

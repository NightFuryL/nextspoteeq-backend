using FluentValidation;

namespace NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;

public sealed class CreatePlaylistCommandValidator
    : AbstractValidator<CreatePlaylistCommand>
{
    public CreatePlaylistCommandValidator()
    {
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

using FluentValidation;

namespace NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;

public sealed class DeletePlaylistCommandValidator
    : AbstractValidator<DeletePlaylistCommand>
{
    public DeletePlaylistCommandValidator()
    {
        RuleFor(command => command.Id)
            .GreaterThan(0).WithMessage("Playlist Id must be greater than 0.");

        RuleFor(command => command.UserId)
            .GreaterThan(0).WithMessage("UserId must be greater than 0.");
    }
}

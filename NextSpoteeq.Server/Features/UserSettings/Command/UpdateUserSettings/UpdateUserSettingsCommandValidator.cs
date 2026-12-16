using FluentValidation;

namespace NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;

public class UpdateUserSettingsCommandValidator : AbstractValidator<UpdateUserSettingsCommand>
{
    private static readonly string[] AllowedThemes = ["dark", "light"];

    public UpdateUserSettingsCommandValidator()
    {
        RuleFor(x => x.UserId)
            .GreaterThan(0).WithMessage("UserId must be greater than 0");

        RuleFor(x => x.Theme)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Theme is required")
            .Must(theme => AllowedThemes.Contains(theme.Trim().ToLowerInvariant()))
            .WithMessage("Theme must be either 'dark' or 'light'");

        RuleFor(x => x.Volume)
            .InclusiveBetween(0, 100).WithMessage("Volume must be between 0 and 100");
    }
}


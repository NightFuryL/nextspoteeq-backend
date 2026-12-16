using NextSpoteeq.Server.Features.UserSettings.Command.UpdateUserSettings;

namespace NextSpoteeq.Tests.Unit;

public class UserSettingsValidatorTests
{
    private readonly UpdateUserSettingsCommandValidator _validator;

    public UserSettingsValidatorTests()
    {
        _validator = new UpdateUserSettingsCommandValidator();
    }

    #region UpdateUserSettingsCommandValidator

    [Fact]
    public void Validator_WhenCommandIsValid_PassesValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(1, "dark", 75);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_WhenThemeIsUppercaseLight_PassesValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(1, "Light", 0);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validator_WhenThemeIsInvalid_FailsValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(1, "solarized", 75);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateUserSettingsCommand.Theme));
    }

    [Fact]
    public void Validator_WhenThemeIsEmpty_FailsValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(1, "", 75);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateUserSettingsCommand.Theme));
    }

    [Fact]
    public void Validator_WhenVolumeIsBelowZero_FailsValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(1, "dark", -1);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateUserSettingsCommand.Volume));
    }

    [Fact]
    public void Validator_WhenVolumeIsAboveHundred_FailsValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(1, "dark", 101);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateUserSettingsCommand.Volume));
    }

    [Fact]
    public void Validator_WhenUserIdIsZeroOrNegative_FailsValidation()
    {
        // Arrange
        var command = new UpdateUserSettingsCommand(0, "dark", 75);

        // Act
        var result = _validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateUserSettingsCommand.UserId));
    }

    #endregion
}

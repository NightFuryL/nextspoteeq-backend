using NextSpoteeq.Server.Features.Auth.Command.Login;
using NextSpoteeq.Server.Features.Auth.Command.Register;

namespace NextSpoteeq.Tests.Unit;

public class AuthValidatorTests
{
    private readonly RegisterCommandValidator _registerValidator;
    private readonly LoginCommandValidator _loginValidator;

    public AuthValidatorTests()
    {
        _registerValidator = new RegisterCommandValidator();
        _loginValidator = new LoginCommandValidator();
    }

    #region RegisterCommandValidator

    [Fact]
    public void RegisterValidator_WhenCommandIsValid_PassesValidation()
    {
        // Arrange
        var command = new RegisterCommand("lev_dev", "lev@nextspoteeq.dev", "Pass123");

        // Act
        var result = _registerValidator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void RegisterValidator_WhenPasswordWeak_FailsValidation()
    {
        // Arrange
        var command = new RegisterCommand("lev_dev", "lev@nextspoteeq.dev", "weak");

        // Act
        var result = _registerValidator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Password));
    }

    [Fact]
    public void RegisterValidator_WhenUsernameContainsAtSymbol_FailsValidation()
    {
        // Arrange
        var command = new RegisterCommand("lev@bad", "lev@nextspoteeq.dev", "Pass123");

        // Act
        var result = _registerValidator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Username));
    }

    [Fact]
    public void RegisterValidator_WhenEmailInvalid_FailsValidation()
    {
        // Arrange
        var command = new RegisterCommand("lev_dev", "not-an-email", "Pass123");

        // Act
        var result = _registerValidator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(RegisterCommand.Email));
    }

    #endregion

    #region LoginCommandValidator

    [Fact]
    public void LoginValidator_WhenCommandIsValid_PassesValidation()
    {
        // Arrange
        var command = new LoginCommand("lev_dev", "Pass123");

        // Act
        var result = _loginValidator.Validate(command);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void LoginValidator_WhenFieldsEmpty_FailsValidation()
    {
        // Arrange
        var command = new LoginCommand("", "");

        // Act
        var result = _loginValidator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginCommand.EmailOrUsername));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(LoginCommand.Password));
    }

    #endregion
}

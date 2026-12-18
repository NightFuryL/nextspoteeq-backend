using NextSpoteeq.Server.Features.Favorites.Command.AddTrackToFavorites;

namespace NextSpoteeq.Tests.Unit;

public sealed class FavoriteTrackValidatorTests
{
    [Fact]
    public void ValidIds_PassValidation()
    {
        var validator = new AddTrackToFavoritesCommandValidator();
        var result = validator.Validate(
            new AddTrackToFavoritesCommand(42, 100));

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(42, 0)]
    [InlineData(-1, 100)]
    [InlineData(42, -1)]
    public void InvalidIds_FailValidation(long userId, long trackId)
    {
        var validator = new AddTrackToFavoritesCommandValidator();
        var result = validator.Validate(
            new AddTrackToFavoritesCommand(userId, trackId));

        Assert.False(result.IsValid);
    }
}

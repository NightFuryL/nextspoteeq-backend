using NextSpoteeq.Server.Features.Playlist.Command.CreatePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.DeletePlaylist;
using NextSpoteeq.Server.Features.Playlist.Command.UpdatePlaylist;

namespace NextSpoteeq.Tests.Unit;

public sealed class PlaylistCommandValidatorTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void CreateTitle_WhenInvalid_Fails(string? title)
    {
        var validator = new CreatePlaylistCommandValidator();
        var result = validator.Validate(
            new CreatePlaylistCommand(42, title!, false));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void CreateTitle_WhenExactly100Characters_Passes()
    {
        var validator = new CreatePlaylistCommandValidator();
        var result = validator.Validate(
            new CreatePlaylistCommand(42, new string('a', 100), false));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateTitle_When101Characters_Fails()
    {
        var validator = new CreatePlaylistCommandValidator();
        var result = validator.Validate(
            new CreatePlaylistCommand(42, new string('a', 101), false));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("   ", false)]
    [InlineData(null, true)]
    public void UpdateTitle_WhenInvalid_Fails(string? title, bool isPublic)
    {
        var validator = new UpdatePlaylistCommandValidator();
        var result = validator.Validate(
            new UpdatePlaylistCommand(5, 42, title!, isPublic));

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(0, 42)]
    [InlineData(-1, 42)]
    [InlineData(5, 0)]
    [InlineData(5, -1)]
    public void Delete_WhenIdsInvalid_Fails(long playlistId, long userId)
    {
        var validator = new DeletePlaylistCommandValidator();
        var result = validator.Validate(
            new DeletePlaylistCommand(playlistId, userId));

        Assert.False(result.IsValid);
    }
}

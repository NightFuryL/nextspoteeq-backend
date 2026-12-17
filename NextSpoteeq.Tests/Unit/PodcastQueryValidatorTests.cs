using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeById;
using NextSpoteeq.Server.Features.Episode.Query.GetEpisodeStream;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastById;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcastEpisodes;
using NextSpoteeq.Server.Features.Podcast.Query.GetPodcasts;

namespace NextSpoteeq.Tests.Unit;

public class PodcastQueryValidatorTests
{
    #region GetPodcastsQueryValidator

    [Fact]
    public void GetPodcastsValidator_WhenValid_PassesValidation()
    {
        // Arrange
        var validator = new GetPodcastsQueryValidator();

        // Act
        var result = validator.Validate(new GetPodcastsQuery("music", 1, 20));

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void GetPodcastsValidator_WhenPageNumberIsZero_FailsValidation()
    {
        // Arrange
        var validator = new GetPodcastsQueryValidator();

        // Act
        var result = validator.Validate(new GetPodcastsQuery(null, 0, 20));

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetPodcastsQuery.PageNumber));
    }

    [Fact]
    public void GetPodcastsValidator_WhenPageSizeExceedsMax_FailsValidation()
    {
        // Arrange
        var validator = new GetPodcastsQueryValidator();

        // Act
        var result = validator.Validate(new GetPodcastsQuery(null, 1, 100));

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetPodcastsQuery.PageSize));
    }

    [Fact]
    public void GetPodcastsValidator_WhenQueryIsTooLong_FailsValidation()
    {
        // Arrange
        var validator = new GetPodcastsQueryValidator();

        // Act
        var result = validator.Validate(new GetPodcastsQuery(new string('a', 101), 1, 20));

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetPodcastsQuery.Q));
    }

    #endregion

    #region GetPodcastByIdQueryValidator

    [Fact]
    public void GetPodcastByIdValidator_WhenIdIsZeroOrNegative_FailsValidation()
    {
        // Arrange
        var validator = new GetPodcastByIdQueryValidator();

        // Act
        var zeroResult = validator.Validate(new GetPodcastByIdQuery(0));
        var negativeResult = validator.Validate(new GetPodcastByIdQuery(-1));

        // Assert
        Assert.False(zeroResult.IsValid);
        Assert.False(negativeResult.IsValid);
    }

    #endregion

    #region GetPodcastEpisodesQueryValidator

    [Fact]
    public void GetPodcastEpisodesValidator_WhenParametersInvalid_FailsValidation()
    {
        // Arrange
        var validator = new GetPodcastEpisodesQueryValidator();

        // Act
        var result = validator.Validate(new GetPodcastEpisodesQuery(0, 0, 51));

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetPodcastEpisodesQuery.PodcastId));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetPodcastEpisodesQuery.PageNumber));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(GetPodcastEpisodesQuery.PageSize));
    }

    #endregion

    #region EpisodeValidators

    [Fact]
    public void GetEpisodeByIdValidator_WhenIdIsInvalid_FailsValidation()
    {
        // Arrange
        var validator = new GetEpisodeByIdQueryValidator();

        // Act
        var result = validator.Validate(new GetEpisodeByIdQuery(0));

        // Assert
        Assert.False(result.IsValid);
    }

    [Fact]
    public void GetEpisodeStreamValidator_WhenIdIsInvalid_FailsValidation()
    {
        // Arrange
        var validator = new GetEpisodeStreamQueryValidator();

        // Act
        var result = validator.Validate(new GetEpisodeStreamQuery(-3));

        // Assert
        Assert.False(result.IsValid);
    }

    #endregion
}

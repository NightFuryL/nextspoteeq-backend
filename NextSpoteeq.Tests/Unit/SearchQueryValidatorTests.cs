using NextSpoteeq.Server.Features.Search.Query.SearchCatalog;

namespace NextSpoteeq.Tests.Unit;

public class SearchQueryValidatorTests
{
    private readonly SearchCatalogQueryValidator _validator;

    public SearchQueryValidatorTests()
    {
        _validator = new SearchCatalogQueryValidator();
    }

    #region Validation

    [Fact]
    public void Validate_WhenQueryIsValid_Succeeds()
    {
        // Arrange
        var query = new SearchCatalogQuery("rock", "Rock", 1, "Queen", 10, 1, 20);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WhenPageNumberIsLessThanOne_Fails()
    {
        // Arrange
        var query = new SearchCatalogQuery("rock", null, null, null, null, 0, 20);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SearchCatalogQuery.PageNumber));
    }

    [Fact]
    public void Validate_WhenPageSizeExceedsMaximum_Fails()
    {
        // Arrange
        var query = new SearchCatalogQuery("rock", null, null, null, null, 1, 51);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SearchCatalogQuery.PageSize));
    }

    [Fact]
    public void Validate_WhenPageSizeIsZero_Fails()
    {
        // Arrange
        var query = new SearchCatalogQuery(null, null, null, null, null, 1, 0);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SearchCatalogQuery.PageSize));
    }

    [Fact]
    public void Validate_WhenGenreIdIsNotPositive_Fails()
    {
        // Arrange
        var query = new SearchCatalogQuery(null, null, 0, null, null, 1, 20);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SearchCatalogQuery.GenreId));
    }

    [Fact]
    public void Validate_WhenArtistIdIsNotPositive_Fails()
    {
        // Arrange
        var query = new SearchCatalogQuery(null, null, null, null, -5, 1, 20);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SearchCatalogQuery.ArtistId));
    }

    [Fact]
    public void Validate_WhenSearchQueryTooLong_Fails()
    {
        // Arrange
        var query = new SearchCatalogQuery(new string('a', 201), null, null, null, null, 1, 20);

        // Act
        var result = _validator.Validate(query);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(SearchCatalogQuery.Q));
    }

    #endregion
}

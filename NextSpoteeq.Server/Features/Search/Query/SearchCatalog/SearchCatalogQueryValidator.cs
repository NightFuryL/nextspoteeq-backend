using FluentValidation;
using NextSpoteeq.Shared.Common;

namespace NextSpoteeq.Server.Features.Search.Query.SearchCatalog;

public class SearchCatalogQueryValidator : AbstractValidator<SearchCatalogQuery>
{
    public SearchCatalogQueryValidator()
    {
        RuleFor(x => x.PageNumber)
            .GreaterThanOrEqualTo(1)
            .WithMessage("PageNumber must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, PaginationQuery.MaxPageSize)
            .WithMessage($"PageSize must be between 1 and {PaginationQuery.MaxPageSize}.");

        RuleFor(x => x.GenreId)
            .GreaterThan(0)
            .When(x => x.GenreId.HasValue)
            .WithMessage("GenreId must be greater than 0.");

        RuleFor(x => x.ArtistId)
            .GreaterThan(0)
            .When(x => x.ArtistId.HasValue)
            .WithMessage("ArtistId must be greater than 0.");

        RuleFor(x => x.Q)
            .MaximumLength(200)
            .When(x => x.Q is not null)
            .WithMessage("Search query must not exceed 200 characters.");

        RuleFor(x => x.Genre)
            .MaximumLength(100)
            .When(x => x.Genre is not null)
            .WithMessage("Genre filter must not exceed 100 characters.");

        RuleFor(x => x.Artist)
            .MaximumLength(200)
            .When(x => x.Artist is not null)
            .WithMessage("Artist filter must not exceed 200 characters.");
    }
}

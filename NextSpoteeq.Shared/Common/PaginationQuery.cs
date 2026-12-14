namespace NextSpoteeq.Shared.Common;

public class PaginationQuery
{
    public const int MaxPageSize = 50;

    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = 20;
}

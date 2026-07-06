namespace CombinationGenerator.Api.Contracts.Responses;

public class PagedCombinationsResponse
{
    public required IReadOnlyList<CombinationItemDto> Items { get; set; }
    public required string Page { get; set; }
    public int PageSize { get; set; }
    public required string TotalPages { get; set; }
    public bool HasNextPage { get; set; }
    public bool HasPreviousPage { get; set; }
    public required string StartIndex { get; set; }
    public required string EndIndex { get; set; }
}

namespace CombinationGenerator.Api.Contracts.Responses;

public class CombinationResponse
{
    public required string Index { get; set; }
    public required int[] Values { get; set; }
    public required string TotalCount { get; set; }
    public bool HasNext { get; set; }
}

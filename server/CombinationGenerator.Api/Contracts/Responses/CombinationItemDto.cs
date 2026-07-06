namespace CombinationGenerator.Api.Contracts.Responses;

public class CombinationItemDto
{
    public required string Index { get; set; }
    public required int[] Values { get; set; }
}

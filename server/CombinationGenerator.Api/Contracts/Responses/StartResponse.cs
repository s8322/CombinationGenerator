namespace CombinationGenerator.Api.Contracts.Responses;

public class StartResponse
{
    public required string SessionId { get; set; }
    public required string TotalCount { get; set; }
}

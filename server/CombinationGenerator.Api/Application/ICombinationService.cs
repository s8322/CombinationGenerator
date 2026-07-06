using CombinationGenerator.Api.Contracts.Requests;
using CombinationGenerator.Api.Contracts.Responses;

namespace CombinationGenerator.Api.Application;

public interface ICombinationService
{
    Task<StartResponse> StartAsync(StartRequest request, CancellationToken cancellationToken = default);
    Task<CombinationResponse> GetNextAsync(string sessionId, CancellationToken cancellationToken = default);
    Task<PagedCombinationsResponse> GetAllAsync(string sessionId, string page, int pageSize, CancellationToken cancellationToken = default);
    Task ResetAsync(string sessionId, CancellationToken cancellationToken = default);
    Task<CombinationResponse> ReturnFromAllAsync(string sessionId, ReturnFromAllRequest request, CancellationToken cancellationToken = default);
}

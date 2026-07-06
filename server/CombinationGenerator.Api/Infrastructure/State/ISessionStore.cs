using CombinationGenerator.Api.Domain.Models;

namespace CombinationGenerator.Api.Infrastructure.State;

public interface ISessionStore
{
    Task<SessionState?> GetAsync(string sessionId, CancellationToken cancellationToken = default);
    Task UpsertAsync(SessionState state, CancellationToken cancellationToken = default);
    Task DeleteAsync(string sessionId, CancellationToken cancellationToken = default);
}

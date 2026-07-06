using System.Collections.Concurrent;
using CombinationGenerator.Api.Domain.Models;

namespace CombinationGenerator.Api.Infrastructure.State;

public class InMemorySessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<string, SessionState> _sessions = new();

    public Task<SessionState?> GetAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        _sessions.TryGetValue(sessionId, out var state);
        return Task.FromResult(state);
    }

    public Task UpsertAsync(SessionState state, CancellationToken cancellationToken = default)
    {
        _sessions[state.SessionId] = state;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        _sessions.TryRemove(sessionId, out _);
        return Task.CompletedTask;
    }
}

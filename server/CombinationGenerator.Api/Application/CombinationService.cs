using System.Collections.Concurrent;
using System.Numerics;
using CombinationGenerator.Api.Application.Exceptions;
using CombinationGenerator.Api.Contracts.Requests;
using CombinationGenerator.Api.Contracts.Responses;
using CombinationGenerator.Api.Domain.Algorithms;
using CombinationGenerator.Api.Domain.Models;
using CombinationGenerator.Api.Infrastructure.State;

namespace CombinationGenerator.Api.Application;

public class CombinationService : ICombinationService
{
    private readonly ISessionStore _sessionStore;
    private readonly IPermutationCalculator _permutationCalculator;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _sessionLocks = new();

    public CombinationService(ISessionStore sessionStore, IPermutationCalculator permutationCalculator)
    {
        _sessionStore = sessionStore;
        _permutationCalculator = permutationCalculator;
    }

    public async Task<StartResponse> StartAsync(StartRequest request, CancellationToken cancellationToken = default)
    {
        FactorialCalculator.ValidateN(request.N);

        var sessionId = Guid.NewGuid().ToString();
        var totalCount = _permutationCalculator.GetTotalCount(request.N);

        var state = new SessionState
        {
            SessionId = sessionId,
            N = request.N,
            CurrentIndex = BigInteger.Zero,
            TotalCount = totalCount
        };

        await _sessionStore.UpsertAsync(state, cancellationToken);

        return new StartResponse
        {
            SessionId = sessionId,
            TotalCount = totalCount.ToString()
        };
    }

    public async Task<CombinationResponse> GetNextAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        return await WithSessionLockAsync(sessionId, async () =>
        {
            var state = await RequireSessionAsync(sessionId, cancellationToken);

            if (state.CurrentIndex == state.TotalCount)
            {
                throw new NoMoreCombinationsException();
            }

            state.CurrentIndex += BigInteger.One;

            var values = _permutationCalculator.GetByIndex(state.N, state.CurrentIndex);
            await _sessionStore.UpsertAsync(state, cancellationToken);

            return ToCombinationResponse(state, values);
        }, cancellationToken);
    }

    public async Task<PagedCombinationsResponse> GetAllAsync(
        string sessionId,
        string page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(page))
        {
            throw new ArgumentException("page is required.", nameof(page));
        }

        if (!BigInteger.TryParse(page, out var pageNumber))
        {
            throw new ArgumentException("page must be a valid number.", nameof(page));
        }

        if (pageNumber < BigInteger.One)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "page must be at least 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "pageSize must be at least 1.");
        }

        var state = await RequireSessionAsync(sessionId, cancellationToken);

        var baseIndex = state.CurrentIndex + BigInteger.One;
        var remainingCount = state.TotalCount - state.CurrentIndex;
        var totalPages = FactorialCalculator.CeilingDivide(remainingCount, pageSize);

        var startIndex = baseIndex + (pageNumber - BigInteger.One) * pageSize;
        var endIndex = BigInteger.Min(startIndex + pageSize - 1, state.TotalCount);

        var items = new List<CombinationItemDto>();
        if (startIndex <= state.TotalCount)
        {
            for (var index = startIndex; index <= endIndex; index++)
            {
                items.Add(new CombinationItemDto
                {
                    Index = index.ToString(),
                    Values = _permutationCalculator.GetByIndex(state.N, index)
                });
            }
        }
        else
        {
            endIndex = startIndex - BigInteger.One;
        }

        return new PagedCombinationsResponse
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalPages = totalPages.ToString(),
            HasNextPage = pageNumber < totalPages,
            HasPreviousPage = pageNumber > BigInteger.One,
            StartIndex = startIndex.ToString(),
            EndIndex = endIndex.ToString()
        };
    }

    public async Task ResetAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        await WithSessionLockAsync(sessionId, async () =>
        {
            await _sessionStore.DeleteAsync(sessionId, cancellationToken);
            _sessionLocks.TryRemove(sessionId, out _);
        }, cancellationToken);
    }

    public async Task<CombinationResponse> ReturnFromAllAsync(
        string sessionId,
        ReturnFromAllRequest request,
        CancellationToken cancellationToken = default)
    {
        return await WithSessionLockAsync(sessionId, async () =>
        {
            var state = await RequireSessionAsync(sessionId, cancellationToken);

            if (!BigInteger.TryParse(request.LastDisplayedIndex, out var lastDisplayedIndex))
            {
                throw new ArgumentException("lastDisplayedIndex must be a valid number.", nameof(request));
            }

            if (lastDisplayedIndex < BigInteger.One || lastDisplayedIndex > state.TotalCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(request),
                    $"lastDisplayedIndex must be between 1 and {state.TotalCount}.");
            }

            state.CurrentIndex = lastDisplayedIndex;

            var values = _permutationCalculator.GetByIndex(state.N, lastDisplayedIndex);
            await _sessionStore.UpsertAsync(state, cancellationToken);

            return ToCombinationResponse(state, values);
        }, cancellationToken);
    }

    private async Task<T> WithSessionLockAsync<T>(
        string sessionId,
        Func<Task<T>> action,
        CancellationToken cancellationToken)
    {
        var sessionLock = _sessionLocks.GetOrAdd(sessionId, _ => new SemaphoreSlim(1, 1));
        await sessionLock.WaitAsync(cancellationToken);
        try
        {
            return await action();
        }
        finally
        {
            sessionLock.Release();
        }
    }

    private Task WithSessionLockAsync(
        string sessionId,
        Func<Task> action,
        CancellationToken cancellationToken) =>
        WithSessionLockAsync(sessionId, async () =>
        {
            await action();
            return true;
        }, cancellationToken);

    private async Task<SessionState> RequireSessionAsync(string sessionId, CancellationToken cancellationToken)
    {
        var state = await _sessionStore.GetAsync(sessionId, cancellationToken);
        if (state is null)
        {
            throw new SessionNotFoundException(sessionId);
        }

        return state;
    }

    private static CombinationResponse ToCombinationResponse(SessionState state, int[] values) =>
        new()
        {
            Index = state.CurrentIndex.ToString(),
            Values = values,
            TotalCount = state.TotalCount.ToString(),
            HasNext = state.CurrentIndex < state.TotalCount
        };
}

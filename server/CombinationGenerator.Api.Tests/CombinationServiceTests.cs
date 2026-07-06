using System.Numerics;
using CombinationGenerator.Api.Application;
using CombinationGenerator.Api.Application.Exceptions;
using CombinationGenerator.Api.Contracts.Requests;
using CombinationGenerator.Api.Domain.Algorithms;
using CombinationGenerator.Api.Infrastructure.State;

namespace CombinationGenerator.Api.Tests;

public class CombinationServiceTests
{
    private readonly CombinationService _service;

    public CombinationServiceTests()
    {
        _service = new CombinationService(
            new InMemorySessionStore(),
            new IndexBasedPermutationCalculator());
    }

    [Fact]
    public async Task StartAsync_ReturnsSessionIdAndTotalCountOnly()
    {
        var response = await _service.StartAsync(new StartRequest { N = 3 });

        Assert.False(string.IsNullOrWhiteSpace(response.SessionId));
        Assert.Equal("6", response.TotalCount);
    }

    [Fact]
    public async Task GetNextAsync_ConcurrentCallsForSameSession_ReturnDistinctIndexes1And2()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        var firstCall = _service.GetNextAsync(start.SessionId);
        var secondCall = _service.GetNextAsync(start.SessionId);

        var results = await Task.WhenAll(firstCall, secondCall);
        var indexes = results.Select(response => response.Index).OrderBy(index => index).ToArray();

        Assert.Equal(new[] { "1", "2" }, indexes);
    }

    [Fact]
    public async Task GetNextAsync_FirstCall_ReturnsIndex1AndFirstPermutation()
    {
        var start = await _service.StartAsync(new StartRequest { N = 4 });

        var response = await _service.GetNextAsync(start.SessionId);

        Assert.Equal("1", response.Index);
        Assert.Equal(new[] { 1, 2, 3, 4 }, response.Values);
        Assert.Equal("24", response.TotalCount);
        Assert.True(response.HasNext);
    }

    [Fact]
    public async Task GetAllAsync_AfterStart_StartsFromIndex1()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        var page = await _service.GetAllAsync(start.SessionId, page: "1", pageSize: 20);

        Assert.Equal("1", page.Page);
        Assert.Equal("1", page.StartIndex);
        Assert.Equal("6", page.EndIndex);
        Assert.Equal(6, page.Items.Count);
        Assert.Equal("1", page.Items[0].Index);
        Assert.Equal(new[] { 1, 2, 3 }, page.Items[0].Values);
    }

    [Fact]
    public async Task GetAllAsync_AfterTwoNextCalls_StartsFromIndex3()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });
        await _service.GetNextAsync(start.SessionId);
        await _service.GetNextAsync(start.SessionId);

        var page = await _service.GetAllAsync(start.SessionId, page: "1", pageSize: 20);

        Assert.Equal("1", page.Page);
        Assert.Equal("3", page.StartIndex);
        Assert.Equal("6", page.EndIndex);
        Assert.Equal(4, page.Items.Count);
        Assert.Equal("3", page.Items[0].Index);
        Assert.Equal(new[] { 2, 1, 3 }, page.Items[0].Values);
    }

    [Fact]
    public async Task GetAllAsync_ForN20_LastPage_ReturnsLastPageItems()
    {
        var start = await _service.StartAsync(new StartRequest { N = 20 });
        const int pageSize = 20;
        const string totalPages = "121645100408832000";
        const string totalCount = "2432902008176640000";
        const string lastPageStartIndex = "2432902008176639981";

        var page = await _service.GetAllAsync(start.SessionId, page: totalPages, pageSize: pageSize);

        Assert.Equal(totalPages, page.Page);
        Assert.Equal(totalPages, page.TotalPages);
        Assert.False(page.HasNextPage);
        Assert.True(page.HasPreviousPage);
        Assert.Equal(lastPageStartIndex, page.StartIndex);
        Assert.Equal(totalCount, page.EndIndex);
        Assert.Equal(pageSize, page.Items.Count);
        Assert.Equal(lastPageStartIndex, page.Items[0].Index);
        Assert.Equal(totalCount, page.Items[^1].Index);
    }

    [Fact]
    public async Task ReturnFromAllAsync_SetsCurrentIndexToEndIndex_AndNextContinues()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        var page = await _service.GetAllAsync(start.SessionId, page: "1", pageSize: 2);
        var lastDisplayedIndex = page.EndIndex;
        var expectedItem = page.Items[^1];

        var returned = await _service.ReturnFromAllAsync(
            start.SessionId,
            new ReturnFromAllRequest { LastDisplayedIndex = lastDisplayedIndex });

        Assert.Equal(lastDisplayedIndex, returned.Index);
        Assert.Equal(expectedItem.Values, returned.Values);

        var next = await _service.GetNextAsync(start.SessionId);

        Assert.Equal("3", next.Index);
        Assert.Equal(new[] { 2, 1, 3 }, next.Values);
    }

    [Fact]
    public async Task ResetAsync_DeletesSession_GetNextThrowsSessionNotFound()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        await _service.ResetAsync(start.SessionId);

        await Assert.ThrowsAsync<SessionNotFoundException>(() =>
            _service.GetNextAsync(start.SessionId));
    }

    [Fact]
    public async Task GetNextAsync_WhenExhausted_ThrowsNoMoreCombinationsException()
    {
        var start = await _service.StartAsync(new StartRequest { N = 1 });

        var first = await _service.GetNextAsync(start.SessionId);

        Assert.Equal("1", first.Index);
        Assert.Equal(new[] { 1 }, first.Values);
        Assert.False(first.HasNext);

        var exception = await Assert.ThrowsAsync<NoMoreCombinationsException>(() =>
            _service.GetNextAsync(start.SessionId));

        Assert.Equal(NoMoreCombinationsException.MessageText, exception.Message);
    }

    [Fact]
    public async Task GetAllAsync_InvalidPageString_ThrowsArgumentException()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.GetAllAsync(start.SessionId, page: "abc", pageSize: 20));
    }

    [Fact]
    public async Task GetAllAsync_PageLessThanOne_ThrowsArgumentOutOfRangeException()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.GetAllAsync(start.SessionId, page: "0", pageSize: 20));
    }

    [Fact]
    public async Task GetAllAsync_PageSizeZeroOrLess_ThrowsArgumentOutOfRangeException()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _service.GetAllAsync(start.SessionId, page: "1", pageSize: 0));
    }

    [Fact]
    public async Task ReturnFromAllAsync_InvalidIndex_ThrowsArgumentException()
    {
        var start = await _service.StartAsync(new StartRequest { N = 3 });

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.ReturnFromAllAsync(
                start.SessionId,
                new ReturnFromAllRequest { LastDisplayedIndex = "not-a-number" }));
    }
}

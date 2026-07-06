using System.Numerics;
using CombinationGenerator.Api.Domain.Algorithms;

namespace CombinationGenerator.Api.Tests;

public class IndexBasedPermutationCalculatorTests
{
    private readonly IndexBasedPermutationCalculator _calculator = new();

    [Theory]
    [InlineData(1, new[] { 1, 2, 3 })]
    [InlineData(2, new[] { 1, 3, 2 })]
    [InlineData(3, new[] { 2, 1, 3 })]
    [InlineData(4, new[] { 2, 3, 1 })]
    [InlineData(5, new[] { 3, 1, 2 })]
    [InlineData(6, new[] { 3, 2, 1 })]
    public void GetByIndex_ForN3_ReturnsExpectedPermutation(int oneBasedIndex, int[] expected)
    {
        var result = _calculator.GetByIndex(3, oneBasedIndex);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void GetByIndex_ForN3_OutOfRange_Throws(int oneBasedIndex)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.GetByIndex(3, oneBasedIndex));
    }

    [Fact]
    public void Factorial_Of20_ReturnsExpectedValue()
    {
        var result = FactorialCalculator.Factorial(20);

        Assert.Equal(BigInteger.Parse("2432902008176640000"), result);
    }
}

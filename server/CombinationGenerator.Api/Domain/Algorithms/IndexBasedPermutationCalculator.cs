using System.Numerics;

namespace CombinationGenerator.Api.Domain.Algorithms;

public class IndexBasedPermutationCalculator : IPermutationCalculator
{
    public int[] GetByIndex(int n, BigInteger oneBasedIndex)
    {
        FactorialCalculator.ValidateN(n);

        var totalCount = FactorialCalculator.Factorial(n);
        if (oneBasedIndex < BigInteger.One || oneBasedIndex > totalCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(oneBasedIndex),
                $"Index must be between 1 and {totalCount}.");
        }

        var zeroBasedIndex = oneBasedIndex - BigInteger.One;
        var available = Enumerable.Range(1, n).ToList();
        var result = new int[n];

        for (var i = n; i >= 1; i--)
        {
            var subFactorial = FactorialCalculator.Factorial(i - 1);
            var digit = (int)(zeroBasedIndex / subFactorial);
            zeroBasedIndex %= subFactorial;
            result[n - i] = available[digit];
            available.RemoveAt(digit);
        }

        return result;
    }

    public BigInteger GetTotalCount(int n) => FactorialCalculator.Factorial(n);
}

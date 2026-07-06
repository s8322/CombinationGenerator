using System.Numerics;

namespace CombinationGenerator.Api.Domain.Algorithms;

public static class FactorialCalculator
{
    public const int MinN = 1;
    public const int MaxN = 20;

    public static BigInteger Factorial(int n)
    {
        if (n < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "n must be non-negative.");
        }

        if (n == 0)
        {
            return BigInteger.One;
        }

        ValidateN(n);

        BigInteger result = BigInteger.One;
        for (var i = 2; i <= n; i++)
        {
            result *= i;
        }

        return result;
    }

    public static BigInteger CeilingDivide(BigInteger total, int pageSize)
    {
        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "pageSize must be at least 1.");
        }

        if (total <= BigInteger.Zero)
        {
            return BigInteger.Zero;
        }

        return (total + pageSize - 1) / pageSize;
    }

    public static void ValidateN(int n)
    {
        if (n < MinN || n > MaxN)
        {
            throw new ArgumentOutOfRangeException(nameof(n), $"n must be between {MinN} and {MaxN}.");
        }
    }
}

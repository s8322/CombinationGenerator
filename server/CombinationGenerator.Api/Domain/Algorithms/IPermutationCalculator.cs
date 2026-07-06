using System.Numerics;

namespace CombinationGenerator.Api.Domain.Algorithms;

public interface IPermutationCalculator
{
    int[] GetByIndex(int n, BigInteger oneBasedIndex);
    BigInteger GetTotalCount(int n);
}

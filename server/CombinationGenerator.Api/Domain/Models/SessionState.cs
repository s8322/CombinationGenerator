using System.Numerics;

namespace CombinationGenerator.Api.Domain.Models;

public class SessionState
{
    public required string SessionId { get; set; }
    public int N { get; set; }
    public BigInteger CurrentIndex { get; set; }
    public BigInteger TotalCount { get; set; }
}

namespace CombinationGenerator.Api.Application.Exceptions;

public class SessionNotFoundException : Exception
{
    public SessionNotFoundException(string sessionId)
        : base($"Session '{sessionId}' was not found.")
    {
    }
}

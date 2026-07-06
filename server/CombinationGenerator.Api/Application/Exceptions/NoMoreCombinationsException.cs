namespace CombinationGenerator.Api.Application.Exceptions;

public class NoMoreCombinationsException : Exception
{
    public const string MessageText = "אין יותר קומבינציות";

    public NoMoreCombinationsException()
        : base(MessageText)
    {
    }
}

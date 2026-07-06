using System.ComponentModel.DataAnnotations;

namespace CombinationGenerator.Api.Contracts.Requests;

public class ReturnFromAllRequest
{
    [Required]
    public required string LastDisplayedIndex { get; set; }
}

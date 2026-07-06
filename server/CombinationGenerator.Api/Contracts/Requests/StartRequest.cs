using System.ComponentModel.DataAnnotations;

namespace CombinationGenerator.Api.Contracts.Requests;

public class StartRequest
{
    [Required]
    [Range(1, 20)]
    public int N { get; set; }
}

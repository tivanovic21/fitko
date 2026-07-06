using System.ComponentModel.DataAnnotations;

namespace Fitko.API.DTOs.Activities;

public class CreateActivityDto
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string DateTime { get; set; } = string.Empty;

    public string? Sport { get; set; }
    public int? Steps { get; set; }
    public decimal? Distance { get; set; }
    public string? Duration { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models;

public class MoodTag
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty; // e.g., "rainy-day", "cozy"

    [MaxLength(20)]
    public string ColorHex { get; set; } = "#e5e7eb";

    public List<CreativeSession> Sessions { get; set; } = new();
}
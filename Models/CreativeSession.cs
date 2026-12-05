using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models;

public class CreativeSession
{
    public int Id { get; set; }
    
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public int CreativeProjectId { get; set; }
    public CreativeProject CreativeProject { get; set; } = null!;

    public int? SoundtrackId { get; set; }
    public Soundtrack? Soundtrack { get; set; }

    public DateTime SessionDate { get; set; } = DateTime.UtcNow;

    [Range(1, 1440)]
    public int DurationMinutes { get; set; }

    // Pages read (if E-Book) or words written (if Story)
    [Range(0, 100000)]
    public int AmountCompleted { get; set; }

    // Feature 2: Mood Ratings (1-5)
    [Range(1, 5)]
    public int PacingRating { get; set; } = 3; // 1 = Slow Burn, 5 = Fast-Paced

    [Range(1, 5)]
    public int CozyDarkRating { get; set; } = 3; // 1 = Cozy/Light, 5 = Dark/Heavy

    [Range(1, 5)]
    public int EmotionalWeightRating { get; set; } = 3; // 1 = Casual, 5 = Intense

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public List<MoodTag> MoodTags { get; set; } = new();
}
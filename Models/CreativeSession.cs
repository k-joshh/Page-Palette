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

    // pages read (e-book) or words written (story) in this session
    [Range(0, 100000)]
    public int AmountCompleted { get; set; }

    // 1-5 mood ratings for the session vibe
    [Range(1, 5)]
    public int PacingRating { get; set; } = 3; // 1 = slow burn, 5 = fast-paced

    [Range(1, 5)]
    public int CozyDarkRating { get; set; } = 3; // 1 = cozy/light, 5 = dark/heavy

    [Range(1, 5)]
    public int EmotionalWeightRating { get; set; } = 3; // 1 = casual, 5 = intense

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public List<MoodTag> MoodTags { get; set; } = new();
}
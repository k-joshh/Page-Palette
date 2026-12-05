using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models;

// represents an ebook the user is reading / story the user is writing
public class CreativeProject
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? AuthorOrPenName { get; set; }

    public ProjectType ProjectType { get; set; } = ProjectType.EBook;

    public ProjectStatus Status { get; set; } = ProjectStatus.InProgress;

    // Total pages (for E-Books) or target word count (for Stories)
    public int TotalTarget { get; set; }

    // Current page read or current words written
    public int CurrentProgress { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }

    [MaxLength(20)]
    public string AccentColor { get; set; } = "#d97706";

    // Feature 1: Custom Stamp & Border Frame
    public int? StampId { get; set; }
    public VisualAsset? Stamp { get; set; }

    public int? FrameId { get; set; }
    public VisualAsset? Frame { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    // Navigation property
    public List<CreativeSession> Sessions { get; set; } = new();
}
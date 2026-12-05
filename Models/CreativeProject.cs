using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models;

// represents an e-book the user is reading or a story they're writing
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

    // total pages (e-books) or target word count (stories)
    public int TotalTarget { get; set; }

    // current page read or words written so far
    public int CurrentProgress { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    [MaxLength(500)]
    public string? CoverImageUrl { get; set; }

    [MaxLength(20)]
    public string AccentColor { get; set; } = "#d97706";

    // optional stamp & frame from the cover studio
    public int? StampId { get; set; }
    public VisualAsset? Stamp { get; set; }

    public int? FrameId { get; set; }
    public VisualAsset? Frame { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }

    public List<CreativeSession> Sessions { get; set; } = new();
}
using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models; // <-- Match your namespace

public class MediaFile
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, MaxLength(150)]
    public string FileName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string ContentType { get; set; } = "image/png";

    [Required]
    public byte[] Data { get; set; } = Array.Empty<byte>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
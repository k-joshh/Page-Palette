using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models;

// stores custom hand-drawn icons/stamps and border frames
public class VisualAsset
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public AssetCategory Category { get; set; }

    [Required, MaxLength(255)]
    public string FilePath { get; set; } = string.Empty; // e.g., "/images/stamps/mug.svg"

    [MaxLength(200)]
    public string? Description { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace Page___Palette.Models;

// music track or playlist linked to a reading/writing session
public class Soundtrack
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? ArtistOrCreator { get; set; }

    public MusicPlatform Platform { get; set; } = MusicPlatform.Spotify;

    [Required, MaxLength(80)]
    public string Genre { get; set; } = string.Empty; // used for vibe insights charts

    [MaxLength(500)]
    public string? ExternalUrl { get; set; }

    public List<CreativeSession> Sessions { get; set; } = new();
}
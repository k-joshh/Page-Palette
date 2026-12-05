using Microsoft.EntityFrameworkCore;
using Page___Palette.Models;

namespace Page___Palette.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
        await using var db = await factory.CreateDbContextAsync();

        // seed default stamps & frames if none exist yet
        if (!await db.VisualAssets.AnyAsync())
        {
            db.VisualAssets.AddRange(
                new VisualAsset { Name = "Cozy Mug", Category = AssetCategory.Stamp, FilePath = "/images/stamps/cozy-mug.svg", Description = "Warm tea or coffee reading vibes" },
                new VisualAsset { Name = "Crescent Moon", Category = AssetCategory.Stamp, FilePath = "/images/stamps/crescent-moon.svg", Description = "Late-night reading & writing" },
                new VisualAsset { Name = "Quill & Ink", Category = AssetCategory.Stamp, FilePath = "/images/stamps/quill-ink.svg", Description = "Storytelling & drafting" },
                new VisualAsset { Name = "Open Book", Category = AssetCategory.Stamp, FilePath = "/images/stamps/open-book.svg", Description = "Classic e-book immersion" },
                new VisualAsset { Name = "Vintage Double", Category = AssetCategory.Frame, FilePath = "/images/frames/vintage-double.svg", Description = "Classic double-lined border" },
                new VisualAsset { Name = "Cozy Stitch", Category = AssetCategory.Frame, FilePath = "/images/frames/cozy-stitch.svg", Description = "Hand-stitched dashed frame" }
            );
        }

        // seed starter mood tags
        if (!await db.MoodTags.AnyAsync())
        {
            db.MoodTags.AddRange(
                new MoodTag { Name = "cozy", ColorHex = "#fde68a" },
                new MoodTag { Name = "rainy-day", ColorHex = "#bfdbfe" },
                new MoodTag { Name = "dark-academia", ColorHex = "#d6d3d1" },
                new MoodTag { Name = "slow-burn", ColorHex = "#fbcfe8" },
                new MoodTag { Name = "plot-twist", ColorHex = "#fecaca" },
                new MoodTag { Name = "late-night", ColorHex = "#c7d2fe" }
            );
        }

        await db.SaveChangesAsync();
    }
}
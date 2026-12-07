using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Page___Palette.Models;

namespace Page___Palette.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>, IDataProtectionKeyContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CreativeProject> CreativeProjects => Set<CreativeProject>();
    public DbSet<VisualAsset> VisualAssets => Set<VisualAsset>();
    public DbSet<Soundtrack> Soundtracks => Set<Soundtrack>();
    public DbSet<CreativeSession> CreativeSessions => Set<CreativeSession>();
    public DbSet<MoodTag> MoodTags => Set<MoodTag>();
    public DbSet<MediaFile> MediaFiles => Set<MediaFile>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // store enums as strings in postgres so they're easier to read
        modelBuilder.Entity<CreativeProject>()
            .Property(p => p.ProjectType)
            .HasConversion<string>();

        modelBuilder.Entity<CreativeProject>()
            .Property(p => p.Status)
            .HasConversion<string>();

        modelBuilder.Entity<VisualAsset>()
            .Property(v => v.Category)
            .HasConversion<string>();

        modelBuilder.Entity<Soundtrack>()
            .Property(s => s.Platform)
            .HasConversion<string>();

        // keep projects/sessions intact if a stamp, frame, or soundtrack gets deleted
        modelBuilder.Entity<CreativeProject>()
            .HasOne(p => p.Stamp)
            .WithMany()
            .HasForeignKey(p => p.StampId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CreativeProject>()
            .HasOne(p => p.Frame)
            .WithMany()
            .HasForeignKey(p => p.FrameId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<CreativeSession>()
            .HasOne(s => s.Soundtrack)
            .WithMany(st => st.Sessions)
            .HasForeignKey(s => s.SoundtrackId)
            .OnDelete(DeleteBehavior.SetNull);

        // allow different users to create custom tags with the same name
        modelBuilder.Entity<MoodTag>()
            .HasIndex(m => new { m.UserId, m.Name })
            .IsUnique();
    }
}
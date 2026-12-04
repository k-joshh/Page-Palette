using Microsoft.EntityFrameworkCore;
using Page___Palette.Models;

namespace Page___Palette.Data;

public class AppDbContext : DbContext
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


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // store enums as readable text in Supabase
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

        // configure stamp & frame relationships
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

        // if a soundtrack is deleted, keep the session history
        modelBuilder.Entity<CreativeSession>()
            .HasOne(s => s.Soundtrack)
            .WithMany(st => st.Sessions)
            .HasForeignKey(s => s.SoundtrackId)
            .OnDelete(DeleteBehavior.SetNull);

        // prevent duplicate mood tag names
        modelBuilder.Entity<MoodTag>()
            .HasIndex(m => m.Name)
            .IsUnique();
    }
}
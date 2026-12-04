using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Page___Palette.Models;

namespace Page___Palette.Services;

public class SoundtrackMetadataResult
{
    public bool Success { get; set; }
    public MusicPlatform Platform { get; set; } = MusicPlatform.Other;
    public string? Title { get; set; }
    public string? ArtistOrCreator { get; set; }
    public string? SuggestedGenre { get; set; }
    public string? ErrorMessage { get; set; }
}

public class SoundtrackMetadataService
{
    private readonly HttpClient _http;

    public SoundtrackMetadataService(HttpClient http)
    {
        _http = http;
        _http.Timeout = TimeSpan.FromSeconds(8);
    }

    public async Task<SoundtrackMetadataResult> FetchFromUrlAsync(string rawUrl)
    {
        if (!Uri.TryCreate(rawUrl?.Trim(), UriKind.Absolute, out var uri))
        {
            return new SoundtrackMetadataResult { Success = false, ErrorMessage = "Please paste a valid https:// link." };
        }

        var host = uri.Host.ToLowerInvariant();

        try
        {
            if (host.Contains("spotify.com") || host.Contains("spotify.link"))
            {
                return await FetchSpotifyAsync(uri.ToString());
            }

            if (host.Contains("youtube.com") || host.Contains("youtu.be"))
            {
                return await FetchYouTubeAsync(uri.ToString());
            }

            if (host.Contains("music.apple.com"))
            {
                return await FetchAppleMusicAsync(uri);
            }

            return new SoundtrackMetadataResult
            {
                Success = false,
                Platform = MusicPlatform.Other,
                ErrorMessage = "Link saved, but auto-fill only supports Spotify, YouTube, and Apple Music links."
            };
        }
        catch
        {
            return new SoundtrackMetadataResult
            {
                Success = false,
                Platform = DetectPlatform(host),
                ErrorMessage = "Couldn't fetch details automatically—you can still type the title & genre manually."
            };
        }
    }

    private async Task<SoundtrackMetadataResult> FetchSpotifyAsync(string url)
    {
        var endpoint = $"https://open.spotify.com/oembed?url={Uri.EscapeDataString(url)}";
        using var doc = await JsonDocument.ParseAsync(await _http.GetStreamAsync(endpoint));
        var root = doc.RootElement;

        var title = root.TryGetProperty("title", out var t) ? t.GetString() : null;

        return new SoundtrackMetadataResult
        {
            Success = !string.IsNullOrWhiteSpace(title),
            Platform = MusicPlatform.Spotify,
            Title = title,
            SuggestedGenre = GuessGenre(title)
        };
    }

    private async Task<SoundtrackMetadataResult> FetchYouTubeAsync(string url)
    {
        // Normalize music.youtube.com so YouTube's oEmbed endpoint accepts it cleanly
        var normalizedUrl = url.Replace("music.youtube.com", "www.youtube.com", StringComparison.OrdinalIgnoreCase);
        var endpoint = $"https://www.youtube.com/oembed?url={Uri.EscapeDataString(normalizedUrl)}&format=json";

        using var doc = await JsonDocument.ParseAsync(await _http.GetStreamAsync(endpoint));
        var root = doc.RootElement;

        var title = root.TryGetProperty("title", out var t) ? t.GetString() : null;
        var author = root.TryGetProperty("author_name", out var a) ? a.GetString() : null;

        return new SoundtrackMetadataResult
        {
            Success = !string.IsNullOrWhiteSpace(title),
            Platform = MusicPlatform.YouTube,
            Title = title,
            ArtistOrCreator = author,
            SuggestedGenre = GuessGenre(title)
        };
    }

    private async Task<SoundtrackMetadataResult> FetchAppleMusicAsync(Uri uri)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

        using var response = await _http.SendAsync(request);
        var html = await response.Content.ReadAsStringAsync();

        var match = Regex.Match(
            html,
            @"<meta\s+property=[""']og:title[""']\s+content=[""']([^""']+)[""']",
            RegexOptions.IgnoreCase);

        string? rawTitle = match.Success ? WebUtility.HtmlDecode(match.Groups[1].Value) : null;

        // Clean Apple Music suffix like "Song Name by Artist on Apple Music"
        string? title = rawTitle;
        string? artist = null;

        if (!string.IsNullOrWhiteSpace(rawTitle))
        {
            var cleaned = Regex.Replace(rawTitle, @"\s+on\s+Apple\s+Music$", "", RegexOptions.IgnoreCase);
            var byMatch = Regex.Match(cleaned, @"^(.*?)\s+by\s+(.+)$");
            if (byMatch.Success)
            {
                title = byMatch.Groups[1].Value.Trim();
                artist = byMatch.Groups[2].Value.Trim();
            }
            else
            {
                title = cleaned.Trim();
            }
        }

        return new SoundtrackMetadataResult
        {
            Success = !string.IsNullOrWhiteSpace(title),
            Platform = MusicPlatform.AppleMusic,
            Title = title,
            ArtistOrCreator = artist,
            SuggestedGenre = GuessGenre(title)
        };
    }

    private static MusicPlatform DetectPlatform(string host)
    {
        if (host.Contains("spotify")) return MusicPlatform.Spotify;
        if (host.Contains("youtube") || host.Contains("youtu.be")) return MusicPlatform.YouTube;
        if (host.Contains("apple.com")) return MusicPlatform.AppleMusic;
        return MusicPlatform.Other;
    }

    private static string? GuessGenre(string? title)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;
        var lower = title.ToLowerInvariant();

        if (lower.Contains("lo-fi") || lower.Contains("lofi")) return "Lo-Fi";
        if (lower.Contains("classical") || lower.Contains("symphony") || lower.Contains("chopin") || lower.Contains("debussy")) return "Classical";
        if (lower.Contains("jazz")) return "Jazz";
        if (lower.Contains("ambient") || lower.Contains("rain") || lower.Contains("study")) return "Ambient";
        if (lower.Contains("piano")) return "Instrumental Piano";
        if (lower.Contains("indie")) return "Indie";
        if (lower.Contains("soundtrack") || lower.Contains("ost") || lower.Contains("score")) return "Soundtrack";
        if (lower.Contains("acoustic") || lower.Contains("folk")) return "Acoustic / Folk";

        return null;
    }
}
namespace MusicManager.Models;

/// <summary>
/// Плейлист — довільна добірка треків, створена користувачем.
/// Наслідує MediaItem.
/// </summary>
public class Playlist : MediaItem
{
    public string Description { get; set; } = string.Empty;
    public List<Guid> TrackIds { get; set; } = new();

    public void AddTrack(Guid trackId)
    {
        if (!TrackIds.Contains(trackId))
            TrackIds.Add(trackId);
    }

    public void RemoveTrack(Guid trackId) => TrackIds.Remove(trackId);

    public void Shuffle()
    {
        var rng = new Random();
        for (int i = TrackIds.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (TrackIds[i], TrackIds[j]) = (TrackIds[j], TrackIds[i]);
        }
    }

    public override void Display()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write($"  ▶ {Title,-30}");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($" | Треків: {TrackIds.Count} | {Description}");
        Console.ResetColor();
    }

    public override string ToString() => $"Плейлист: {Title} ({TrackIds.Count} треків)";
}
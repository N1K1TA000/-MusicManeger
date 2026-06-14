namespace MusicManager.Models;

/// <summary>
/// Музичний альбом — впорядкована добірка треків одного виконавця.
/// Наслідує MediaItem.
/// </summary>
public class Album : MediaItem
{
    public string ArtistName { get; set; } = string.Empty;
    public List<Guid> TrackIds { get; set; } = new();

    // ✅ Пункт 5: TotalDurationSeconds прибрано — тривалість рахується
    // динамічно в StatisticsService через колекцію треків, щоб уникнути
    // розсинхронізації даних.

    public override void Display()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write($"  {ArtistName,-20}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($" – {Title,-30}");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($" ({Year}) | Треків: {TrackIds.Count}");
        Console.ResetColor();
    }

    public override string ToString() => $"{ArtistName} – {Title} ({Year})";
}

using MusicManager.Data;

namespace MusicManager.Services;

/// <summary>
/// Сервіс статистики музичної колекції.
/// </summary>
public class StatisticsService
{
    private readonly MusicCollection _collection;

    public StatisticsService(MusicCollection collection) => _collection = collection;

    public void PrintStatistics()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n╔══════════════════════════════════════╗");
        Console.WriteLine("║        СТАТИСТИКА КОЛЕКЦІЇ           ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine($"  Треків:       {_collection.Tracks.Count}");
        Console.WriteLine($"  Виконавців:   {_collection.Artists.Count}");
        Console.WriteLine($"  Альбомів:     {_collection.Albums.Count}");
        Console.WriteLine($"  Плейлистів:   {_collection.Playlists.Count}");

        var totalDuration = _collection.TotalDuration;
        Console.WriteLine($"  Загальна тривалість: {(int)totalDuration.TotalHours}г {totalDuration.Minutes}хв {totalDuration.Seconds}с");

        if (_collection.Tracks.Count == 0)
        {
            Console.WriteLine("\n  Колекція порожня.");
            return;
        }

        var genreStats = _collection.Tracks.GroupBy(t => t.Genre).OrderByDescending(g => g.Count()).Take(5).ToList();
        Console.WriteLine("\n  Топ жанрів:");
        foreach (var g in genreStats) Console.WriteLine($"    {g.Key,-15} — {g.Count()} треків");

        var artistStats = _collection.Tracks.GroupBy(t => t.ArtistName).OrderByDescending(g => g.Count()).Take(5).ToList();
        Console.WriteLine("\n  Топ виконавців:");
        foreach (var a in artistStats) Console.WriteLine($"    {a.Key,-25} — {a.Count()} треків");

        var decadeStats = _collection.Tracks.GroupBy(t => t.Year / 10 * 10).OrderBy(g => g.Key).ToList();
        Console.WriteLine("\n  По десятиліттях:");
        foreach (var d in decadeStats) Console.WriteLine($"    {d.Key}s — {d.Count()} треків");

        var avgSeconds = (int)_collection.Tracks.Average(t => t.DurationSeconds);
        Console.WriteLine($"\n  Середня тривалість треку: {avgSeconds / 60}:{avgSeconds % 60:D2}");

        var longest = _collection.Tracks.MaxBy(t => t.DurationSeconds);
        var shortest = _collection.Tracks.MinBy(t => t.DurationSeconds);
        if (longest is not null) Console.WriteLine($"  Найдовший:   {longest.ArtistName} – {longest.Title} ({longest.DurationFormatted})");
        if (shortest is not null) Console.WriteLine($"  Найкоротший: {shortest.ArtistName} – {shortest.Title} ({shortest.DurationFormatted})");
    }
}
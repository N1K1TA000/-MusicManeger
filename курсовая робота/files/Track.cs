namespace MusicManager.Models;

/// <summary>
/// Музичний трек — основна одиниця колекції.
/// Наслідує MediaItem, перевизначає Display() (поліморфізм).
/// </summary>
public class Track : MediaItem
{
    public string ArtistName { get; set; } = string.Empty;
    public string AlbumTitle { get; set; } = string.Empty;

    private int _durationSeconds;
    public int DurationSeconds
    {
        get => _durationSeconds;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(DurationSeconds), "Тривалість не може бути від'ємною.");
            _durationSeconds = value;
        }
    }

    public string DurationFormatted => $"{DurationSeconds / 60}:{DurationSeconds % 60:D2}";

    public override void Display()
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write($"  [{Genre,-10}] ");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"{ArtistName,-20}");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write($" – {Title,-30}");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($" ({Year})  {DurationFormatted}");
        Console.ResetColor();
    }

    public override string ToString() => $"{ArtistName} – {Title} [{Genre}] ({Year}) {DurationFormatted}";
}
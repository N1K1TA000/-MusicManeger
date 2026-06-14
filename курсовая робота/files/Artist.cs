namespace MusicManager.Models;

/// <summary>
/// Музичний виконавець або гурт.
/// </summary>
public class Artist
{
    public Guid Id { get; init; } = Guid.NewGuid();

    private string _name = string.Empty;
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ім'я виконавця не може бути порожнім.");
            _name = value.Trim();
        }
    }

    public string Country { get; set; } = string.Empty;
    public int FoundedYear { get; set; }
    public List<string> Genres { get; set; } = new();

    public void Display()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.Write($"  {Name,-25}");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($" | {Country,-15}");
        Console.Write($" | {FoundedYear}");
        Console.WriteLine($" | Жанри: {string.Join(", ", Genres)}");
        Console.ResetColor();
    }

    public override string ToString() => $"{Name} ({Country}, {FoundedYear})";
}
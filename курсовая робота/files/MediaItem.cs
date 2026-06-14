namespace MusicManager.Models;

/// <summary>
/// Абстрактний базовий клас для всіх об'єктів музичної колекції.
/// Демонструє принципи абстракції та інкапсуляції.
/// </summary>
public abstract class MediaItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    private string _title = string.Empty;
    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Назва не може бути порожньою.");
            _title = value.Trim();
        }
    }

    private int _year;
    public int Year
    {
        get => _year;
        set
        {
            if (value < 1900 || value > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(Year), $"Рік має бути між 1900 та {DateTime.Now.Year + 1}.");
            _year = value;
        }
    }

    public string Genre { get; set; } = string.Empty;

    public abstract void Display();
}
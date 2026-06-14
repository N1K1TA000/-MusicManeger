using System.Text.Json;
using MusicManager.Interfaces;
using MusicManager.Data;

namespace MusicManager.Repository;

/// <summary>
/// Репозиторій на основі JSON-серіалізації.
/// </summary>
public class JsonMusicRepository : IRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public async Task SaveAsync(MusicCollection collection, string path)
    {
        string json = JsonSerializer.Serialize(collection, Options);
        await File.WriteAllTextAsync(path, json);
    }

    public async Task<MusicCollection> LoadAsync(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл не знайдено: {path}");

        string json = await File.ReadAllTextAsync(path);
        var collection = JsonSerializer.Deserialize<MusicCollection>(json, Options);
        return collection ?? new MusicCollection();
    }
}
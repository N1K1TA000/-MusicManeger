using MusicManager.Data;

namespace MusicManager.Interfaces;

/// <summary>
/// Узагальнений контракт для збереження даних (принцип DIP).
/// </summary>
public interface IRepository
{
    Task SaveAsync(MusicCollection collection, string path);
    Task<MusicCollection> LoadAsync(string path);
}
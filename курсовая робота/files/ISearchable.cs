using MusicManager.Models;

namespace MusicManager.Interfaces;

/// <summary>
/// Контракт для пошуку в колекції (принцип абстракції / ISP).
/// </summary>
public interface ISearchable
{
    IEnumerable<Track> SearchByTitle(string query);
    IEnumerable<Track> SearchByArtist(string query);
    IEnumerable<Track> SearchByGenre(string genre);
    IEnumerable<Track> SearchByYear(int year);
}
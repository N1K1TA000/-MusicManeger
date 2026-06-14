using MusicManager.Models;

namespace MusicManager.Interfaces;

/// <summary>
/// Контракт для сортування колекції.
/// </summary>
public interface ISortable
{
    IEnumerable<Track> SortByTitle(bool ascending = true);
    IEnumerable<Track> SortByArtist(bool ascending = true);
    IEnumerable<Track> SortByYear(bool ascending = true);
    IEnumerable<Track> SortByDuration(bool ascending = true);
}
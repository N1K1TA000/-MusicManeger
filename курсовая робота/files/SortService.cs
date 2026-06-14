using MusicManager.Interfaces;
using MusicManager.Models;
using MusicManager.Data;

namespace MusicManager.Services;

/// <summary>
/// Сервіс сортування треків.
/// </summary>
public class SortService : ISortable
{
    private readonly MusicCollection _collection;

    public SortService(MusicCollection collection) => _collection = collection;

    public IEnumerable<Track> SortByTitle(bool ascending = true) =>
        ascending ? _collection.Tracks.OrderBy(t => t.Title).ToList() : _collection.Tracks.OrderByDescending(t => t.Title).ToList();

    public IEnumerable<Track> SortByArtist(bool ascending = true) =>
        ascending ? _collection.Tracks.OrderBy(t => t.ArtistName).ToList() : _collection.Tracks.OrderByDescending(t => t.ArtistName).ToList();

    public IEnumerable<Track> SortByYear(bool ascending = true) =>
        ascending ? _collection.Tracks.OrderBy(t => t.Year).ToList() : _collection.Tracks.OrderByDescending(t => t.Year).ToList();

    public IEnumerable<Track> SortByDuration(bool ascending = true) =>
        ascending ? _collection.Tracks.OrderBy(t => t.DurationSeconds).ToList() : _collection.Tracks.OrderByDescending(t => t.DurationSeconds).ToList();
}
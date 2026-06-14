using MusicManager.Interfaces;
using MusicManager.Models;
using MusicManager.Data;

namespace MusicManager.Services;

/// <summary>
/// Сервіс пошуку треків у колекції.
/// </summary>
public class SearchService : ISearchable
{
    private readonly MusicCollection _collection;

    public SearchService(MusicCollection collection) => _collection = collection;

    public IEnumerable<Track> SearchByTitle(string query) =>
        _collection.Tracks.Where(t => t.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

    public IEnumerable<Track> SearchByArtist(string query) =>
        _collection.Tracks.Where(t => t.ArtistName.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

    public IEnumerable<Track> SearchByGenre(string genre) =>
        _collection.Tracks.Where(t => t.Genre.Contains(genre, StringComparison.OrdinalIgnoreCase)).ToList();

    public IEnumerable<Track> SearchByYear(int year) =>
        _collection.Tracks.Where(t => t.Year == year).ToList();
}
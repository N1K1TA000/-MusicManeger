using MusicManager.Models;

namespace MusicManager.Data;

/// <summary>
/// Головний репозиторій у пам'яті — зберігає всі об'єкти колекції.
/// </summary>
public class MusicCollection
{
    public List<Track> Tracks { get; set; } = new();
    public List<Artist> Artists { get; set; } = new();
    public List<Album> Albums { get; set; } = new();
    public List<Playlist> Playlists { get; set; } = new();

    // ✅ Пункт 7: перевірка дублікатів треку (за назвою + виконавцем)
    public bool AddTrack(Track track)
    {
        bool duplicate = Tracks.Any(t =>
            t.Title.Equals(track.Title, StringComparison.OrdinalIgnoreCase) &&
            t.ArtistName.Equals(track.ArtistName, StringComparison.OrdinalIgnoreCase));
        if (duplicate) return false;
        Tracks.Add(track);
        return true;
    }

    public bool RemoveTrack(Guid id)
    {
        var track = Tracks.FirstOrDefault(t => t.Id == id);
        if (track is null) return false;
        Tracks.Remove(track);
        Albums.ForEach(a => a.TrackIds.Remove(id));
        Playlists.ForEach(p => p.TrackIds.Remove(id));
        return true;
    }

    public Track? GetTrack(Guid id) => Tracks.FirstOrDefault(t => t.Id == id);

    // ✅ Пункт 7: перевірка дублікатів виконавця (за іменем)
    public bool AddArtist(Artist artist)
    {
        bool duplicate = Artists.Any(a =>
            a.Name.Equals(artist.Name, StringComparison.OrdinalIgnoreCase));
        if (duplicate) return false;
        Artists.Add(artist);
        return true;
    }

    // ✅ Пункт 3: каскадне видалення треків виконавця
    public bool RemoveArtist(Guid id)
    {
        var artist = Artists.FirstOrDefault(a => a.Id == id);
        if (artist is null) return false;

        var artistTrackIds = Tracks
            .Where(t => t.ArtistName.Equals(artist.Name, StringComparison.OrdinalIgnoreCase))
            .Select(t => t.Id)
            .ToList();

        foreach (var trackId in artistTrackIds)
            RemoveTrack(trackId);

        Artists.Remove(artist);
        return true;
    }

    public Artist? GetArtist(Guid id) => Artists.FirstOrDefault(a => a.Id == id);

    public void AddAlbum(Album album) => Albums.Add(album);

    public bool RemoveAlbum(Guid id)
    {
        var album = Albums.FirstOrDefault(a => a.Id == id);
        if (album is null) return false;
        Albums.Remove(album);
        return true;
    }

    public void AddPlaylist(Playlist playlist) => Playlists.Add(playlist);

    public bool RemovePlaylist(Guid id)
    {
        var pl = Playlists.FirstOrDefault(p => p.Id == id);
        if (pl is null) return false;
        Playlists.Remove(pl);
        return true;
    }

    public Playlist? GetPlaylist(Guid id) => Playlists.FirstOrDefault(p => p.Id == id);

    public TimeSpan TotalDuration => TimeSpan.FromSeconds(Tracks.Sum(t => t.DurationSeconds));
}

using MusicManager.Models;
using MusicManager.Repository;
using MusicManager.Services;
using MusicManager.Data;

namespace MusicManager.UI;

/// <summary>
/// Головне консольне меню програми.
/// </summary>
public class ConsoleMenu
{
    private readonly MusicCollection _collection;
    private readonly SearchService _search;
    private readonly SortService _sort;
    private readonly StatisticsService _stats;
    private readonly JsonMusicRepository _repo;
    private bool _running = true;
    private const string SavePath = "collection.json";
    private const int PageSize = 15;

    public ConsoleMenu(MusicCollection collection)
    {
        _collection = collection;
        _search = new SearchService(collection);
        _sort = new SortService(collection);
        _stats = new StatisticsService(collection);
        _repo = new JsonMusicRepository();
    }

    // ✅ Пункт 4: Run тепер async, щоб коректно використовувати await
    public async Task RunAsync()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        PrintBanner();
        await AutoLoadAsync();

        do
        {
            ShowMainMenu();
            string? choice = Console.ReadLine()?.Trim();
            await ProcessMainChoiceAsync(choice);
        } while (_running);
    }

    private void ShowMainMenu()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n╔══════════════════════════════════════════╗");
        Console.WriteLine("║           🎵  MUSIC MANAGER              ║");
        Console.WriteLine("╠══════════════════════════════════════════╣");
        Console.ResetColor();
        Console.WriteLine("║  1. 🎵 Управління треками                ║");
        Console.WriteLine("║  2. 🎤 Управління виконавцями            ║");
        Console.WriteLine("║  3. 💿 Управління альбомами              ║");
        Console.WriteLine("║  4. ▶️  Управління плейлистами            ║");
        Console.WriteLine("║  5. 📊 Статистика колекції               ║");
        Console.WriteLine("║  6. 💾 Зберегти колекцію                 ║");
        Console.WriteLine("║  7. 📂 Завантажити колекцію               ║");
        Console.WriteLine("║  0. ❌ Вийти                             ║");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╚══════════════════════════════════════════╝");
        Console.ResetColor();
        Console.Write("  Ваш вибір: ");
    }

    private async Task ProcessMainChoiceAsync(string? choice)
    {
        Console.Clear();
        switch (choice)
        {
            case "1": TrackMenu(); break;
            case "2": ArtistMenu(); break;
            case "3": AlbumMenu(); break;
            case "4": PlaylistMenu(); break;
            case "5": _stats.PrintStatistics(); InputHelper.WaitForKey(); break;
            case "6": await SaveCollectionAsync(); InputHelper.WaitForKey(); break;
            case "7": await LoadCollectionAsync(); InputHelper.WaitForKey(); break;
            case "0": await ExitAppAsync(); break;
            default: InputHelper.PrintError("Невідома команда. Спробуйте ще."); break;
        }
    }

    private void TrackMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n  ═══ ТРЕКИ ═══");
            Console.ResetColor();
            Console.WriteLine("  1. Переглянути всі треки");
            Console.WriteLine("  2. Додати трек");
            Console.WriteLine("  3. Редагувати трек");
            Console.WriteLine("  4. Видалити трек");
            Console.WriteLine("  5. Пошук треків");
            Console.WriteLine("  6. Сортування треків");
            Console.WriteLine("  0. Назад");
            Console.Write("  Вибір: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListTracks(_collection.Tracks); InputHelper.WaitForKey(); break;
                case "2": AddTrack(); break;
                case "3": EditTrack(); break;
                case "4": DeleteTrack(); break;
                case "5": SearchTracksMenu(); break;
                case "6": SortTracksMenu(); break;
                case "0": back = true; break;
                default: InputHelper.PrintError("Невідома команда."); break;
            }
        }
    }

    private void ListTracks(IEnumerable<Track> tracks, string title = "Всі треки")
    {
        var list = tracks.ToList();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n  ── {title} ({list.Count}) ──");
        Console.ResetColor();

        if (list.Count == 0) { InputHelper.PrintInfo("Список порожній."); return; }

        for (int i = 0; i < list.Count; i += PageSize)
        {
            var page = list.Skip(i).Take(PageSize).ToList();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {"ID",-36}  {"Жанр",-10}  {"Виконавець",-20}  {"Назва",-30}  {"Рік"}  {"Тривал."}");
            Console.WriteLine("  " + new string('─', 115));
            Console.ResetColor();
            foreach (var t in page)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write($"  {t.Id}   ");
                Console.ResetColor();
                t.Display();
            }

            if (i + PageSize < list.Count)
            {
                Console.Write($"\n  Сторінка {i / PageSize + 1}. Показати наступну? (Enter / 'н' для виходу): ");
                if (Console.ReadLine()?.Trim().ToLower() == "н") break;
            }
        }
    }

    private void AddTrack()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n  ── Додати трек ──");
        Console.ResetColor();
        try
        {
            var track = new Track
            {
                Title = InputHelper.ReadString("  Назва треку: "),
                ArtistName = InputHelper.ReadString("  Виконавець: "),
                AlbumTitle = InputHelper.ReadString("  Альбом (Enter — пропустити): ", required: false),
                Genre = InputHelper.ReadString("  Жанр: "),
                Year = InputHelper.ReadInt("  Рік: ", 1900, DateTime.Now.Year + 1),
                DurationSeconds = InputHelper.ReadDuration("  Тривалість")
            };

            // ✅ Пункт 7: обробка дублікату треку
            if (!_collection.AddTrack(track))
            {
                InputHelper.PrintError($"Трек «{track.ArtistName} – {track.Title}» вже існує в колекції.");
            }
            else
            {
                InputHelper.PrintSuccess($"Трек «{track.Title}» додано. ID: {track.Id}");
            }
        }
        catch (Exception ex) { InputHelper.PrintError(ex.Message); }
        InputHelper.WaitForKey();
    }

    private void EditTrack()
    {
        Console.WriteLine("\n  ── Редагувати трек ──");
        var id = InputHelper.ReadGuid("  ID треку (скопіюйте з таблиці): ");
        if (id is null) { InputHelper.PrintError("Невірний ID."); InputHelper.WaitForKey(); return; }

        var track = _collection.GetTrack(id.Value);
        if (track is null) { InputHelper.PrintError("Трек не знайдено."); InputHelper.WaitForKey(); return; }

        Console.WriteLine($"\n  Поточні дані: {track}");
        Console.WriteLine("  (Enter — залишити без змін)\n");

        try
        {
            string newTitle = InputHelper.ReadString($"  Назва [{track.Title}]: ", required: false);
            if (!string.IsNullOrEmpty(newTitle)) track.Title = newTitle;

            string newArtist = InputHelper.ReadString($"  Виконавець [{track.ArtistName}]: ", required: false);
            if (!string.IsNullOrEmpty(newArtist)) track.ArtistName = newArtist;

            string newGenre = InputHelper.ReadString($"  Жанр [{track.Genre}]: ", required: false);
            if (!string.IsNullOrEmpty(newGenre)) track.Genre = newGenre;

            string newAlbum = InputHelper.ReadString($"  Альбом [{track.AlbumTitle}]: ", required: false);
            if (!string.IsNullOrEmpty(newAlbum)) track.AlbumTitle = newAlbum;

            Console.Write($"  Рік [{track.Year}] (Enter — без змін): ");
            string? yearInput = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(yearInput) && int.TryParse(yearInput, out int year))
                track.Year = year;

            InputHelper.PrintSuccess("Трек оновлено.");
        }
        catch (Exception ex) { InputHelper.PrintError(ex.Message); }
        InputHelper.WaitForKey();
    }

    private void DeleteTrack()
    {
        Console.WriteLine("\n  ── Видалити трек ──");
        var id = InputHelper.ReadGuid("  ID треку: ");
        if (id is null) { InputHelper.PrintError("Невірний ID."); InputHelper.WaitForKey(); return; }

        var track = _collection.GetTrack(id.Value);
        if (track is null) { InputHelper.PrintError("Трек не знайдено."); InputHelper.WaitForKey(); return; }

        Console.WriteLine($"\n  Видалити: {track}");
        if (InputHelper.ReadYesNo("  Підтвердити?"))
        {
            _collection.RemoveTrack(id.Value);
            InputHelper.PrintSuccess("Трек видалено.");
        }
        InputHelper.WaitForKey();
    }

    private void SearchTracksMenu()
    {
        Console.WriteLine("\n  ── Пошук треків ──");
        Console.WriteLine("  1. За назвою");
        Console.WriteLine("  2. За виконавцем");
        Console.WriteLine("  3. За жанром");
        Console.WriteLine("  4. За роком");
        Console.Write("  Вибір: ");

        IEnumerable<Track> results;
        switch (Console.ReadLine()?.Trim())
        {
            case "1": results = _search.SearchByTitle(InputHelper.ReadString("  Назва: ")); break;
            case "2": results = _search.SearchByArtist(InputHelper.ReadString("  Виконавець: ")); break;
            case "3": results = _search.SearchByGenre(InputHelper.ReadString("  Жанр: ")); break;
            case "4": results = _search.SearchByYear(InputHelper.ReadInt("  Рік: ", 1900, DateTime.Now.Year + 1)); break;
            default: InputHelper.PrintError("Невідомий параметр пошуку."); InputHelper.WaitForKey(); return;
        }

        var list = results.ToList();
        if (list.Count == 0) InputHelper.PrintInfo("Нічого не знайдено.");
        else ListTracks(list, $"Результати пошуку ({list.Count})");
        InputHelper.WaitForKey();
    }

    private void SortTracksMenu()
    {
        Console.WriteLine("\n  ── Сортування ──");
        Console.WriteLine("  1. За назвою");
        Console.WriteLine("  2. За виконавцем");
        Console.WriteLine("  3. За роком");
        Console.WriteLine("  4. За тривалістю");
        Console.Write("  Вибір: ");
        string? field = Console.ReadLine()?.Trim();
        bool asc = InputHelper.ReadYesNo("  За зростанням?");

        IEnumerable<Track> sorted = field switch
        {
            "1" => _sort.SortByTitle(asc),
            "2" => _sort.SortByArtist(asc),
            "3" => _sort.SortByYear(asc),
            "4" => _sort.SortByDuration(asc),
            _ => _collection.Tracks
        };
        ListTracks(sorted, "Відсортований список");
        InputHelper.WaitForKey();
    }

    private void ArtistMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n  ═══ ВИКОНАВЦІ ═══");
            Console.ResetColor();
            Console.WriteLine("  1. Переглянути всіх");
            Console.WriteLine("  2. Додати виконавця");
            Console.WriteLine("  3. Пошук за іменем");
            Console.WriteLine("  4. Видалити виконавця");
            Console.WriteLine("  0. Назад");
            Console.Write("  Вибір: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1": ListArtists(); InputHelper.WaitForKey(); break;
                case "2": AddArtist(); break;
                case "3": SearchArtist(); break;
                case "4": DeleteArtist(); break;
                case "0": back = true; break;
                default: InputHelper.PrintError("Невідома команда."); break;
            }
        }
    }

    private void ListArtists()
    {
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine($"\n  ── Виконавці ({_collection.Artists.Count}) ──");
        Console.ResetColor();
        if (_collection.Artists.Count == 0) { InputHelper.PrintInfo("Список порожній."); return; }
        foreach (var a in _collection.Artists) a.Display();
    }

    private void AddArtist()
    {
        Console.WriteLine("\n  ── Додати виконавця ──");
        try
        {
            var artist = new Artist
            {
                Name = InputHelper.ReadString("  Ім'я/назва гурту: "),
                Country = InputHelper.ReadString("  Країна: ", required: false),
                FoundedYear = InputHelper.ReadInt("  Рік заснування: ", 1900, DateTime.Now.Year)
            };
            string genresInput = InputHelper.ReadString("  Жанри (через кому): ", required: false);
            if (!string.IsNullOrEmpty(genresInput))
                artist.Genres = genresInput.Split(',').Select(g => g.Trim()).ToList();

            // ✅ Пункт 7: обробка дублікату виконавця
            if (!_collection.AddArtist(artist))
                InputHelper.PrintError($"Виконавець «{artist.Name}» вже існує в колекції.");
            else
                InputHelper.PrintSuccess($"Виконавця «{artist.Name}» додано.");
        }
        catch (Exception ex) { InputHelper.PrintError(ex.Message); }
        InputHelper.WaitForKey();
    }

    private void SearchArtist()
    {
        string query = InputHelper.ReadString("  Пошуковий запит: ");
        var results = _collection.Artists.Where(a => a.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        Console.WriteLine($"\n  Знайдено: {results.Count}");
        results.ForEach(a => a.Display());
        InputHelper.WaitForKey();
    }

    private void DeleteArtist()
    {
        Console.WriteLine("\n  ── Видалити виконавця ──");
        ListArtists();

        var id = InputHelper.ReadGuid("  ID виконавця: ");
        if (id is null) { InputHelper.PrintError("Невірний ID."); InputHelper.WaitForKey(); return; }

        var artist = _collection.GetArtist(id.Value);
        if (artist is null) { InputHelper.PrintError("Виконавця не знайдено."); InputHelper.WaitForKey(); return; }

        // ✅ Пункт 8: підтвердження + попередження про каскадне видалення
        int trackCount = _collection.Tracks.Count(t =>
            t.ArtistName.Equals(artist.Name, StringComparison.OrdinalIgnoreCase));

        Console.WriteLine($"\n  Виконавець: {artist}");
        if (trackCount > 0)
            InputHelper.PrintInfo($"Увага! Разом з виконавцем буде видалено {trackCount} трек(ів).");

        if (InputHelper.ReadYesNo("  Підтвердити видалення?"))
        {
            _collection.RemoveArtist(id.Value);
            InputHelper.PrintSuccess("Виконавця видалено.");
        }
        InputHelper.WaitForKey();
    }

    private void AlbumMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n  ═══ АЛЬБОМИ ═══");
            Console.ResetColor();
            Console.WriteLine("  1. Переглянути всі");
            Console.WriteLine("  2. Додати альбом");
            Console.WriteLine("  3. Видалити альбом");
            Console.WriteLine("  0. Назад");
            Console.Write("  Вибір: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Console.WriteLine($"\n  ── Альбоми ({_collection.Albums.Count}) ──");
                    if (_collection.Albums.Count == 0) InputHelper.PrintInfo("Список порожній.");
                    else _collection.Albums.ForEach(a => a.Display());
                    InputHelper.WaitForKey(); break;
                case "2": AddAlbum(); break;
                case "3": DeleteAlbum(); break;
                case "0": back = true; break;
                default: InputHelper.PrintError("Невідома команда."); break;
            }
        }
    }

    private void AddAlbum()
    {
        Console.WriteLine("\n  ── Додати альбом ──");
        try
        {
            var album = new Album
            {
                Title = InputHelper.ReadString("  Назва альбому: "),
                ArtistName = InputHelper.ReadString("  Виконавець: "),
                Year = InputHelper.ReadInt("  Рік: ", 1900, DateTime.Now.Year + 1),
                Genre = InputHelper.ReadString("  Жанр: ")
            };
            _collection.AddAlbum(album);
            InputHelper.PrintSuccess($"Альбом «{album.Title}» додано. ID: {album.Id}");
        }
        catch (Exception ex) { InputHelper.PrintError(ex.Message); }
        InputHelper.WaitForKey();
    }

    private void DeleteAlbum()
    {
        var id = InputHelper.ReadGuid("  ID альбому: ");
        if (id is null || !_collection.RemoveAlbum(id.Value))
            InputHelper.PrintError("Альбом не знайдено.");
        else InputHelper.PrintSuccess("Альбом видалено.");
        InputHelper.WaitForKey();
    }

    private void PlaylistMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("\n  ═══ ПЛЕЙЛИСТИ ═══");
            Console.ResetColor();
            Console.WriteLine("  1. Переглянути всі плейлисти");
            Console.WriteLine("  2. Створити плейлист");
            Console.WriteLine("  3. Додати трек до плейлиста");
            Console.WriteLine("  4. Видалити трек з плейлиста");
            Console.WriteLine("  5. Перемішати плейлист");
            Console.WriteLine("  6. Переглянути треки плейлиста");
            Console.WriteLine("  7. Видалити плейлист");
            Console.WriteLine("  0. Назад");
            Console.Write("  Вибір: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Console.WriteLine($"\n  Плейлисти ({_collection.Playlists.Count}):");
                    _collection.Playlists.ForEach(p => p.Display());
                    InputHelper.WaitForKey(); break;
                case "2": CreatePlaylist(); break;
                case "3": AddTrackToPlaylist(); break;
                case "4": RemoveTrackFromPlaylist(); break;
                case "5": ShufflePlaylist(); break;
                case "6": ViewPlaylistTracks(); break;
                case "7": DeletePlaylist(); break;
                case "0": back = true; break;
                default: InputHelper.PrintError("Невідома команда."); break;
            }
        }
    }

    private void CreatePlaylist()
    {
        Console.WriteLine("\n  ── Створити плейлист ──");
        try
        {
            var pl = new Playlist
            {
                Title = InputHelper.ReadString("  Назва плейлиста: "),
                Description = InputHelper.ReadString("  Опис: ", required: false),
                Genre = InputHelper.ReadString("  Жанр (загальний): ", required: false),
                Year = DateTime.Now.Year
            };
            _collection.AddPlaylist(pl);
            InputHelper.PrintSuccess($"Плейлист «{pl.Title}» створено. ID: {pl.Id}");
        }
        catch (Exception ex) { InputHelper.PrintError(ex.Message); }
        InputHelper.WaitForKey();
    }

    private void AddTrackToPlaylist()
    {
        var plId = InputHelper.ReadGuid("  ID плейлиста: ");
        var pl = plId.HasValue ? _collection.GetPlaylist(plId.Value) : null;
        if (pl is null) { InputHelper.PrintError("Плейлист не знайдено."); InputHelper.WaitForKey(); return; }

        var trackId = InputHelper.ReadGuid("  ID треку: ");
        if (!trackId.HasValue || _collection.GetTrack(trackId.Value) is null)
        {
            // ✅ Пункт 2: виправлено друкарську помилку "Trem" → "Трек"
            InputHelper.PrintError("Трек не знайдено.");
            InputHelper.WaitForKey();
            return;
        }

        pl.AddTrack(trackId.Value);
        InputHelper.PrintSuccess("Трек додано до плейлиста.");
        InputHelper.WaitForKey();
    }

    private void RemoveTrackFromPlaylist()
    {
        var plId = InputHelper.ReadGuid("  ID плейлиста: ");
        var pl = plId.HasValue ? _collection.GetPlaylist(plId.Value) : null;
        if (pl is null) { InputHelper.PrintError("Плейлист не знайдено."); InputHelper.WaitForKey(); return; }

        var trackId = InputHelper.ReadGuid("  ID треку: ");
        if (trackId.HasValue) pl.RemoveTrack(trackId.Value);
        InputHelper.PrintSuccess("Трек видалено з плейлиста.");
        InputHelper.WaitForKey();
    }

    private void ShufflePlaylist()
    {
        var plId = InputHelper.ReadGuid("  ID плейлиста: ");
        var pl = plId.HasValue ? _collection.GetPlaylist(plId.Value) : null;
        if (pl is null) { InputHelper.PrintError("Плейлист не знайдено."); InputHelper.WaitForKey(); return; }
        pl.Shuffle();
        InputHelper.PrintSuccess("Плейлист перемішано.");
        InputHelper.WaitForKey();
    }

    private void ViewPlaylistTracks()
    {
        var plId = InputHelper.ReadGuid("  ID плейлиста: ");
        var pl = plId.HasValue ? _collection.GetPlaylist(plId.Value) : null;
        if (pl is null) { InputHelper.PrintError("Плейлист не знайдено."); InputHelper.WaitForKey(); return; }

        Console.WriteLine($"\n  Плейлист: {pl.Title}");
        var tracks = pl.TrackIds.Select(id => _collection.GetTrack(id)).Where(t => t is not null).Cast<Track>().ToList();
        ListTracks(tracks, pl.Title);
        InputHelper.WaitForKey();
    }

    private void DeletePlaylist()
    {
        var id = InputHelper.ReadGuid("  ID плейлиста: ");
        if (id is null || !_collection.RemovePlaylist(id.Value))
            InputHelper.PrintError("Плейлист не знайдено.");
        else InputHelper.PrintSuccess("Плейлист видалено.");
        InputHelper.WaitForKey();
    }

    // ✅ Пункт 4: async методи збереження/завантаження
    private async Task SaveCollectionAsync()
    {
        try
        {
            await _repo.SaveAsync(_collection, SavePath);
            InputHelper.PrintSuccess($"Колекцію збережено у «{SavePath}».");
        }
        catch (Exception ex) { InputHelper.PrintError("Помилка збереження: " + ex.Message); }
    }

    private async Task LoadCollectionAsync()
    {
        try
        {
            if (!File.Exists(SavePath)) { InputHelper.PrintError($"Файл «{SavePath}» не знайдено."); return; }

            var loaded = await _repo.LoadAsync(SavePath);
            _collection.Tracks.Clear(); _collection.Tracks.AddRange(loaded.Tracks);
            _collection.Artists.Clear(); _collection.Artists.AddRange(loaded.Artists);
            _collection.Albums.Clear(); _collection.Albums.AddRange(loaded.Albums);
            _collection.Playlists.Clear(); _collection.Playlists.AddRange(loaded.Playlists);

            InputHelper.PrintSuccess($"Завантажено: {loaded.Tracks.Count} треків, {loaded.Artists.Count} виконавців.");
        }
        catch (Exception ex) { InputHelper.PrintError("Помилка завантаження: " + ex.Message); }
    }

    private async Task AutoLoadAsync()
    {
        if (File.Exists(SavePath))
        {
            await LoadCollectionAsync();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  Автоматично завантажено «{SavePath}».");
            Console.ResetColor();
        }
    }

    private async Task ExitAppAsync()
    {
        if (InputHelper.ReadYesNo("  Зберегти колекцію перед виходом?"))
            await SaveCollectionAsync();
        InputHelper.PrintSuccess("До побачення! 🎵");
        _running = false;
    }

    private static void PrintBanner()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
  ███╗   ███╗██╗   ██╗███████╗██╗ ██████╗
  ████╗ ████║██║   ██║██╔════╝██║██╔════╝
  ██╔████╔██║██║   ██║███████╗██║██║
  ██║╚██╔╝██║██║   ██║╚════██║██║██║
  ██║ ╚═╝ ██║╚██████╔╝███████║██║╚██████╗
  ╚═╝     ╚═╝ ╚═════╝ ╚══════╝╚═╝ ╚═════╝
       Менеджер музичної колекції
            ");
        Console.ResetColor();
    }
}

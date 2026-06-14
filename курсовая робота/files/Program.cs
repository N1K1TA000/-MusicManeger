using MusicManager.Data;
using MusicManager.UI;

// Створюємо центральне хранилище даних в пам'яті
var collection = new MusicCollection();

// ✅ Пункт 4: запускаємо меню асинхронно
var menu = new ConsoleMenu(collection);
await menu.RunAsync();

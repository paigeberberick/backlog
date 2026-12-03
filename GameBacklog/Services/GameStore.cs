using System.Collections.ObjectModel;
using System.Text.Json;
using GameBacklog.Models;

namespace GameBacklog.Services;

// Shared by every page (singleton). Saves to a JSON file so data
// survives closing and reopening the app.
public class GameStore
{
    private static string FilePath =>
        Path.Combine(FileSystem.AppDataDirectory, "games.json");

    public ObservableCollection<Game> Games { get; } = new();

    public GameStore()
    {
        Load();
    }

    public bool Exists(string name) =>
        Games.Any(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public void Add(string name)
    {
        Games.Add(new Game { Name = name });
        Save();
    }

    public void Remove(Game game)
    {
        Games.Remove(game);
        Save();
    }

    // Pages call this after they change a game's missions or collectables.
    public void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(Games));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Save failed: {ex.Message}");
        }
    }

    private void Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var saved = JsonSerializer.Deserialize<List<Game>>(File.ReadAllText(FilePath));
                if (saved != null)
                {
                    foreach (var g in saved) Games.Add(g);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Load failed: {ex.Message}");
        }

        // First run (or unreadable file): start with a sample game.
        Games.Add(new Game { Name = "Fallout 4" });
    }
}

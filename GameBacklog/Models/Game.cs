using System.Collections.ObjectModel;
namespace GameBacklog.Models;

// data class where each game owns its own lists

public class Game
{
    // unique ID so two games can be told apart even if they somehow share a name
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";

    public ObservableCollection<Mission> Missions { get; set; } = new();

    public ObservableCollection<Collectable> Collectables { get; set; } = new();

    public ObservableCollection<Guide> Guides { get; set; } = new();

    public ObservableCollection<Mod> Mods { get; set; } = new();
}

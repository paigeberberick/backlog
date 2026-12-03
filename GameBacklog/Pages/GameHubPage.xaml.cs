using GameBacklog.Models;

namespace GameBacklog.Pages;

// receives the chosen game from shell navigation
[QueryProperty(nameof(Game), "Game")]
public partial class GameHubPage : ContentPage
{
    // the game this hub belongs to
    private Game? _game;
    public Game? Game
    {
        get => _game;
        set { _game = value; OnPropertyChanged(); }
    }

    public GameHubPage()
    {
        InitializeComponent();
    }

    // opens a page by its route name and passes the same game along
    private Task Go(string route) =>
        Shell.Current.GoToAsync(route, new Dictionary<string, object> { ["Game"] = Game! });

    // one handler per button on the hub
    private async void OnProgress(object? s, EventArgs e) => await Go(nameof(ProgressPage));
    private async void OnGuides(object? s, EventArgs e) => await Go(nameof(GuidesPage));
    private async void OnCollectables(object? s, EventArgs e) => await Go(nameof(CollectablesPage));
    private async void OnMods(object? s, EventArgs e) => await Go(nameof(ModsPage));
}

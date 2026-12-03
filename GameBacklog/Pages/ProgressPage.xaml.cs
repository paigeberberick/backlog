using GameBacklog.Models;
using GameBacklog.Services;

namespace GameBacklog.Pages;

// receives the chosen game from shell navigation
[QueryProperty(nameof(Game), "Game")]
public partial class ProgressPage : ContentPage
{
    private readonly GameStore _store;

    private Game? _game;
    public Game? Game
    {
        get => _game;
        set { _game = value; OnPropertyChanged(); }
    }

    public ProgressPage(GameStore store)
    {
        InitializeComponent();
        _store = store;
    }

    // validates the title then adds a new mission
    private void OnAddClicked(object? sender, EventArgs e)
    {
        if (Game is null) return;

        string title = (TitleEntry.Text ?? "").Trim();

        if (title.Length == 0)
        {
            ShowError("Please enter a mission or milestone.");
            return;
        }

        if (Game.Missions.Any(m => m.Title.Equals(title, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError("That mission is already logged.");
            return;
        }

        Game.Missions.Add(new Mission { Title = title, IsSideQuest = SideQuestCheck.IsChecked });
        _store.Save();

        TitleEntry.Text = "";
        SideQuestCheck.IsChecked = false;
        ErrorLabel.IsVisible = false;
    }

    // moves the mission to its next status
    private void OnStatusClicked(object? sender, EventArgs e)
    {
        // binding context is the mission for this row
        if (sender is Button { BindingContext: Mission mission })
        {
            mission.NextStatus();
            _store.Save();
        }
    }

    // removes the mission
    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (Game is not null && sender is Button { BindingContext: Mission mission })
        {
            Game.Missions.Remove(mission);
            _store.Save();
        }
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
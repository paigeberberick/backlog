using GameBacklog.Models;
using GameBacklog.Services;

namespace GameBacklog.Pages;

public partial class MenuPage : ContentPage
{

    private readonly GameStore _store;

    public MenuPage(GameStore store)
    {
        InitializeComponent();
        _store = store;

        GamesView.ItemsSource = _store.Games;
    }

    private void OnAddClicked(object? sender, EventArgs e)
    {
        string name = (NewGameEntry.Text ?? "").Trim();

        if (name.Length == 0)
            ShowError("Please enter a game name.");

        else if (_store.Exists(name))
            ShowError("That game is already in your list.");
        else
        {
            _store.Add(name);
            NewGameEntry.Text = "";
            ErrorLabel.IsVisible = false;
        }
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    { 
        if (sender is Button { BindingContext: Game game })
            _store.Remove(game);
    }

    private async void OnOpenClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Game game }) return;

        await Shell.Current.GoToAsync(nameof(GameHubPage),
            new Dictionary<string, object> { ["Game"] = game });
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
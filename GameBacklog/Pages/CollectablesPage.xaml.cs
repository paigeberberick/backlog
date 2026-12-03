using GameBacklog.Models;
using GameBacklog.Services;

namespace GameBacklog.Pages;

// receives the chosen game from shell navigation
[QueryProperty(nameof(Game), "Game")]
public partial class CollectablesPage : ContentPage
{
    // shared data manager used to save changes
    private readonly GameStore _store;

    // the game this page is showing collectables for
    private Game? _game;
    public Game? Game
    {
        get => _game;
        set { _game = value; OnPropertyChanged(); }
    }

    public CollectablesPage(GameStore store)
    {
        InitializeComponent();
        _store = store;
    }

    // validates the inputs then adds a new collectable
    private void OnAddClicked(object? sender, EventArgs e)
    {
        if (Game is null) return;

        string name = (NameEntry.Text ?? "").Trim();

        if (name.Length == 0)
        {
            ShowError("Please enter a collectable name.");
            return;
        }
        if (!int.TryParse(TotalEntry.Text, out int total))
        {
            ShowError("Total must be a whole number.");
            return;
        }
        if (total < 1 || total > 99999)
        {
            ShowError("Total must be between 1 and 99999.");
            return;
        }
        if (Game.Collectables.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError("You already track that collectable.");
            return;
        }

        Game.Collectables.Add(new Collectable { Name = name, Total = total, Found = 0 });
        _store.Save();

        NameEntry.Text = "";
        TotalEntry.Text = "";
        ErrorLabel.IsVisible = false;
    }

    // adds one to the found count
    private void OnPlusClicked(object? sender, EventArgs e)
    {
        // binding context is the collectable for this row
        if (sender is Button { BindingContext: Collectable c })
        {
            c.Increment();
            _store.Save();
        }
    }

    // removes one from the found count
    private void OnMinusClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Collectable c })
        {
            c.Decrement();
            _store.Save();
        }
    }

    // removes the collectable from the game
    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (Game is not null && sender is Button { BindingContext: Collectable c })
        {
            Game.Collectables.Remove(c);
            _store.Save();
        }
    }

    // shows a red message under the inputs
    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
using System.Globalization;
using GameBacklog.Models;
using GameBacklog.Services;

namespace GameBacklog.Pages;

[QueryProperty(nameof(Game), "Game")]
public partial class ModsPage : ContentPage
{
    private readonly GameStore _store;

    // largest size allowed in kb and kept under the int limit
    private const long MaxKb = 1_000_000_000;

    // the game this page is showing mods for
    private Game? _game;
    public Game? Game
    {
        get => _game;
        set
        {
            _game = value;
            OnPropertyChanged();
            UpdateSummary();
        }
    }

    public ModsPage(GameStore store)
    {
        InitializeComponent();
        _store = store;

        UnitPicker.ItemsSource = new List<string> { "KB", "MB", "GB" };
        UnitPicker.SelectedIndex = 1;
    }

    // validates the inputs then adds a new mod
    private void OnAddClicked(object? sender, EventArgs e)
    {
        if (Game is null) return;

        string name = (NameEntry.Text ?? "").Trim();

        if (name.Length == 0)
        {
            ShowError("Please enter a mod name.");
            return;
        }

        if (!double.TryParse(SizeEntry.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out double amount)
            || !double.IsFinite(amount))
        {
            ShowError("Size must be a number.");
            return;
        }
        if (amount <= 0)
        {
            ShowError("Size must be greater than 0.");
            return;
        }

        // converts the chosen unit into kb since sizes are always stored in kb
        long multiplier = UnitPicker.SelectedIndex switch
        {
            1 => 1024L,           // mb
            2 => 1024L * 1024L,   // gb
            _ => 1L               // kb
        };

        double exactKb = amount * multiplier;

        if (exactKb > MaxKb)
        {
            ShowError("That size is too large.");
            return;
        }

        // rounds to a whole number of kb
        int sizeKb = (int)Math.Round(exactKb);

        if (sizeKb < 1)
        {
            ShowError("Size must be at least 1 KB.");
            return;
        }
        if (Game.Mods.Any(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError("You already track a mod with that name.");
            return;
        }

        Game.Mods.Add(new Mod { Name = name, SizeKb = sizeKb, IsInstalled = false });
        _store.Save();
        UpdateSummary();

        // the dropdown keeps its choice
        NameEntry.Text = "";
        SizeEntry.Text = "";
        ErrorLabel.IsVisible = false;
    }

    // flips the mod between installed and not installed
    private void OnInstallClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Mod mod })
        {
            mod.IsInstalled = !mod.IsInstalled;
            _store.Save();
            UpdateSummary();
        }
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (Game is not null && sender is Button { BindingContext: Mod mod })
        {
            Game.Mods.Remove(mod);
            _store.Save();
            UpdateSummary();
        }
    }

    private void UpdateSummary()
    {
        if (Game is null)
        {
            SummaryLabel.Text = "";
            return;
        }

        var installed = Game.Mods.Where(m => m.IsInstalled).ToList();

        long totalKb = installed.Sum(m => (long)m.SizeKb);

        SummaryLabel.Text =
            $"{installed.Count} of {Game.Mods.Count} installed ({Mod.FormatSize(totalKb)})";
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
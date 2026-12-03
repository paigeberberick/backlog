using GameBacklog.Models;
using GameBacklog.Services;

namespace GameBacklog.Pages;

// receives the chosen game from shell navigation
[QueryProperty(nameof(Game), "Game")]
public partial class GuidesPage : ContentPage
{
    // shared data manager used to save changes
    private readonly GameStore _store;

    // the game this page is showing guides for
    private Game? _game;
    public Game? Game
    {
        get => _game;
        set { _game = value; OnPropertyChanged(); }
    }

    public GuidesPage(GameStore store)
    {
        InitializeComponent();
        _store = store;
    }

    // validates the inputs then adds a new guide
    private void OnAddClicked(object? sender, EventArgs e)
    {
        if (Game is null) return;

        string title = (TitleEntry.Text ?? "").Trim();
        string topic = (TopicEntry.Text ?? "").Trim();
        string url = (UrlEntry.Text ?? "").Trim();

        // title and link are required but topic is optional
        if (title.Length == 0)
        {
            ShowError("Please enter a guide title.");
            return;
        }
        if (url.Length == 0)
        {
            ShowError("Please enter a link.");
            return;
        }

        // allow links without https at the start
        if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            url = "https://" + url;

        // only youtube links are accepted
        if (!IsYouTubeLink(url))
        {
            ShowError("Please enter a valid YouTube link (youtube.com or youtu.be).");
            return;
        }
        // no duplicate links
        if (Game.Guides.Any(g => g.Url.Equals(url, StringComparison.OrdinalIgnoreCase)))
        {
            ShowError("That link is already saved.");
            return;
        }

        Game.Guides.Add(new Guide { Title = title, Topic = topic, Url = url });
        _store.Save();

        TitleEntry.Text = "";
        TopicEntry.Text = "";
        UrlEntry.Text = "";
        ErrorLabel.IsVisible = false;
    }

    // checks the link is a real address on youtube
    private static bool IsYouTubeLink(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)) return false;

        string host = uri.Host.ToLowerInvariant();
        return host == "youtu.be" || host == "youtube.com" || host.EndsWith(".youtube.com");
    }

    // opens the guide in the browser
    private async void OnOpenClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Guide guide }) return;

        try
        {
            await Launcher.Default.OpenAsync(new Uri(guide.Url));
        }
        catch (Exception)
        {
            ShowError("Couldn't open that link.");
        }
    }

    // removes the guide from the game
    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (Game is not null && sender is Button { BindingContext: Guide guide })
        {
            Game.Guides.Remove(guide);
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

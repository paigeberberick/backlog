using GameBacklog.Pages;

namespace GameBacklog;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pushed pages get an automatic Back button = navigation both ways.
        Routing.RegisterRoute(nameof(GameHubPage), typeof(GameHubPage));
        Routing.RegisterRoute(nameof(ProgressPage), typeof(ProgressPage));
        Routing.RegisterRoute(nameof(GuidesPage), typeof(GuidesPage));
        Routing.RegisterRoute(nameof(CollectablesPage), typeof(CollectablesPage));
        Routing.RegisterRoute(nameof(ModsPage), typeof(ModsPage));
    }
}

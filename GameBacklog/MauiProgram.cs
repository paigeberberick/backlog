using GameBacklog.Pages;
using GameBacklog.Services;
using Microsoft.Extensions.Logging;

namespace GameBacklog;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Shared data
        builder.Services.AddSingleton<GameStore>();

        // Pages
        builder.Services.AddTransient<MenuPage>();
        builder.Services.AddTransient<GameHubPage>();
        builder.Services.AddTransient<ProgressPage>();
        builder.Services.AddTransient<GuidesPage>();
        builder.Services.AddTransient<CollectablesPage>();
        builder.Services.AddTransient<ModsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}

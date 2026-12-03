using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace GameBacklog.Models;

public class Mod : INotifyPropertyChanged
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = "";

    public int SizeKb { get; set; }

    private bool _isInstalled;

    // whether the mod is currently installed
    public bool IsInstalled
    {
        get => _isInstalled;
        set
        {
            if (_isInstalled == value) return;
            _isInstalled = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(InstalledText));
        }
    }

    [JsonIgnore] public string SizeText => FormatSize(SizeKb);

    [JsonIgnore] public string InstalledText => IsInstalled ? "✅ Installed" : "❌ Not installed";


    public static string FormatSize(long kb)
    {
        const long KbPerMb = 1024;
        const long KbPerGb = 1024 * 1024;

        if (kb >= KbPerGb)
            return $"{kb / (double)KbPerGb:0.#} GB";
        if (kb >= KbPerMb)
            return $"{kb / (double)KbPerMb:0.#} MB";
        return $"{kb} KB";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
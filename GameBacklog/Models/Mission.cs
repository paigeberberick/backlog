using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace GameBacklog.Models;

// three states a mission can be in
// stored as numbers: InProgress = 0, Finished = 1, Failed = 2
public enum MissionStatus { InProgress, Finished, Failed }

public class Mission : INotifyPropertyChanged
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = "";

    public bool IsSideQuest { get; set; }

    private MissionStatus _status = MissionStatus.InProgress;

    // the missions current status
    public MissionStatus Status
    {
        get => _status;
        set
        {
            if (_status == value) return;
            _status = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StatusText));
        }
    }

    [JsonIgnore]
    public string TypeText => IsSideQuest ? "Side quest" : "Main quest";

  
    [JsonIgnore]
    public string StatusText => Status switch
    {
        MissionStatus.Finished => "✅ Finished",
        MissionStatus.Failed => "❌ Failed",
        _ => "⏳ In progress"
    };

    public void NextStatus() =>
        Status = (MissionStatus)(((int)Status + 1) % 3);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

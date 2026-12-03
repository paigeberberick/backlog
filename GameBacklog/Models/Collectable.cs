using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace GameBacklog.Models;

// INotifyPropertyChanged is what makes the screen update itself when Found or Total changes
public class Collectable : INotifyPropertyChanged
{
    // unique ID so each collectable can be told apart, even if names match
    public Guid Id { get; set; } = Guid.NewGuid();

    // what the collectable is called, starts empty string 
    public string Name { get; set; } = "";

    //the actual stored value for Total
    private int _total;

    // how many of this collectable exist in the game (e.g. 30)
    public int Total
    {
        get => _total;
        set
        {
            _total = value;
            OnPropertyChanged();   // Tell the screen "Total" changed
            RefreshText();         // Also tell it the text labels built from Total changed
        }
    }

    //the actual stored value for Found
    private int _found;

    // How many the player has found so far (e.g. 22).
    public int Found
    {
        get => _found;
        set
        {
            _found = value;
            OnPropertyChanged();
            RefreshText();
        }
    }

    // display text like "22/30" calculated from Found and Total,
    //[JsonIgnore] keeps it out of the save file (it gets rebuilt when loaded).
    [JsonIgnore] public string ProgressText => $"{Found}/{Total}";

    // display text for how mant are left, with Math.Max getting rid of of negative numbrers
    [JsonIgnore] public string LeftText => $"{Math.Max(Total - Found, 0)} left";

    // adds one to found if not at max
    public void Increment() { if (Found < Total) Found++; }

    // subracts one if not at zero
    public void Decrement() { if (Found > 0) Found--; }

    private void RefreshText()
    {
        OnPropertyChanged(nameof(ProgressText));
        OnPropertyChanged(nameof(LeftText));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
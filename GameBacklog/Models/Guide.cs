using System.Text.Json.Serialization;

namespace GameBacklog.Models;

public class Guide
{

    public Guid Id { get; set; } = Guid.NewGuid();

    //guide name as the user typed it
    public string Title { get; set; } = "";

    // What the guide is for (optional)
    public string Topic { get; set; } = "";

    //youtube link specifically, does not work with other links
    public string Url { get; set; } = "";

    [JsonIgnore]
    public string TopicText => string.IsNullOrWhiteSpace(Topic) ? "General guide" : $"For: {Topic}";
}
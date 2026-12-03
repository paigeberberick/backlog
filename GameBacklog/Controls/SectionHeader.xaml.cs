namespace GameBacklog.Controls;

// Content view for all sections
public partial class SectionHeader : ContentView
{
    public static readonly BindableProperty IconProperty =
        BindableProperty.Create(nameof(Icon), typeof(string), typeof(SectionHeader), "");
    public static readonly BindableProperty GameNameProperty =
        BindableProperty.Create(nameof(GameName), typeof(string), typeof(SectionHeader), "");
    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(nameof(Description), typeof(string), typeof(SectionHeader), "");

    public string Icon { get => (string)GetValue(IconProperty); set => SetValue(IconProperty, value); }
    public string GameName { get => (string)GetValue(GameNameProperty); set => SetValue(GameNameProperty, value); }
    public string Description { get => (string)GetValue(DescriptionProperty); set => SetValue(DescriptionProperty, value); }

    public SectionHeader()
    {
        InitializeComponent();
    }
}

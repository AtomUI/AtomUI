using AtomUI.Desktop.Controls;
using Avalonia.Interactivity;
using AvatarControl = AtomUI.Controls.Avatar;
using ButtonControl = AtomUI.Desktop.Controls.Button;

namespace AtomUIGallery.ShowCases.Avatar;

public partial class AvatarShowCase : GalleryReactiveUserControl<AvatarViewModel>
{
    public const string LanguageId = nameof(AvatarShowCase);

    public AvatarShowCase()
    {
        InitializeComponent();
    }

    private void HandleAddMember(object? sender, RoutedEventArgs e)
    {
        if (sender is ButtonControl { CommandParameter: AvatarGroup group })
        {
            group.Children.Add(new AvatarControl { Text = ((char)('A' + group.Children.Count % 26)).ToString() });
        }
    }

    private void HandleRemoveMember(object? sender, RoutedEventArgs e)
    {
        if (sender is ButtonControl { CommandParameter: AvatarGroup group } && group.Children.Count > 0)
        {
            group.Children.RemoveAt(group.Children.Count - 1);
        }
    }
}

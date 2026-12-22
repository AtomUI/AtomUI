using AtomUIGallery.Workspace.Views;
using Avalonia;

namespace AtomUIGallery;

public abstract partial class BaseGalleryApplication : Application
{
    public BaseGalleryApplication()
    {
        Avalonia.Markup.Xaml.AvaloniaXamlLoader.Load(this);
    }

    protected WorkspaceWindow CreateWorkspaceWindow()
    {
        return new WorkspaceWindow();
    }
}

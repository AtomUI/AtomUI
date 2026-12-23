using AtomUI.GalleryKit.Desktop.SourceCode;
using Avalonia;
using Avalonia.Controls;

namespace AtomUIGallery.Workspace.Views;

internal sealed partial class ExampleSource : UserControl
{
    public ExampleSource()
    {
        InitializeComponent();
    }

    public ShowCaseCodeSnippetKey Key { get; private set; }

    public void SetSnippets(ShowCaseCodeSnippetKey key, IReadOnlyList<ShowCaseCodeSnippet> snippets)
    {
        Key = key;
        Missing.IsVisible = snippets.Count == 0;
        Heading.IsVisible = snippets.Count > 0;
        Language.IsVisible = snippets.Count == 1;
        Files.IsVisible = snippets.Count > 1;
        Files.ItemsSource = snippets;
        Files.SelectedIndex = snippets.Count == 0 ? -1 : 0;
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        Files.SelectionChanged += HandleFileChanged;
        ShowSnippet();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Files.SelectionChanged -= HandleFileChanged;
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleFileChanged(object? sender, SelectionChangedEventArgs args) => ShowSnippet();

    private void ShowSnippet()
    {
        if (Files.SelectedItem is ShowCaseCodeSnippet file)
        {
            Language.Text = file.TabTitle;
            FileName.Text = System.IO.Path.GetFileName(file.SourceFilePath);
            Viewer.Height = Math.Clamp(file.Text.Count(c => c == '\n') * 20 + 56, 156, 400);
        }
    }
}

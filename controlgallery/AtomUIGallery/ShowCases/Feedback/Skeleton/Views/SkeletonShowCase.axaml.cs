using AtomUI;
using AtomUI.Controls;
using AtomUI.Desktop.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace AtomUIGallery.ShowCases.Skeleton;

/// <summary>
/// Demonstrates loading, placeholder geometry and semantic styles for skeletons.
/// </summary>
public partial class SkeletonShowCase : GalleryReactiveUserControl<SkeletonViewModel>
{
    /// <summary>
    /// Catalog identifier used to resolve text on this page.
    /// </summary>
    public const string LanguageId = nameof(SkeletonShowCase);

    private IDisposable? _loadingTimer;

    public SkeletonShowCase()
    {
        InitializeComponent();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _loadingTimer?.Dispose();
        _loadingTimer = null;
        if (DataContext is SkeletonViewModel viewModel)
        {
            viewModel.SkeletonLoading = false;
        }
        base.OnDetachedFromVisualTree(e);
    }

    private void HandleSizeTypeChanged(object? sender, OptionCheckedChangedEventArgs e)
    {
        if (DataContext is SkeletonViewModel viewModel)
        {
            viewModel.SkeletonButtonAndInputSizeType = e.Index switch
            {
                0 => CustomizableSizeType.Middle,
                1 => CustomizableSizeType.Large,
                2 => CustomizableSizeType.Small,
                _ => viewModel.SkeletonButtonAndInputSizeType
            };
        }
    }

    private void HandleButtonShapeChanged(object? sender, OptionCheckedChangedEventArgs e)
    {
        if (DataContext is SkeletonViewModel viewModel)
        {
            viewModel.SkeletonButtonShape = e.Index switch
            {
                0 => SkeletonButtonShape.Square,
                1 => SkeletonButtonShape.Round,
                2 => SkeletonButtonShape.Circle,
                _ => viewModel.SkeletonButtonShape
            };
        }
    }

    private void HandleButtonAvatarChanged(object? sender, OptionCheckedChangedEventArgs e)
    {
        if (DataContext is SkeletonViewModel viewModel && e.Index >= 0)
        {
            viewModel.SkeletonAvatarShape = e.Index == 0 ? AvatarShape.Square : AvatarShape.Circle;
        }
    }

    private void HandleSkeletonElementChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is not AtomUI.Desktop.Controls.Segmented segmented || segmented.SelectedIndex < 0)
        {
            return;
        }

        var preview = segmented.GetVisualAncestors().OfType<SemanticPartPreview>().FirstOrDefault();
        if (preview is null)
        {
            return;
        }

        var previewHost = preview.PreviewContent?
                               .GetVisualDescendants()
                               .OfType<Avalonia.Controls.Grid>()
                               .FirstOrDefault(static control => control.Name == "SkeletonElementPreviewHost");
        if (previewHost is null)
        {
            return;
        }

        Control? owner = segmented.SelectedIndex switch
        {
            0 => new SkeletonAvatar { HorizontalAlignment = HorizontalAlignment.Left },
            1 => new SkeletonButton(),
            2 => new SkeletonInput(),
            3 => new SkeletonImage { HorizontalAlignment = HorizontalAlignment.Left },
            4 => new SkeletonNode { HorizontalAlignment = HorizontalAlignment.Left },
            _ => null
        };
        if (owner is null)
        {
            return;
        }

        previewHost.Children.Clear();
        previewHost.Children.Add(owner);
        preview.SemanticOwner = owner;
        preview.SemanticOwnerType = owner.GetType();
    }

    private void HandleLoadingButtonClicked(object? sender, RoutedEventArgs e)
    {
        if (DataContext is SkeletonViewModel viewModel)
        {
            _loadingTimer?.Dispose();
            viewModel.SkeletonLoading = true;
            _loadingTimer = DispatcherTimer.RunOnce(() =>
            {
                _loadingTimer = null;
                viewModel.SkeletonLoading = false;
            }, TimeSpan.FromSeconds(3));
        }
    }
}

using System.Reactive.Disposables;
using AtomUI.Controls;
using AtomUI.Data;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using NativeWindow = Avalonia.Controls.Window;

namespace AtomUI.Desktop.Controls;

// One session owns the display tracker, viewer and cross-root subscriptions for either presentation.
internal sealed class ImagePreviewSession : IDisposable
{
    private readonly AbstractImagePreviewer _owner;
    private readonly TopLevel _topLevel;
    private readonly InputElement? _previousFocus;
    private readonly ImagePreviewDisplayTracker _display;
    private readonly CompositeDisposable _bindings = new();
    private readonly Panel? _overlayLayer;
    private readonly ImageViewer _viewer = new() { Name = "PART_ImageViewer" };

    internal Control Root { get; }
    internal bool IsClosing { get; set; }

    internal ImagePreviewSession(AbstractImagePreviewer owner, TopLevel topLevel)
    {
        _owner = owner;
        _topLevel = topLevel;
        _previousFocus = topLevel.FocusManager?.GetFocusedElement() as InputElement ?? owner;
        _display = new ImagePreviewDisplayTracker(
            () => owner.ImageSwitchMode, UpdateDisplay, () => owner.LatestLoadedFullEntry);
        if (RuntimePlatform.Features.SupportsNativeWindow)
        {
            Root = new ImagePreviewerDialog(this, _viewer)
            {
                Content = new Panel
                {
                    Classes = { ImagePreviewerSemanticParts.PopupRootClass },
                    Children = { _viewer }
                }
            };
        }
        else
        {
            _overlayLayer = OverlayLayerResolver.ResolveOverlayLayer(owner, topLevel, nameof(ImagePreviewer));
            Root = new ImagePreviewerOverlayHost(this, topLevel) { Content = _viewer };
        }
    }

    internal void Show()
    {
        ((ISetLogicalParent)Root).SetParent(_owner);
        // Both the host and its Content live outside the owner's template. Bind directly to the
        // session's viewer to avoid an intermediate set of properties on each host.
        _bindings.Add(Root.Bind(ThemeVariantScope.ActualThemeVariantProperty,
            _owner.GetBindingObservable(ThemeVariantScope.ActualThemeVariantProperty)));
        _bindings.Add(Root.Bind(Visual.FlowDirectionProperty, _owner.GetObservable(Visual.FlowDirectionProperty)));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.IsImageMovableProperty, _viewer));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.ImageScaleStepProperty, _viewer, ImageViewer.ScaleStepProperty));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.ImageMinScaleProperty, _viewer, ImageViewer.MinScaleProperty));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.ImageMaxScaleProperty, _viewer, ImageViewer.MaxScaleProperty));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.IsWheelZoomEnabledProperty, _viewer));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.IsMotionEnabledProperty, _viewer));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.LoadingContentProperty, _viewer, ImageViewer.LoadingContentProperty));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.LoadingContentTemplateProperty, _viewer, ImageViewer.LoadingContentTemplateProperty));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.ErrorContentProperty, _viewer, ImageViewer.ErrorContentProperty));
        _bindings.Add(BindUtils.RelayBind(_owner, AbstractImagePreviewer.ErrorContentTemplateProperty, _viewer, ImageViewer.ErrorContentTemplateProperty));
        _viewer.PreviewChanged += HandlePreviewChanged;
        Root.AddHandler(InputElement.KeyDownEvent, HandleKeyDown, RoutingStrategies.Tunnel);
        Root.AddHandler(ImageViewer.PreviousRequestEvent, HandlePrevious);
        Root.AddHandler(ImageViewer.NextRequestEvent, HandleNext);
        Root.AddHandler(ImagePreviewBaseToolbar.PreviousRequestEvent, HandlePrevious);
        Root.AddHandler(ImagePreviewBaseToolbar.NextRequestEvent, HandleNext);
        Root.AddHandler(ImagePreviewBaseToolbar.ScaleUpRequestEvent, HandleTransform);
        Root.AddHandler(ImagePreviewBaseToolbar.ScaleDownRequestEvent, HandleTransform);
        Root.AddHandler(ImagePreviewBaseToolbar.RotateLeftRequestEvent, HandleTransform);
        Root.AddHandler(ImagePreviewBaseToolbar.RotateRightRequestEvent, HandleTransform);
        Root.AddHandler(ImagePreviewBaseToolbar.HorizontalFlipRequestEvent, HandleTransform);
        Root.AddHandler(ImagePreviewBaseToolbar.VerticalFlipRequestEvent, HandleTransform);
        Root.AddHandler(ImagePreviewBaseToolbar.FitToWindowRequestEvent, HandleTransform);

        if (Root is ImagePreviewerDialog dialog)
        {
            _bindings.Add(_viewer.Bind(TemplatedControl.BackgroundProperty, dialog.GetObservable(TemplatedControl.BackgroundProperty)));
            _bindings.Add(dialog.Bind(NativeWindow.TopmostProperty, _owner.GetObservable(AbstractImagePreviewer.IsDialogTopmostProperty)));
            dialog.TemplateApplied += HandleTemplateApplied;
            dialog.PrepareStartupBounds(_topLevel);
            var parent = _topLevel as NativeWindow;
            if (parent is not null)
            {
                parent.Closed += HandleParentClosed;
            }
            if (_owner.IsDialogModal && parent is not null)
            {
                _ = dialog.ShowDialog(parent);
            }
            else if (parent is { IsVisible: true } &&
                     OperatingSystem.IsLinux() &&
                     AbstractLinuxWindowChromeManager.IsWayland(dialog))
            {
                // Wayland ignores absolute positions. The compositor needs a mapped parent to choose the output.
                dialog.Show(parent);
            }
            else
            {
                dialog.Show();
            }
        }
        else if (_overlayLayer is not null)
        {
            UpdateBounds();
            _overlayLayer.SizeChanged += HandleLayerSizeChanged;
            _overlayLayer.Children.Add(Root);
        }
        _viewer.Focus();
    }

    internal void SetCurrentEntry(ImagePreviewEntry? entry, int index, int count)
    {
        var changed = !ReferenceEquals(_display.CurrentItem, entry);
        _viewer.Count = count;
        _viewer.CurrentIndex = index;
        _viewer.IsMultiImages = count > 1;
        _viewer.IsFirstImage = count > 0 && index == 0;
        _viewer.IsLastImage = count > 0 && index == count - 1;
        _display.SetCurrentItem(entry);
        if (changed)
        {
            _viewer.ApplyReset();
        }
        UpdateTitle();
    }

    internal void UpdateTitle()
    {
        if (Root is not ImagePreviewerDialog dialog)
        {
            return;
        }

        var title = _owner.PreviewTitle;
        if (string.IsNullOrWhiteSpace(title) && _display.CurrentItem is { } entry)
        {
            title = entry.Item.Title;
            if (string.IsNullOrWhiteSpace(title) && _owner.PreviewTitleResolver is { } resolver)
            {
                var context = new ImagePreviewTitleResolveContext(entry.Item, _viewer.CurrentIndex, _viewer.Count);
                title = resolver.ResolveTitle(in context);
            }
        }
        dialog.Title = string.IsNullOrWhiteSpace(title) ? null : title;
    }

    internal void RefreshDisplay() => _display.Refresh();

    internal void RequestClose() => _owner.RequestHostClose(this);

    internal void RestoreFocus()
    {
        if (_previousFocus?.IsAttachedToVisualTree() == true)
        {
            _previousFocus.Focus();
        }
    }

    internal void BindTitleIcon(ImagePreviewerTitleBar titleBar)
    {
        // The native window creates its title bar outside the viewer template.
        _bindings.Add(titleBar.Bind(ImagePreviewerTitleBar.IconProperty, _owner.GetObservable(AbstractImagePreviewer.PreviewTitleIconProperty)));
    }

    public void Dispose()
    {
        _viewer.PreviewChanged -= HandlePreviewChanged;
        _display.Clear();
        _display.Dispose();
        Root.RemoveHandler(InputElement.KeyDownEvent, HandleKeyDown);
        Root.RemoveHandler(ImageViewer.PreviousRequestEvent, HandlePrevious);
        Root.RemoveHandler(ImageViewer.NextRequestEvent, HandleNext);
        Root.RemoveHandler(ImagePreviewBaseToolbar.PreviousRequestEvent, HandlePrevious);
        Root.RemoveHandler(ImagePreviewBaseToolbar.NextRequestEvent, HandleNext);
        Root.RemoveHandler(ImagePreviewBaseToolbar.ScaleUpRequestEvent, HandleTransform);
        Root.RemoveHandler(ImagePreviewBaseToolbar.ScaleDownRequestEvent, HandleTransform);
        Root.RemoveHandler(ImagePreviewBaseToolbar.RotateLeftRequestEvent, HandleTransform);
        Root.RemoveHandler(ImagePreviewBaseToolbar.RotateRightRequestEvent, HandleTransform);
        Root.RemoveHandler(ImagePreviewBaseToolbar.HorizontalFlipRequestEvent, HandleTransform);
        Root.RemoveHandler(ImagePreviewBaseToolbar.VerticalFlipRequestEvent, HandleTransform);
        Root.RemoveHandler(ImagePreviewBaseToolbar.FitToWindowRequestEvent, HandleTransform);
        if (Root is ImagePreviewerDialog dialog)
        {
            dialog.TemplateApplied -= HandleTemplateApplied;
            if (_topLevel is NativeWindow parent)
            {
                parent.Closed -= HandleParentClosed;
            }
            if (dialog.IsVisible)
            {
                dialog.Close();
            }
        }
        else if (_overlayLayer is not null)
        {
            _overlayLayer.SizeChanged -= HandleLayerSizeChanged;
            _overlayLayer.Children.Remove(Root);
        }
        _bindings.Dispose();
        ((ISetLogicalParent)Root).SetParent(null);
    }

    private void UpdateDisplay()
    {
        _viewer.SetImageSize(_display.EffectiveImageSize);
        _viewer.CurrentImage = _display.EffectiveImage;
        _viewer.IsCurrentImageLoading = _display.IsCurrentLoading;
        _viewer.IsCurrentImageFailed = _display.IsCurrentFailed;
    }

    private void HandlePreviewChanged(object? sender, EventArgs e)
    {
        _owner.NotifyPreviewDecodeSize(_display.CurrentItem, _viewer.DecodeImageSize, _viewer.DecodeSize);
    }

    private void HandleTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        _owner.NotifyHostReady(this);
    }

    private void HandleParentClosed(object? sender, EventArgs e)
    {
        _owner.NotifyParentClosed(this);
    }

    private void HandleLayerSizeChanged(object? sender, SizeChangedEventArgs e) => UpdateBounds();

    private void UpdateBounds()
    {
        var size = _overlayLayer!.Bounds.Size;
        if (size.Width <= 0 || size.Height <= 0)
        {
            size = _topLevel.ClientSize;
        }
        Root.Width = size.Width;
        Root.Height = size.Height;
        Canvas.SetLeft(Root, 0);
        Canvas.SetTop(Root, 0);
    }

    private void HandleKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            e.Handled = true;
            RequestClose();
        }
        else if (_viewer.IsMultiImages && e.Key is Key.Left or Key.Right)
        {
            Navigate(e.Key == Key.Left ? -1 : 1, e);
        }
    }

    private void HandlePrevious(object? sender, RoutedEventArgs e) => Navigate(-1, e);

    private void HandleNext(object? sender, RoutedEventArgs e) => Navigate(1, e);

    private void Navigate(int step, RoutedEventArgs e)
    {
        e.Handled = true;
        var next = _viewer.CurrentIndex + step;
        if (next >= 0 && next < _viewer.Count)
        {
            _owner.SetCurrentValue(AbstractImagePreviewer.CurrentIndexProperty, next);
            _viewer.Focus();
        }
    }

    private void HandleTransform(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (_viewer.CurrentImage is null)
        {
            return;
        }

        if (e.RoutedEvent == ImagePreviewBaseToolbar.ScaleUpRequestEvent)
        {
            _viewer.ApplyScaleUp();
        }
        else if (e.RoutedEvent == ImagePreviewBaseToolbar.ScaleDownRequestEvent)
        {
            _viewer.ApplyScaleDown();
        }
        else if (e.RoutedEvent == ImagePreviewBaseToolbar.FitToWindowRequestEvent)
        {
            _viewer.ApplyReset();
        }
        else if (e.RoutedEvent == ImagePreviewBaseToolbar.HorizontalFlipRequestEvent ||
                 e.RoutedEvent == ImagePreviewBaseToolbar.VerticalFlipRequestEvent)
        {
            _viewer.ApplyFlip(e.RoutedEvent == ImagePreviewBaseToolbar.HorizontalFlipRequestEvent);
        }
        else
        {
            _viewer.ApplyRotate(e.RoutedEvent == ImagePreviewBaseToolbar.RotateLeftRequestEvent ? -90 : 90);
        }
    }
}

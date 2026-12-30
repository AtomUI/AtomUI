using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Shows a group of images as covers laid out by <see cref="ItemsPanel" /> and opens the preview on
/// the cover that was clicked.
/// </summary>
public partial class ImageGroupPreviewer : AbstractImagePreviewer
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemsPanel" /> property.
    /// </summary>
    public static readonly StyledProperty<ITemplate<Panel?>> ItemsPanelProperty =
        AvaloniaProperty.Register<ImageGroupPreviewer, ITemplate<Panel?>>(
            nameof(ItemsPanel),
            new FuncTemplate<Panel?>(() => new StackPanel
            {
                Orientation = Orientation.Horizontal
            }));

    /// <summary>
    /// Template that creates the panel laying out the covers of the group. The default is a horizontal
    /// <c>StackPanel</c>.
    /// </summary>
    public ITemplate<Panel?> ItemsPanel
    {
        get => GetValue(ItemsPanelProperty);
        set => SetValue(ItemsPanelProperty, value);
    }

    #endregion

    private ImagePreviewEntry? _keyboardTarget;

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsKeyboardCueVisibleProperty || change.Property == CurrentIndexProperty)
        {
            UpdateKeyboardTarget();
        }
    }

    /// <summary>
    /// Moves the keyboard cue to the active item in the updated collection.
    /// </summary>
    private protected override void OnEffectiveItemsChanged()
    {
        base.OnEffectiveItemsChanged();
        UpdateKeyboardTarget();
    }

    private void UpdateKeyboardTarget()
    {
        var next = IsKeyboardCueVisible && EffectiveItems is { Count: > 0 } entries
            ? entries[ClampIndex(CurrentIndex, entries.Count)]
            : null;
        if (ReferenceEquals(next, _keyboardTarget))
        {
            return;
        }

        if (_keyboardTarget is not null)
        {
            _keyboardTarget.IsKeyboardTarget = false;
        }
        _keyboardTarget = next;
        if (next is not null)
        {
            next.IsKeyboardTarget = true;
        }
    }

    private ItemsControl? _itemsControl;

    /// <summary>
    /// Resolves the cover items control from the template and requests the thumbnails of the items for
    /// the closed state when the preview is not open. The base implementation is called first. Without
    /// the <c>PART_CoverItemsControl</c> part, clicking the group does not open the preview.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _itemsControl = e.NameScope.Find<ItemsControl>("PART_CoverItemsControl");
        if (!IsOpen)
        {
            RequestClosedStateLoads();
        }
    }

    /// <summary>
    /// Opens only the cover that received the tap. Spacing and the outer border belong to the group.
    /// </summary>
    protected override void OnTapped(TappedEventArgs e)
    {
        if (e.Handled || _itemsControl is null || e.Source is not Visual source ||
            source.FindAncestorOfType<ImagePreviewerCover>(includeSelf: true) is not { } cover ||
            cover.Parent is not Control container)
        {
            return;
        }

        var index = _itemsControl.IndexFromContainer(container);
        if (index >= 0)
        {
            SetCurrentValue(CurrentIndexProperty, index);
            base.OnTapped(e);
        }
    }

    /// <summary>
    /// Requests the thumbnail of every entry at high priority, decoded for the cover size. That size is
    /// <see cref="AbstractImagePreviewer.CoverWidth" /> and <see cref="AbstractImagePreviewer.CoverHeight" />
    /// scaled by the render scaling of the top level and rounded up to a multiple of 16 device pixels.
    /// It requests nothing when there is no entry or when both sizes are zero.
    /// </summary>
    private protected override void RequestClosedStateLoads()
    {
        if (EffectiveItems is not { Count: > 0 } effectiveItems)
        {
            return;
        }

        var scaling = this.GetPresentationSource()?.RenderScaling ?? 1;
        var width = Quantize(CoverWidth * scaling);
        var height = Quantize(CoverHeight * scaling);
        if (width == 0 && height == 0)
        {
            return;
        }
        foreach (var item in effectiveItems)
        {
            RequestThumbnailLoad(item, width, height, AtomUI.Controls.ImageRequestPriority.High);
        }
    }
}

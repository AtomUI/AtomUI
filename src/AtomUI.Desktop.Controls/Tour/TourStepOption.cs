using System.ComponentModel;
using System.Runtime.CompilerServices;
using AtomUI.Controls;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Describes an inline step or a data item. Unspecified options follow the tour without modifying the item.
/// Only <see cref="Title" /> and <see cref="Description" /> are required.
/// Implement <see cref="INotifyPropertyChanged" /> to update the active step while the tour is open.
/// </summary>
public interface ITourStepOption
{
    /// <summary>
    /// Control this step points at while it is current: the popup is placed next to it and the mask leaves it
    /// uncovered. <see langword="null" /> shows the step as a centered popup without an arrow, whatever
    /// <see cref="Placement" /> and <see cref="IsArrowVisible" /> are set to.
    /// </summary>
    Control? Target => null;
    /// <summary>
    /// Overrides <see cref="Tour.IsArrowVisible" /> for this step: whether the popup shows an arrow while this step
    /// is current. <see langword="null" /> uses the value of the Tour.
    /// A step without a <see cref="Target" /> never shows an arrow.
    /// </summary>
    bool? IsArrowVisible => null;
    /// <summary>
    /// Whether input can reach the target through the mask, or null to follow the tour.
    /// </summary>
    bool? IsInteractive => null;
    /// <summary>
    /// Per-step value of <see cref="Tour.IsPointAtCenter" />.
    /// <see langword="null" /> uses the value of the Tour.
    /// </summary>
    bool? IsPointAtCenter => null;
    /// <summary>
    /// Template for the close icon, or null to follow the tour.
    /// </summary>
    IIconTemplate? CloseIconTemplate => null;
    /// <summary>
    /// Content shown at the top of the body of the step, above the description; <see langword="null" /> shows no
    /// cover.
    /// </summary>
    object? Cover => null;
    /// <summary>
    /// Template used to display the cover, or null for the default presentation.
    /// </summary>
    IDataTemplate? CoverTemplate => null;
    /// <summary>
    /// Content shown in the header of the step, to the left of the close button; <see langword="null" /> shows no
    /// title.
    /// </summary>
    object? Title { get; }
    /// <summary>
    /// Template that builds the title from <see cref="Title" />.
    /// <see langword="null" /> presents the title without an explicit template.
    /// </summary>
    IDataTemplate? TitleTemplate => null;
    /// <summary>
    /// Content shown in the body of the step, below the cover; <see langword="null" /> shows no description.
    /// </summary>
    object? Description { get; }
    /// <summary>
    /// Template that builds the description from <see cref="Description" />.
    /// <see langword="null" /> presents the description without an explicit template.
    /// </summary>
    IDataTemplate? DescriptionTemplate => null;
    /// <summary>
    /// Overrides <see cref="Tour.Placement" /> for this step: the position of the popup relative to
    /// <see cref="Target" /> while this step is current. <see langword="null" /> uses the value of the Tour.
    /// A step without a target is centered, whatever this value is.
    /// </summary>
    TourPlacementMode? Placement => null;
    /// <summary>
    /// Overrides <see cref="Tour.StyleType" /> for this step: the visual style of the popup while this step is
    /// current. <see langword="null" /> uses the value of the Tour.
    /// </summary>
    TourStyleType? StyleType => null;
    /// <summary>
    /// Overrides <see cref="Tour.IsMaskVisible" /> for this step: whether the mask is shown while this step is
    /// current. <see langword="null" /> uses the value of the Tour.
    /// </summary>
    bool? IsMaskVisible => null;
    /// <summary>
    /// Overrides <see cref="Tour.MaskColor" /> for this step: the color of the mask while this step is current.
    /// <see langword="null" /> uses the value of the Tour, which the theme binds to the
    /// <c>ColorBgMask</c> token. The Tour does not copy its value into this option, so it keeps following the
    /// Tour while it is <see langword="null" />.
    /// </summary>
    IBrush? MaskColor => null;
    /// <summary>
    /// Per-step value of <see cref="Tour.IsAutoScrollEnabled" />.
    /// <see langword="null" /> uses the value of the Tour.
    /// </summary>
    bool? IsAutoScrollEnabled => null;
}

/// <summary>
/// A data step that notifies the tour when its content, target or options change.
/// </summary>
public class TourStepOption : ITourStepOption, INotifyPropertyChanged
{
    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <inheritdoc />
    public Control? Target
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public bool? IsArrowVisible
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public bool? IsInteractive
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public bool? IsPointAtCenter
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public IIconTemplate? CloseIconTemplate
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public object? Cover
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public IDataTemplate? CoverTemplate
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public object? Title
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public IDataTemplate? TitleTemplate
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public object? Description
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public IDataTemplate? DescriptionTemplate
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public TourPlacementMode? Placement
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public TourStyleType? StyleType
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public bool? IsMaskVisible
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public IBrush? MaskColor
    {
        get;
        set => SetOption(ref field, value);
    }

    /// <inheritdoc />
    public bool? IsAutoScrollEnabled
    {
        get;
        set => SetOption(ref field, value);
    }

    private void SetOption<T>(ref T storage, T value, [CallerMemberName] string? name = null)
    {
        if (!EqualityComparer<T>.Default.Equals(storage, value))
        {
            storage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}

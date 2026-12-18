using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace AtomUI.Desktop.Controls;

[PseudoClasses(":cell-active", ":input-target", ":empty")]
internal class OtpLineEditCell : InputControlFrame
{
    #region 公共属性定义

    public static readonly StyledProperty<string?> DisplayTextProperty =
        AvaloniaProperty.Register<OtpLineEditCell, string?>(nameof(DisplayText));

    public static readonly StyledProperty<string?> PlaceholderTextProperty =
        AvaloniaProperty.Register<OtpLineEditCell, string?>(nameof(PlaceholderText));

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.Register<OtpLineEditCell, bool>(nameof(IsActive));

    public string? DisplayText
    {
        get => GetValue(DisplayTextProperty);
        set => SetValue(DisplayTextProperty, value);
    }

    public string? PlaceholderText
    {
        get => GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<int> CellIndexProperty =
        AvaloniaProperty.Register<OtpLineEditCell, int>(nameof(CellIndex), -1);

    internal static readonly StyledProperty<bool> IsInputTargetProperty =
        AvaloniaProperty.Register<OtpLineEditCell, bool>(nameof(IsInputTarget));

    internal int CellIndex
    {
        get => GetValue(CellIndexProperty);
        set => SetValue(CellIndexProperty, value);
    }

    internal bool IsInputTarget
    {
        get => GetValue(IsInputTargetProperty);
        set => SetValue(IsInputTargetProperty, value);
    }

    #endregion

    internal Visual? CaretVisual { get; private set; }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        CaretVisual = e.NameScope.Find<Avalonia.Controls.Shapes.Rectangle>("PART_Caret");
        PseudoClasses.Set(":empty", string.IsNullOrEmpty(DisplayText));
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsActiveProperty)
        {
            PseudoClasses.Set(":cell-active", IsActive);
            IsInputFocusWithin = IsActive;
        }
        else if (change.Property == IsInputTargetProperty)
        {
            PseudoClasses.Set(":input-target", IsInputTarget);
        }
        else if (change.Property == DisplayTextProperty)
        {
            PseudoClasses.Set(":empty", string.IsNullOrEmpty(DisplayText));
        }
    }
}

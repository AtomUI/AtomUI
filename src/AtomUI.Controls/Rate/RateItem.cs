using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Media;

namespace AtomUI.Controls.Commons;

internal enum RateItemSelectedState
{
    None,
    FullSelected,
    HalfSelected
}

internal sealed class RateItem : TemplatedControl
{
    #region 公共属性定义

    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AbstractRate.IsReadOnlyProperty.AddOwner<RateItem>();

    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        AbstractRate.IsMotionEnabledProperty.AddOwner<RateItem>();

    public static readonly DirectProperty<RateItem, RateItemSelectedState> SelectedStateProperty =
        AvaloniaProperty.RegisterDirect<RateItem, RateItemSelectedState>(nameof(SelectedState), o => o.SelectedState);

    public static readonly DirectProperty<RateItem, bool> IsKeyboardCurrentProperty =
        AvaloniaProperty.RegisterDirect<RateItem, bool>(nameof(IsKeyboardCurrent), o => o.IsKeyboardCurrent);

    public static readonly DirectProperty<RateItem, Geometry?> StarClipProperty =
        AvaloniaProperty.RegisterDirect<RateItem, Geometry?>(nameof(StarClip), o => o.StarClip);

    public bool IsReadOnly
    {
        get => GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    private RateItemSelectedState _selectedState;

    public RateItemSelectedState SelectedState
    {
        get => _selectedState;
        set => SetAndRaise(SelectedStateProperty, ref _selectedState, value);
    }

    private bool _isKeyboardCurrent;

    public bool IsKeyboardCurrent
    {
        get => _isKeyboardCurrent;
        set => SetAndRaise(IsKeyboardCurrentProperty, ref _isKeyboardCurrent, value);
    }

    private Geometry? _starClip;

    public Geometry? StarClip
    {
        get => _starClip;
        private set => SetAndRaise(StarClipProperty, ref _starClip, value);
    }

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SelectedStateProperty || change.Property == BoundsProperty)
        {
            StarClip = SelectedState == RateItemSelectedState.HalfSelected
                ? new RectangleGeometry(new Rect(0, 0, Bounds.Width / 2, Bounds.Height))
                : null;
        }
    }
}

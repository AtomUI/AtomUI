using AtomUI.Controls;
using AtomUI.Generated.AtomUIDesktopControls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;

namespace AtomUI.Desktop.Controls;

internal class SelectResultOptionsBox : TemplatedControl
{
    #region 公共属性定义

    public static readonly DirectProperty<SelectResultOptionsBox, IList<ISelectOption>?> SelectedOptionsProperty =
        AvaloniaProperty.RegisterDirect<SelectResultOptionsBox, IList<ISelectOption>?>(
            nameof(SelectedOptions),
            o => o.SelectedOptions,
            (o, v) => o.SelectedOptions = v);

    public static readonly StyledProperty<SelectMode> ModeProperty =
        AvaloniaProperty.Register<SelectResultOptionsBox, SelectMode>(nameof(Mode));

    public static readonly StyledProperty<bool> IsFilterEnabledProperty =
        SelectHandle.IsFilterEnabledProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<bool> IsShowOverflowTipProperty =
        AbstractSelect.IsShowOverflowTipProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<int> OverflowTipDelayProperty =
        AbstractSelect.OverflowTipDelayProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<PlacementMode> OverflowTipPlacementProperty =
        AbstractSelect.OverflowTipPlacementProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<bool> IsDropDownOpenProperty =
        AvaloniaProperty.Register<SelectResultOptionsBox, bool>(nameof(IsDropDownOpen));

    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<int?> MaxTagCountProperty =
        Select.MaxTagCountProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<bool> IsResponsiveTagModeProperty =
        Select.IsResponsiveTagModeProperty.AddOwner<SelectResultOptionsBox>();

    public static readonly StyledProperty<string?> MaxTagPlaceholderProperty =
        AbstractSelect.MaxTagPlaceholderProperty.AddOwner<SelectResultOptionsBox>();

    private IList<ISelectOption>? _selectedOptions;

    public IList<ISelectOption>? SelectedOptions
    {
        get => _selectedOptions;
        set => SetAndRaise(SelectedOptionsProperty, ref _selectedOptions, value);
    }

    public SelectMode Mode
    {
        get => GetValue(ModeProperty);
        set => SetValue(ModeProperty, value);
    }

    public bool IsFilterEnabled
    {
        get => GetValue(IsFilterEnabledProperty);
        set => SetValue(IsFilterEnabledProperty, value);
    }

    public bool IsShowOverflowTip
    {
        get => GetValue(IsShowOverflowTipProperty);
        set => SetValue(IsShowOverflowTipProperty, value);
    }

    public int OverflowTipDelay
    {
        get => GetValue(OverflowTipDelayProperty);
        set => SetValue(OverflowTipDelayProperty, value);
    }

    public PlacementMode OverflowTipPlacement
    {
        get => GetValue(OverflowTipPlacementProperty);
        set => SetValue(OverflowTipPlacementProperty, value);
    }

    public bool IsDropDownOpen
    {
        get => GetValue(IsDropDownOpenProperty);
        set => SetValue(IsDropDownOpenProperty, value);
    }

    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    public int? MaxTagCount
    {
        get => GetValue(MaxTagCountProperty);
        set => SetValue(MaxTagCountProperty, value);
    }

    public bool IsResponsiveTagMode
    {
        get => GetValue(IsResponsiveTagModeProperty);
        set => SetValue(IsResponsiveTagModeProperty, value);
    }

    public string? MaxTagPlaceholder
    {
        get => GetValue(MaxTagPlaceholderProperty);
        set => SetValue(MaxTagPlaceholderProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<double> CustomControlHeightProperty =
        AddOnDecoratedBox.CustomControlHeightProperty.AddOwner<SelectResultOptionsBox>();

    internal static readonly StyledProperty<Thickness> ContentFramePaddingProperty =
        AddOnDecoratedBox.ContentFramePaddingProperty.AddOwner<SelectResultOptionsBox>();

    internal static readonly StyledProperty<double> ContentMinHeightProperty =
        AddOnDecoratedBox.ContentMinHeightProperty.AddOwner<SelectResultOptionsBox>();

    internal static readonly StyledProperty<Thickness> InputBorderThicknessProperty =
        AvaloniaProperty.Register<SelectResultOptionsBox, Thickness>(nameof(InputBorderThickness));

    internal static readonly DirectProperty<SelectResultOptionsBox, double> EffectiveTagHeightProperty =
        AvaloniaProperty.RegisterDirect<SelectResultOptionsBox, double>(
            nameof(EffectiveTagHeight),
            o => o.EffectiveTagHeight,
            (o, v) => o.EffectiveTagHeight = v);

    internal static readonly DirectProperty<SelectResultOptionsBox, bool> IsSearchInputEmptyProperty =
        AvaloniaProperty.RegisterDirect<SelectResultOptionsBox, bool>(
            nameof(IsSearchInputEmpty),
            o => o.IsSearchInputEmpty,
            (o, v) => o.IsSearchInputEmpty = v);

    internal double CustomControlHeight
    {
        get => GetValue(CustomControlHeightProperty);
        set => SetValue(CustomControlHeightProperty, value);
    }

    internal Thickness ContentFramePadding
    {
        get => GetValue(ContentFramePaddingProperty);
        set => SetValue(ContentFramePaddingProperty, value);
    }

    internal double ContentMinHeight
    {
        get => GetValue(ContentMinHeightProperty);
        set => SetValue(ContentMinHeightProperty, value);
    }

    internal Thickness InputBorderThickness
    {
        get => GetValue(InputBorderThicknessProperty);
        set => SetValue(InputBorderThicknessProperty, value);
    }

    private double _effectiveTagHeight = double.NaN;

    internal double EffectiveTagHeight
    {
        get => _effectiveTagHeight;
        set => SetAndRaise(EffectiveTagHeightProperty, ref _effectiveTagHeight, value);
    }

    private bool _isSearchInputEmpty = true;

    internal bool IsSearchInputEmpty
    {
        get => _isSearchInputEmpty;
        private set => SetAndRaise(IsSearchInputEmptyProperty, ref _isSearchInputEmpty, value);
    }
    #endregion

    #region 内部协作 API

    internal void RefreshSelectedOptions() => UpdateTags();

    internal void FocusSearchInput()
    {
        if (IsFilterEnabled && IsDropDownOpen && Mode != SelectMode.Single)
        {
            _searchTextBox?.Focus();
        }
    }

    internal bool IsSearchInput(object source) => ReferenceEquals(_searchTextBox, source);

    internal void ClearSearchInput() => _searchTextBox?.Clear();

    internal void SetSearchInputText(string? text)
    {
        if (_searchTextBox is { } input && !string.Equals(input.Text?.Trim(), text, StringComparison.Ordinal))
        {
            input.Text = text;
        }
    }

    #endregion

    private WrapPanel? _defaultPanel;
    private SelectMaxTagAwarePanel? _maxCountAwarePanel;
    private SelectFilterTextBox? _searchTextBox;
    private SelectRemainInfoTag? _collapsedInfoTag;
    private IDisposable? _searchInputEmptySubscription;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsResponsiveTagModeProperty)
        {
            _defaultPanel?.Children.Clear();
            _maxCountAwarePanel?.Children.Clear();
        }
        if (change.Property == SelectedOptionsProperty || change.Property == MaxTagCountProperty ||
            change.Property == IsResponsiveTagModeProperty || change.Property == MaxTagPlaceholderProperty ||
            change.Property == ModeProperty)
        {
            UpdateTags();
        }
        if (change.Property == IsFilterEnabledProperty || change.Property == ModeProperty ||
            change.Property == IsDropDownOpenProperty)
        {
            ConfigureSearchInput();
        }

        if (change.Property == SizeTypeProperty ||
            change.Property == CustomControlHeightProperty ||
            change.Property == MaxHeightProperty ||
            change.Property == ContentFramePaddingProperty ||
            change.Property == ContentMinHeightProperty ||
            change.Property == InputBorderThicknessProperty)
        {
            ConfigureEffectiveTagHeight();
        }
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        e.Handled = false;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        e.Handled = false;
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _searchInputEmptySubscription?.Dispose();
        _searchInputEmptySubscription = null;

        _defaultPanel = e.NameScope.Find<WrapPanel>("PART_DefaultPanel");
        _maxCountAwarePanel = e.NameScope.Find<SelectMaxTagAwarePanel>("PART_MaxCountAwarePanel");
        _searchTextBox = new SelectFilterTextBox
        {
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        // In multiple and tag modes the search input is created at runtime, and PART_SingleFilterInput in the static
        // template stays hidden outside Single mode. The input part marker is added here so that semantic
        // highlighting and styles reach it.
        _searchTextBox.Classes.Add(SelectSemanticParts.InputClass);
        _searchInputEmptySubscription =
            _searchTextBox.GetObservable(TextBox.IsPlaceholderTextVisibleProperty)
                          .Subscribe(isEmpty => IsSearchInputEmpty = isEmpty);

        _collapsedInfoTag = new SelectRemainInfoTag
        {
            IsClosable = false
        };
        BindTagMetrics(_collapsedInfoTag);

        // The editor moves between two panel child collections at runtime. The bindings live with that editor.
        _searchTextBox[!FontSizeProperty]   = this[!FontSizeProperty];
        _searchTextBox[!FontFamilyProperty] = this[!FontFamilyProperty];
        _searchTextBox[!FontStyleProperty]  = this[!FontStyleProperty];
        _searchTextBox[!FontWeightProperty] = this[!FontWeightProperty];
        ConfigureSearchInput();
        UpdateTags();
    }

    private void UpdateTags()
    {
        Panel? panel = IsResponsiveTagMode ? _maxCountAwarePanel : _defaultPanel;
        if (panel is null || _searchTextBox is null || _collapsedInfoTag is null)
        {
            return;
        }

        var children = panel.Children;
        var count = Mode == SelectMode.Single ? 0 : SelectedOptions?.Count ?? 0;
        var visible = IsResponsiveTagMode ? count : Math.Min(count, Math.Max(0, MaxTagCount ?? count));
        // Preserve the editor and the unchanged prefix and suffix when the bound list changes in place.
        var previous = children.Count;
        if (previous > 0 && ReferenceEquals(children[previous - 1], _searchTextBox))
        {
            previous--;
        }
        if (previous > 0 && ReferenceEquals(children[previous - 1], _collapsedInfoTag))
        {
            previous--;
        }
        var start = 0;
        while (start < previous && start < visible && ReferenceEquals(((SelectTag)children[start]).Item, SelectedOptions![start]))
        {
            start++;
        }
        var end = visible;
        while (previous > start && end > start && ReferenceEquals(((SelectTag)children[previous - 1]).Item, SelectedOptions![end - 1]))
        {
            previous--;
            end--;
        }
        if (previous > start)
        {
            children.RemoveRange(start, previous - start);
        }
        for (var i = start; i < end; i++)
        {
            var option = SelectedOptions![i];
            var tag = new SelectTag { Text = option.Header?.ToString(), Item = option };
            tag.Classes.Add(SelectSemanticParts.ItemClass);
            BindTagMetrics(tag);
            children.Insert(i, tag);
        }

        _collapsedInfoTag.Placeholder = MaxTagPlaceholder;
        if (IsResponsiveTagMode || visible < count)
        {
            if (_collapsedInfoTag.Parent != panel)
            {
                children.Insert(visible, _collapsedInfoTag);
            }
            _collapsedInfoTag.IsVisible = count > 0;
            if (IsResponsiveTagMode)
            {
                panel.InvalidateMeasure();
            }
            else
            {
                _collapsedInfoTag.SetRemainText(count - visible);
            }
        }
        else if (_collapsedInfoTag.Parent == panel)
        {
            children.Remove(_collapsedInfoTag);
        }
        if (_searchTextBox.Parent != panel)
        {
            children.Add(_searchTextBox);
        }
    }

    private void ConfigureEffectiveTagHeight()
    {
        var effectiveHeight = double.NaN;
        if (CustomizableSizeLayoutHelper.TryCalculateCustomContentHeight(
                SizeType,
                CustomControlHeight,
                MaxHeight,
                ContentFramePadding,
                InputBorderThickness,
                ContentMinHeight,
                out var customHeight))
        {
            effectiveHeight = customHeight;
        }

        if (!DoubleEquals(EffectiveTagHeight, effectiveHeight))
        {
            EffectiveTagHeight = effectiveHeight;
        }
    }

    private void BindTagMetrics(SelectTag tag)
    {
        // Each generated tag belongs to the active panel, outside the template. Removing it retires its bindings.
        tag[!SizeTypeProperty]                  = this[!SizeTypeProperty];
        tag[!SelectTag.CustomTagHeightProperty] = this[!EffectiveTagHeightProperty];
        tag[!OverflowTip.IsEnabledProperty]     = this[!IsShowOverflowTipProperty];
        tag[!OverflowTip.TextProperty]          = tag[!SelectTag.TextProperty];
        tag[!OverflowTip.ShowDelayProperty]     = this[!OverflowTipDelayProperty];
        tag[!OverflowTip.PlacementProperty]     = this[!OverflowTipPlacementProperty];
    }

    private void ConfigureSearchInput()
    {
        if (_searchTextBox is not { } input)
        {
            return;
        }
        input.IsVisible = Mode != SelectMode.Single && IsFilterEnabled;
        input.IsReadOnly = !IsDropDownOpen;
        if (!input.IsVisible || input.IsReadOnly)
        {
            input.Clear();
        }
    }

    private static bool DoubleEquals(double lhs, double rhs)
    {
        return double.IsNaN(lhs) && double.IsNaN(rhs) ||
               Math.Abs(lhs - rhs) < 0.001;
    }
}

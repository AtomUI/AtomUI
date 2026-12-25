using AtomUI.Animations;
using System.Collections.Specialized;
using AtomUI.Controls;
using AtomUI.Controls.Utils;
using AtomUI.Desktop.Controls.DesignTokens;
using AtomUI.Desktop.Controls.Primitives.Themes;
using AtomUI.Generated.AtomUIDesktopControls;
using AtomUI.Input;
using AtomUI.Theme.Resources;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.LogicalTree;
using Avalonia.Metadata;
using Avalonia.VisualTree;

namespace AtomUI.Desktop.Controls;

using AvaloniaComboBox = Avalonia.Controls.ComboBox;
using AvaloniaTextBox = Avalonia.Controls.TextBox;

/// <summary>
/// An Ant Design style combo box: a drop-down list of options with an optional editable text box that
/// filters the options, add-ons outside and inside the input frame, and a clear button. A form reads
/// the selected item or its mapped value when a selected value binding is set.
/// </summary>
public partial class ComboBox : AvaloniaComboBox,
                                IInputAffixes,
                                IMotionAwareControl,
                                ICustomizableSizeTypeAware,
                                IInputControlStatusAware,
                                IInputControlStyleVariantAware,
                                IFormItemAware,
                                IFormItemFeedbackAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="DropDownItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> DropDownItemTemplateProperty =
        AvaloniaProperty.Register<ComboBox, IDataTemplate?>(nameof(DropDownItemTemplate));

    /// <summary>
    /// Identifies the <see cref="OpenMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> OpenMotionProperty =
        Popup.OpenMotionProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="CloseMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> CloseMotionProperty =
        Popup.CloseMotionProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="LeftAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> LeftAddOnProperty =
        AddOnDecoratedBox.LeftAddOnProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="LeftAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> LeftAddOnTemplateProperty =
        AddOnDecoratedBox.LeftAddOnTemplateProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="RightAddOn" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> RightAddOnProperty =
        AddOnDecoratedBox.RightAddOnProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="RightAddOnTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> RightAddOnTemplateProperty =
        AddOnDecoratedBox.RightAddOnTemplateProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="InnerLeftContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerLeftContentProperty =
        AddOnDecoratedBox.InnerLeftContentProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> InnerRightContentProperty =
        AddOnDecoratedBox.InnerRightContentProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="Status" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStatus> StatusProperty =
        InputControlStatusProperty.StatusProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="IsClearButtonEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClearButtonEnabledProperty =
        TextBox.IsClearButtonEnabledProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="OptionFontSize" /> property.
    /// </summary>
    public static readonly StyledProperty<double> OptionFontSizeProperty =
        AvaloniaProperty.Register<ComboBox, double>(nameof(OptionFontSize));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<ComboBox>();
    
    /// <summary>
    /// Identifies the <see cref="DropDownDisplayPageSize" /> property.
    /// </summary>
    public static readonly StyledProperty<int> DropDownDisplayPageSizeProperty =
        AvaloniaProperty.Register<ComboBox, int>(nameof (DropDownDisplayPageSize), 10);

    /// <summary>
    /// Identifies the <see cref="PopupHostMode" /> property.
    /// </summary>
    public static readonly StyledProperty<PopupHostMode> PopupHostModeProperty =
        AvaloniaProperty.Register<ComboBox, PopupHostMode>(nameof(PopupHostMode), PopupHostMode.Overlay);

    /// <summary>
    /// Identifies the <see cref="IsPopupPinnedOpen" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsPopupPinnedOpenProperty =
        Popup.IsPopupPinnedOpenProperty.AddOwner<ComboBox>();

    /// <summary>
    /// Identifies the <see cref="IsFilterEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsFilterEnabledProperty =
        AvaloniaProperty.Register<ComboBox, bool>(nameof(IsFilterEnabled));

    /// <summary>
    /// Identifies the <see cref="IsShowOverflowTip" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowOverflowTipProperty =
        AvaloniaProperty.Register<ComboBox, bool>(nameof(IsShowOverflowTip), true);

    /// <summary>
    /// Identifies the <see cref="OverflowTipDelay" /> property.
    /// </summary>
    public static readonly StyledProperty<int> OverflowTipDelayProperty =
        AvaloniaProperty.Register<ComboBox, int>(nameof(OverflowTipDelay), 1200);

    /// <summary>
    /// Identifies the <see cref="OverflowTipPlacement" /> property.
    /// </summary>
    public static readonly StyledProperty<PlacementMode> OverflowTipPlacementProperty =
        AvaloniaProperty.Register<ComboBox, PlacementMode>(nameof(OverflowTipPlacement), PlacementMode.TopEdgeAlignedLeft);

    /// <summary>
    /// Identifies the <see cref="Filter" /> property.
    /// </summary>
    public static readonly StyledProperty<IValueFilter?> FilterProperty =
        AvaloniaProperty.Register<ComboBox, IValueFilter?>(nameof(Filter));

    /// <summary>
    /// Identifies the <see cref="FilterValue" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> FilterValueProperty =
        AvaloniaProperty.Register<ComboBox, object?>(nameof(FilterValue));

    /// <summary>
    /// Identifies the <see cref="FilterValueSelector" /> property.
    /// </summary>
    public static readonly StyledProperty<DefaultFilterValueSelector?> FilterValueSelectorProperty =
        AvaloniaProperty.Register<ComboBox, DefaultFilterValueSelector?>(
            nameof(FilterValueSelector));

    /// <summary>
    /// Identifies the <see cref="IsShowEmptyIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsShowEmptyIndicatorProperty =
        AvaloniaProperty.Register<ComboBox, bool>(nameof(IsShowEmptyIndicator), true);

    /// <summary>
    /// Identifies the <see cref="EmptyIndicator" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> EmptyIndicatorProperty =
        AvaloniaProperty.Register<ComboBox, object?>(nameof(EmptyIndicator));

    /// <summary>
    /// Identifies the <see cref="EmptyIndicatorTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> EmptyIndicatorTemplateProperty =
        AvaloniaProperty.Register<ComboBox, IDataTemplate?>(nameof(EmptyIndicatorTemplate));

    /// <summary>
    /// Identifies the <see cref="EmptyIndicatorPadding" /> property.
    /// </summary>
    public static readonly StyledProperty<Thickness> EmptyIndicatorPaddingProperty =
        AvaloniaProperty.Register<ComboBox, Thickness>(nameof(EmptyIndicatorPadding));

    /// <summary>
    /// The template for options in the popup only. A matching row template takes precedence.
    /// When unset or unmatched, rows use the item template or display member binding.
    /// The selected value display and editable text are unaffected.
    /// </summary>
    [InheritDataTypeFromItems(nameof(ItemsSource))]
    public IDataTemplate? DropDownItemTemplate
    {
        get => GetValue(DropDownItemTemplateProperty);
        set => SetValue(DropDownItemTemplateProperty, value);
    }

    /// <summary>
    /// Motion played when the drop-down opens. The theme sets it to <c>PopupMotionDefaults.SelectOpen</c>,
    /// the template hands it to the drop-down popup, and clearing a local value falls back to the theme
    /// value.
    /// </summary>
    public AbstractMotion? OpenMotion
    {
        get => GetValue(OpenMotionProperty);
        set => SetValue(OpenMotionProperty, value);
    }

    /// <summary>
    /// Motion played when the drop-down closes. The theme sets it to <c>PopupMotionDefaults.SelectClose</c>,
    /// the template hands it to the drop-down popup, and clearing a local value falls back to the theme
    /// value.
    /// </summary>
    public AbstractMotion? CloseMotion
    {
        get => GetValue(CloseMotionProperty);
        set => SetValue(CloseMotionProperty, value);
    }

    /// <summary>
    /// Content of the add-on attached outside the input frame, on its left. The add-on box is shown only
    /// while this value is not <see langword="null" />. <see cref="InnerLeftContent" /> places content
    /// inside the frame.
    /// </summary>
    public object? LeftAddOn
    {
        get => GetValue(LeftAddOnProperty);
        set => SetValue(LeftAddOnProperty, value);
    }
    
    /// <summary>
    /// Template used to build <see cref="LeftAddOn" />.
    /// </summary>
    public IDataTemplate? LeftAddOnTemplate
    {
        get => GetValue(LeftAddOnTemplateProperty);
        set => SetValue(LeftAddOnTemplateProperty, value);
    }

    /// <summary>
    /// Content of the add-on attached outside the input frame, on its right. The add-on box is shown only
    /// while this value is not <see langword="null" />. <see cref="InnerRightContent" /> places content
    /// inside the frame.
    /// </summary>
    public object? RightAddOn
    {
        get => GetValue(RightAddOnProperty);
        set => SetValue(RightAddOnProperty, value);
    }
    
    /// <summary>
    /// Template used to build <see cref="RightAddOn" />.
    /// </summary>
    public IDataTemplate? RightAddOnTemplate
    {
        get => GetValue(RightAddOnTemplateProperty);
        set => SetValue(RightAddOnTemplateProperty, value);
    }
    
    /// <summary>
    /// Content of the add-on inside the input frame, to the left of the text. <see cref="LeftAddOn" /> is
    /// the add-on attached outside the frame.
    /// </summary>
    public object? InnerLeftContent
    {
        get => GetValue(InnerLeftContentProperty);
        set => SetValue(InnerLeftContentProperty, value);
    }
    
    /// <summary>
    /// Template used to build <see cref="InnerLeftContent" />.
    /// </summary>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }

    /// <summary>
    /// Content of the add-on inside the input frame, to the right of the text and before the form feedback
    /// icon and the action group with the clear button and the arrow handle.
    /// <see cref="RightAddOn" /> is the add-on attached outside the frame.
    /// </summary>
    public object? InnerRightContent
    {
        get => GetValue(InnerRightContentProperty);
        set => SetValue(InnerRightContentProperty, value);
    }
    
    /// <summary>
    /// Template used to build <see cref="InnerRightContent" />.
    /// </summary>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }

    /// <summary>
    /// Size of the control. The template passes it to the input frame, and it controls the font size of
    /// the selection. <see cref="CustomizableSizeType.Large" /> and <see cref="CustomizableSizeType.Small" />
    /// use the large and small font sizes; <see cref="CustomizableSizeType.Middle" /> and
    /// <see cref="CustomizableSizeType.Custom" /> use the middle font size.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Visual style of the input frame: outlined, filled, borderless or underlined. The template passes it to the
    /// frame. With the filled and borderless styles, the selected text takes the error or warning color
    /// under the <c>:error</c> or <c>:warning</c> state.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// Status that the input frame shows, such as error or warning. The template passes it to the frame,
    /// and the <c>:warning</c> pseudo-class follows the status resolved from this value and
    /// <c>FormStatus</c>.
    /// </summary>
    public InputControlStatus Status
    {
        get => GetValue(StatusProperty);
        set => SetValue(StatusProperty, value);
    }

    /// <summary>
    /// Shows the clear button inside the input frame. It appears only while there is a value to clear, the
    /// control is enabled, and the pointer is over the control or the focus is within it. Clicking it
    /// clears the typed text and the selection.
    /// </summary>
    public bool IsClearButtonEnabled
    {
        get => GetValue(IsClearButtonEnabledProperty);
        set => SetValue(IsClearButtonEnabledProperty, value);
    }
    
    /// <summary>
    /// Font size of the option items in the drop-down; it is bound to every item container. The theme
    /// supplies the token value.
    /// </summary>
    public double OptionFontSize
    {
        get => GetValue(OptionFontSizeProperty);
        set => SetValue(OptionFontSizeProperty, value);
    }

    /// <summary>
    /// Switch for the motion of the control. The drop-down popup, the input frame, the arrow handle, the
    /// clear button and the option item containers all receive this value. The theme supplies the token
    /// value.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }
    
    /// <summary>
    /// Number of option rows the drop-down shows before it scrolls; the default is 10. The default maximum
    /// drop-down height is this number times <c>ItemHeight</c>, plus the top and bottom padding of the
    /// popup content. Setting <c>MaxDropDownHeight</c> explicitly overrides this calculation.
    /// </summary>
    public int DropDownDisplayPageSize
    {
        get => GetValue(DropDownDisplayPageSizeProperty);
        set => SetValue(DropDownDisplayPageSizeProperty, value);
    }

    /// <summary>
    /// The preferred host for the drop-down. The default is <see cref="PopupHostMode.Overlay" />.
    /// <see cref="PopupHostMode.Native" /> falls back to the overlay layer if native popups are unavailable.
    /// </summary>
    public PopupHostMode PopupHostMode
    {
        get => GetValue(PopupHostModeProperty);
        set => SetValue(PopupHostModeProperty, value);
    }

    /// <summary>
    /// Keeps the candidate popup open: while <see langword="true" />, light-dismiss close requests (an
    /// outside click or Escape) are ignored, and clearing <c>IsDropDownOpen</c> re-opens the drop-down.
    /// The drop-down still closes while the control is detached and opens again when it is attached.
    /// Setting it to <see langword="true" /> opens a closed drop-down. The Gallery semantic part preview
    /// uses it to keep the <c>popup.*</c> parts highlighted.
    /// </summary>
    public bool IsPopupPinnedOpen
    {
        get => GetValue(IsPopupPinnedOpenProperty);
        set => SetCurrentValue(IsPopupPinnedOpenProperty, value);
    }

    /// <summary>
    /// Hides the option items that do not match the typed text. It takes effect only while
    /// <c>IsEditable</c> is <see langword="true" />: <see cref="FilterValue" /> then follows <c>Text</c>,
    /// and an item stays visible while <see cref="Filter" /> accepts it.
    /// </summary>
    public bool IsFilterEnabled
    {
        get => GetValue(IsFilterEnabledProperty);
        set => SetValue(IsFilterEnabledProperty, value);
    }

    /// <summary>
    /// Shows a tip with the text of the selected item when that text does not fit the selection area of
    /// the input frame. The default is <see langword="true" />.
    /// </summary>
    public bool IsShowOverflowTip
    {
        get => GetValue(IsShowOverflowTipProperty);
        set => SetValue(IsShowOverflowTipProperty, value);
    }

    /// <summary>
    /// Time in milliseconds the pointer must rest on the selection before its overflow tip appears. The
    /// default is 1200.
    /// </summary>
    public int OverflowTipDelay
    {
        get => GetValue(OverflowTipDelayProperty);
        set => SetValue(OverflowTipDelayProperty, value);
    }

    /// <summary>
    /// Position of the overflow tip relative to the input frame. The default is
    /// <see cref="PlacementMode.TopEdgeAlignedLeft" />.
    /// </summary>
    public PlacementMode OverflowTipPlacement
    {
        get => GetValue(OverflowTipPlacementProperty);
        set => SetValue(OverflowTipPlacementProperty, value);
    }

    /// <summary>
    /// Filter that decides whether an option item matches the typed text: it receives the item's filter
    /// value and the current <see cref="FilterValue" />. It is used while <see cref="IsFilterEnabled" />
    /// is in effect and <see cref="FilterValue" /> is not empty. A <see langword="null" /> filter is
    /// replaced by a contains filter when the control is initialized.
    /// </summary>
    public IValueFilter? Filter
    {
        get => GetValue(FilterProperty);
        set => SetValue(FilterProperty, value);
    }

    /// <summary>
    /// Text the filter compares the option items with. While filtering is in effect it follows
    /// <c>Text</c> (an empty text gives <see langword="null" />, which leaves every item visible); a value
    /// set directly is overwritten by the next text change.
    /// </summary>
    public object? FilterValue
    {
        get => GetValue(FilterValueProperty);
        set => SetValue(FilterValueProperty, value);
    }

    /// <summary>
    /// Chooses the value of an item that <see cref="Filter" /> compares with <see cref="FilterValue" />.
    /// When it is <see langword="null" />, the display text of the item is used.
    /// </summary>
    public DefaultFilterValueSelector? FilterValueSelector
    {
        get => GetValue(FilterValueSelectorProperty);
        set => SetValue(FilterValueSelectorProperty, value);
    }

    /// <summary>
    /// Whether to show the empty indicator when the source is empty or filtering has no visible matches.
    /// Defaults to true and does not change filtering or selection.
    /// </summary>
    public bool IsShowEmptyIndicator
    {
        get => GetValue(IsShowEmptyIndicatorProperty);
        set => SetValue(IsShowEmptyIndicatorProperty, value);
    }

    /// <summary>
    /// Custom empty content. The default Empty is shown when both content and template are null.
    /// </summary>
    [DependsOn(nameof(EmptyIndicatorTemplate))]
    public object? EmptyIndicator
    {
        get => GetValue(EmptyIndicatorProperty);
        set => SetValue(EmptyIndicatorProperty, value);
    }

    /// <summary>
    /// Template for empty content, including null content when only a template is specified.
    /// The template must match the supplied content through IDataTemplate.Match.
    /// </summary>
    public IDataTemplate? EmptyIndicatorTemplate
    {
        get => GetValue(EmptyIndicatorTemplateProperty);
        set => SetValue(EmptyIndicatorTemplateProperty, value);
    }

    /// <summary>
    /// Padding around empty content. Defaults to zero; the default theme supplies SharedToken.Padding.
    /// </summary>
    public Thickness EmptyIndicatorPadding
    {
        get => GetValue(EmptyIndicatorPaddingProperty);
        set => SetValue(EmptyIndicatorPaddingProperty, value);
    }

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised once after the user commits a valid option, even if the same option was already selected.
    /// Navigation, cancellation and programmatic selection do not raise this event.
    /// </summary>
    public event EventHandler? SelectionCommitted;

    #endregion

    #region 内部属性定义

    
    internal static readonly DirectProperty<ComboBox, double> EffectivePopupWidthProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, double>(
            nameof(EffectivePopupWidth),
            o => o.EffectivePopupWidth,
            (o, v) => o.EffectivePopupWidth = v);
    
    internal static readonly DirectProperty<ComboBox, double> DefaultMaxDropDownHeightProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, double>(nameof(DefaultMaxDropDownHeight), o => o.DefaultMaxDropDownHeight);

    internal static readonly StyledProperty<double> ItemHeightProperty =
        AvaloniaProperty.Register<ComboBox, double>(nameof(ItemHeight));
    
    internal static readonly StyledProperty<Thickness> PopupContentPaddingProperty =
        AvaloniaProperty.Register<ComboBox, Thickness>(nameof(PopupContentPadding));

    internal static readonly StyledProperty<bool> IsPopupLayoutTokenEnabledProperty =
        AvaloniaProperty.Register<ComboBox, bool>(nameof(IsPopupLayoutTokenEnabled));
    
    internal static readonly StyledProperty<FormValidateFeedback?> FormFeedbackProperty =
        AvaloniaProperty.Register<ComboBox, FormValidateFeedback?>(nameof(FormFeedback));

    internal static readonly StyledProperty<FormValidateStatus> FormStatusProperty =
        InputControlState.FormStatusProperty.AddOwner<ComboBox>();

    internal static readonly DirectProperty<ComboBox, InputControlStatus> EffectiveStatusProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, InputControlStatus>(
            nameof(EffectiveStatus),
            o => o.EffectiveStatus);

    internal static readonly DirectProperty<ComboBox, bool> IsFormFeedbackVisibleProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, bool>(
            nameof(IsFormFeedbackVisible),
            o => o.IsFormFeedbackVisible);

    internal static readonly DirectProperty<ComboBox, bool> IsEffectiveFilterEnabledProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, bool>(
            nameof(IsEffectiveFilterEnabled),
            o => o.IsEffectiveFilterEnabled);

    internal static readonly DirectProperty<ComboBox, bool> IsEffectiveEmptyVisibleProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, bool>(
            nameof(IsEffectiveEmptyVisible),
            o => o.IsEffectiveEmptyVisible);

    internal static readonly DirectProperty<ComboBox, bool> IsDefaultEmptyIndicatorVisibleProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, bool>(
            nameof(IsDefaultEmptyIndicatorVisible),
            o => o.IsDefaultEmptyIndicatorVisible);

    internal static readonly DirectProperty<ComboBox, bool> IsClearAvailableProperty =
        AvaloniaProperty.RegisterDirect<ComboBox, bool>(
            nameof(IsClearAvailable),
            o => o.IsClearAvailable);

    internal static readonly StyledProperty<bool> IsEffectiveShowClearButtonProperty =
        AvaloniaProperty.Register<ComboBox, bool>(nameof(IsEffectiveShowClearButton));

    private double _effectivePopupWidth;

    internal double EffectivePopupWidth
    {
        get => _effectivePopupWidth;
        set => SetAndRaise(EffectivePopupWidthProperty, ref _effectivePopupWidth, value);
    }
    
    private double _defaultMaxDropDownHeight;

    internal double DefaultMaxDropDownHeight
    {
        get => _defaultMaxDropDownHeight;
        private set => SetAndRaise(DefaultMaxDropDownHeightProperty, ref _defaultMaxDropDownHeight, value);
    }

    internal double ItemHeight
    {
        get => GetValue(ItemHeightProperty);
        set => SetValue(ItemHeightProperty, value);
    }
    
    internal Thickness PopupContentPadding
    {
        get => GetValue(PopupContentPaddingProperty);
        set => SetValue(PopupContentPaddingProperty, value);
    }

    internal bool IsPopupLayoutTokenEnabled
    {
        get => GetValue(IsPopupLayoutTokenEnabledProperty);
        set => SetValue(IsPopupLayoutTokenEnabledProperty, value);
    }

    internal FormValidateFeedback? FormFeedback
    {
        get => GetValue(FormFeedbackProperty);
        set => SetValue(FormFeedbackProperty, value);
    }

    internal FormValidateStatus FormStatus
    {
        get => GetValue(FormStatusProperty);
        private set => SetCurrentValue(FormStatusProperty, value);
    }

    private InputControlStatus _effectiveStatus;

    /// <summary>
    /// The status the input frame shows, resolved from <see cref="Status" />, <see cref="FormStatus" /> and the data
    /// validation errors by the same rule as the frame. The theme selects on it to color the selected item, so text
    /// and frame cannot disagree.
    /// </summary>
    internal InputControlStatus EffectiveStatus
    {
        get => _effectiveStatus;
        private set => SetAndRaise(EffectiveStatusProperty, ref _effectiveStatus, value);
    }

    private bool _isFormFeedbackVisible;

    internal bool IsFormFeedbackVisible
    {
        get => _isFormFeedbackVisible;
        private set => SetAndRaise(IsFormFeedbackVisibleProperty, ref _isFormFeedbackVisible, value);
    }

    private bool _isEffectiveFilterEnabled;

    internal bool IsEffectiveFilterEnabled
    {
        get => _isEffectiveFilterEnabled;
        private set => SetAndRaise(IsEffectiveFilterEnabledProperty, ref _isEffectiveFilterEnabled, value);
    }

    private bool _isEffectiveEmptyVisible;

    internal bool IsEffectiveEmptyVisible
    {
        get => _isEffectiveEmptyVisible;
        private set => SetAndRaise(IsEffectiveEmptyVisibleProperty, ref _isEffectiveEmptyVisible, value);
    }

    private bool _isDefaultEmptyIndicatorVisible;

    internal bool IsDefaultEmptyIndicatorVisible
    {
        get => _isDefaultEmptyIndicatorVisible;
        private set => SetAndRaise(IsDefaultEmptyIndicatorVisibleProperty, ref _isDefaultEmptyIndicatorVisible, value);
    }

    private bool _isClearAvailable;

    internal bool IsClearAvailable
    {
        get => _isClearAvailable;
        private set => SetAndRaise(IsClearAvailableProperty, ref _isClearAvailable, value);
    }

    internal bool IsEffectiveShowClearButton
    {
        get => GetValue(IsEffectiveShowClearButtonProperty);
        set => SetValue(IsEffectiveShowClearButtonProperty, value);
    }

    internal bool IsFilterProjectionDeferred =>
        !IsPopupPinnedOpen &&
        (_selectionCommitDepth > 0 ||
         (!IsDropDownOpen && _popup?.IsPlayingCloseMotion == true));

    #endregion

    private const string ContentLeftAddOnPresenterPart = "PART_ContentLeftAddOnPresenter";
    private const string ContentRightAddOnPresenterPart = "PART_ContentRightAddOnPresenter";

    private static readonly CandidatePopupLayoutTokenResourceKeys s_popupLayoutTokenResourceKeys =
        new(ComboBoxTokenKey.ItemHeight,
            ComboBoxTokenKey.PopupContentPadding);
    private OwnerTokenSet? _popupLayoutTokens;
    private IDisposable? _rowHeightStyleValue;
    private IDisposable? _popupPaddingStyleValue;
    private double? _themedRowHeight;
    private Thickness? _themedPopupPadding;
    private bool _updatingPopupLayout;

    private IControlTemplate? _appliedTemplate;
    private INameScope? _templateParts;
    private Popup? _popup;
    private IDisposable? _deactivationSubscription;
    private ComboBoxHandle? _comboBoxHandle;
    private IDataTemplate? _displayMemberTemplate;
    private IconButton? _clearButton;
    private AvaloniaTextBox? _editableTextBox;
    private int? _bodyPressPointerId;
    private int _popupLifecycleCloseDepth;
    private string? _editableTextBeforeUserEditKeyDown;
    private IDisposable? _feedbackStatusSubscription;
    private int _candidateSelectedIndex = -1;
    private ComboBoxItem? _candidateSelectedItem;
    private bool[]? _filterMatches;
    private FilterProjection _presentedFilterProjection;
    private FilterPass _filterPass;

    private EventHandler? _formValueChanged;
    private object? _lastFormValue;
    private int _itemsRevision;
    // Selection commits include nested display-text updates; their view projection
    // is published after callbacks and the popup's physical closing boundary.
    private int _selectionCommitDepth;
    private bool _suppressBasePopupClosedFocusSteal;

    static ComboBox()
    {
        ItemsPanelProperty.OverrideDefaultValue<ComboBox>(
            new FuncTemplate<Panel?>(() => new ComboBoxVirtualizingStackPanel()));
        SelectionChangedEvent.AddClassHandler<ComboBox>(static (box, args) =>
        {
            if (ReferenceEquals(args.Source, box))
            {
                box.PublishFormValue();
            }
        });
        // Let the editor replace its selection before popup focus handling can change it.
        TextInputEvent.AddClassHandler<ComboBox>(
            (box, args) => box.HandleEditableTextBoxTextInput(args),
            RoutingStrategies.Bubble,
            handledEventsToo: true);
        KeyDownEvent.AddClassHandler<ComboBox>(
            (box, args) => box.CaptureEditableTextBoxUserEditKeyDown(args),
            RoutingStrategies.Tunnel);
        KeyDownEvent.AddClassHandler<ComboBox>(
            (box, args) => box.HandleEditableTextBoxUserEditKeyDown(args),
            RoutingStrategies.Bubble,
            handledEventsToo: true);
    }

    public ComboBox()
    {
        Items.CollectionChanged += HandleItemsCollectionChanged;

        // Keep popup navigation from scrolling the page that hosts this control.
        AddHandler(RequestBringIntoViewEvent, (sender, e) =>
        {
            if (IsDropDownOpen && e.TargetObject != this)
            {
                e.Handled = true;
            }
        }, handledEventsToo: true);
    }

    /// <summary>
    /// Sets a contains filter when <see cref="Filter" /> is <see langword="null" />, then applies the filter
    /// state to the option items. The base method runs first.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        if (Filter == null)
        {
            SetCurrentValue(FilterProperty, ValueFilterFactory.BuildFilter(ValueFilterMode.Contains));
        }

        ConfigureEffectiveFilterEnabled();
        RefreshStaleFilteredItemVisibility();
    }

    /// <summary>
    /// Disconnects the input parts immediately, including when the template is cleared.
    /// </summary>
    protected override void OnTemplateChanged(AvaloniaPropertyChangedEventArgs change)
    {
        ReleaseTemplateParts();
        base.OnTemplateChanged(change);

        // Restoring the same template before layout reuses its root without another OnApplyTemplate.
        if (_templateParts is not null && ReferenceEquals(Template, _appliedTemplate))
        {
            ConnectTemplateParts(_templateParts);
        }
    }

    /// <summary>
    /// Connects the input parts after the base control has registered its popup handlers.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        // This handler must precede Avalonia's focus request for the lifetime of the template root.
        e.NameScope.Get<Popup>("PART_Popup").Closed += HandlePopupClosedBeforeBase;
        base.OnApplyTemplate(e);

        _appliedTemplate = Template;
        _templateParts = e.NameScope;
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
        ConnectTemplateParts(e.NameScope);
    }

    /// <summary>
    /// Subscribes to the deactivation of the hosting window, and opens the drop-down when
    /// <see cref="IsPopupPinnedOpen" /> is set while the drop-down is closed. The base method runs first.
    /// </summary>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        RefreshStaleFilteredItemVisibility();
        _deactivationSubscription =
            TopLevelDeactivation.Subscribe(TopLevel.GetTopLevel(this), HandleWindowDeactivated);
        if (IsPopupPinnedOpen && !IsDropDownOpen)
        {
            SetCurrentValue(IsDropDownOpenProperty, true);
        }
    }

    /// <summary>
    /// Refreshes the subscription to the form feedback once the control is in the logical tree.
    /// The base method runs first.
    /// </summary>
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ConfigureFormFeedbackSubscription();
    }

    /// <summary>
    /// Closes the drop-down (a pinned popup is not re-opened) and runs the base method, then disposes the
    /// window deactivation subscription and clears the candidate selection and the filter state of the item
    /// containers.
    /// </summary>
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelBodyPress();
        _popupLifecycleCloseDepth++;
        try
        {
            _popup?.CloseForLifecycle();
            SetCurrentValue(IsDropDownOpenProperty, false);
        }
        finally
        {
            _popupLifecycleCloseDepth--;
        }

        base.OnDetachedFromVisualTree(e);
        _deactivationSubscription?.Dispose();
        _deactivationSubscription = null;
        ClearCandidateItemSelection();
        ResetFilterPresentation();
    }

    /// <summary>
    /// Disposes the form feedback subscription after the base method ran.
    /// </summary>
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromLogicalTree(e);
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        return item as ComboBoxItem ?? new ComboBoxItem();
    }

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        // Request preparation on every use of a supplied row. A null recycle key preserves its
        // identity and lets it rejoin the panel after a template or display binding change.
        NeedsContainer<ComboBoxItem>(item, out recycleKey);
        return true;
    }

    /// <summary>
    /// Lets the base prepare the content and template, then projects the current filter and candidate onto the row.
    /// </summary>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        var hasRowTemplate = ReferenceEquals(container, item) || container.IsSet(ContentControl.ContentTemplateProperty);
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is ComboBoxItem row)
        {
            // ItemsControl supplies the shared template as a current value for generated rows.
            // Let the row resolve it as a fallback so a style can be applied and removed at runtime.
            if (!hasRowTemplate && row.ContentTemplate is not null)
            {
                row.ClearValue(ContentControl.ContentTemplateProperty);
            }
            row.IsSuppliedContainer = ReferenceEquals(row, item);
            if (row.IsSuppliedContainer && row.IsSelectedAtRetirement == row.IsSelected)
            {
                row.SetCurrentValue(IsSelectedProperty, Selection.IsSelected(index));
            }
            row.IsSelectedAtRetirement = null;
            row.PrepareForOwner(this);
            row.Classes.Set(ComboBoxSemanticParts.PopupListItemClass, true);
            ApplyRowState(row, index);
        }
    }

    /// <inheritdoc />
    protected override void ContainerIndexChangedOverride(Control container, int oldIndex, int newIndex)
    {
        base.ContainerIndexChangedOverride(container, oldIndex, newIndex);
        if (container is ComboBoxItem row)
        {
            ApplyRowState(row, newIndex);
        }
    }

    /// <summary>
    /// Resets a container for reuse before the base method clears it: the transition initialization state,
    /// the candidate selection reference, and the candidate and filter state of a
    /// <see cref="ComboBoxItem" />.
    /// </summary>
    protected override void ClearContainerForItemOverride(Control element)
    {
        if (element is ITransitionInitializationOwner owner)
        {
            owner.TransitionInitialization.Reset();
        }

        if (element is ComboBoxItem comboBoxItem)
        {
            if (ReferenceEquals(KeyboardNavigation.GetTabOnceActiveElement(this), comboBoxItem))
            {
                KeyboardNavigation.SetTabOnceActiveElement(this, null);
            }
            if (ReferenceEquals(_candidateSelectedItem, comboBoxItem))
            {
                _candidateSelectedItem = null;
            }

            comboBoxItem.ResetRowState();
            if (comboBoxItem.IsSuppliedContainer)
            {
                comboBoxItem.IsSelectedAtRetirement = comboBoxItem.IsSelected;
                return;
            }
            if (comboBoxItem.Content is not Control && ReferenceEquals(comboBoxItem.Content, comboBoxItem.DataContext))
            {
                comboBoxItem.ClearValue(DataContextProperty);
            }
        }

        base.ClearContainerForItemOverride(element);
    }

    /// <summary>
    /// Runs the base handler, then keeps the derived state in step with the change: the drop-down popup
    /// follows <c>IsDropDownOpen</c> (a pinned popup is re-opened), the candidate view follows selection,
    /// text and filter changes, the pseudo-classes follow the status and the maximum drop-down height
    /// follows the page size and popup layout. A selection made while the drop-down is open closes it.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == DisplayMemberBindingProperty)
        {
            _displayMemberTemplate = null;
        }
        // Avalonia fills Text from SelectedItem inside its base property handler.
        // That nested Text update must not re-filter the view before close is requested.
        var selectionPropertyCommit = change.Property == SelectedItemProperty &&
                                      change.NewValue is not null &&
                                      IsDropDownOpen && !IsPopupPinnedOpen;
        if (selectionPropertyCommit)
        {
            _selectionCommitDepth++;
        }

        try
        {
            base.OnPropertyChanged(change);

            if (change.Property == IsDropDownOpenProperty ||
                (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled))
            {
                CancelBodyPress();
            }

            // SelectingItemsControl raises SelectedItem before it projects SelectedValue. Wait for
            // the projection, or SelectionChanged if the projected key did not change.
            if (change.Property == SelectedValueBindingProperty ||
                (change.Property == SelectedValueProperty && SelectedValueBinding is not null) ||
                (change.Property == SelectedItemProperty && SelectedValueBinding is null))
            {
                PublishFormValue();
            }

            if (change.Property == SelectedIndexProperty ||
                change.Property == TextProperty ||
                change.Property == IsEditableProperty)
            {
                UpdateClearAvailability();
            }

            if (change.Property == IsDropDownOpenProperty &&
                !IsDropDownOpen &&
                IsPopupPinnedOpen &&
                _popupLifecycleCloseDepth == 0)
            {
                SetCurrentValue(IsDropDownOpenProperty, true);
                return;
            }

            if (change.Property == StatusProperty ||
                change.Property == FormStatusProperty ||
                change.Property == DataValidationErrors.HasErrorsProperty ||
                change.Property == DataValidationErrors.ErrorsProperty)
            {
                UpdatePseudoClasses();
            }
            else if (change.Property == IsPopupLayoutTokenEnabledProperty)
            {
                UpdatePopupLayoutTokenSubscription();
            }
            else if (change.Property == DropDownDisplayPageSizeProperty ||
                     change.Property == ItemHeightProperty ||
                     change.Property == PopupContentPaddingProperty)
            {
                if (!_updatingPopupLayout)
                {
                    ConfigureMaxDropdownHeight();
                }
            }
            else if (change.Property == SelectedItemProperty &&
                     change.NewValue != null &&
                     _selectionCommitDepth == (selectionPropertyCommit ? 1 : 0))
            {
                // Close dropdown when an item is selected
                if (IsDropDownOpen)
                {
                    SetCurrentValue(IsDropDownOpenProperty, false);
                }
            }
            else if (change.Property == IsDropDownOpenProperty)
            {
                ClearCandidateItemSelection();
                if (IsDropDownOpen)
                {
                    RefreshStaleFilteredItemVisibility();
                    OpenPopup();
                    MoveFocusToInputForDropDown();
                }
                else
                {
                    ClosePopup();
                }
            }
            else if (change.Property == IsPopupPinnedOpenProperty)
            {
                if (change.GetNewValue<bool>() && !IsDropDownOpen)
                {
                    SetCurrentValue(IsDropDownOpenProperty, true);
                }
            }
            else if (change.Property == FormFeedbackProperty)
            {
                ConfigureFormFeedbackSubscription();
            }
            else if (change.Property == IsEditableProperty ||
                     change.Property == IsFilterEnabledProperty)
            {
                ConfigureEffectiveFilterEnabled();
                SyncFilterValueFromText();
                ClearCandidateItemSelection();
                RefreshStaleFilteredItemVisibility();
            }
            else if (change.Property == TextProperty)
            {
                SyncFilterValueFromText();
                ClearCandidateItemSelection();
                RefreshStaleFilteredItemVisibility();
            }
            else if (change.Property == FilterValueProperty ||
                     change.Property == FilterProperty ||
                     change.Property == FilterValueSelectorProperty ||
                     change.Property == DisplayMemberBindingProperty ||
                     change.Property == TextSearch.TextBindingProperty)
            {
                ClearCandidateItemSelection();
                RefreshFilteredItemVisibility();
            }
            else if (change.Property == IsShowEmptyIndicatorProperty ||
                     change.Property == EmptyIndicatorProperty ||
                     change.Property == EmptyIndicatorTemplateProperty)
            {
                ConfigureEmptyIndicator();
            }
        }
        finally
        {
            if (selectionPropertyCommit)
            {
                _selectionCommitDepth--;
                RefreshStaleFilteredItemVisibility();
            }
        }
    }

    /// <summary>
    /// Prevents the base popup close handler from focusing a departing editor, reclaiming focus from
    /// another control or interrupting editing in the filter text box.
    /// </summary>
    protected override void OnGettingFocus(FocusChangingEventArgs e)
    {
        base.OnGettingFocus(e);
        if (_suppressBasePopupClosedFocusSteal)
        {
            _suppressBasePopupClosedFocusSteal = false;
            // Layoutable has already unregistered viewport listeners. Focusing the editor during
            // detach would register them again through the text selection handles.
            if (_popupLifecycleCloseDepth > 0)
            {
                e.TryCancel();
                return;
            }

            if (IsEditable &&
                e.NavigationMethod == NavigationMethod.Unspecified &&
                e.OldFocusedElement is { } focusedElement &&
                ((IsEffectiveFilterEnabled && ReferenceEquals(focusedElement, _editableTextBox)) ||
                 !LogicalFocusWithin.IsElementWithinScope(this, focusedElement)))
            {
                e.TryCancel();
            }
        }
    }

    /// <summary>
    /// Hands a focus that arrives from outside to the editable text box. The base handler is skipped when
    /// the focus goes to the clear button or to add-on content, which are keyboard stops of their own; a
    /// focus inside the drop-down popup is left as it is.
    /// </summary>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        // The clear button (Ant Design renders it as a button) and focusable add-on content are keyboard stops of
        // their own. The base editable ComboBox hands any focus inside the control to its input text box, so it must
        // not see these; the control itself is not focused here, so nothing else in the base handler applies.
        if (IsOwnKeyboardStop(e.NewFocusedElement))
        {
            return;
        }

        // Avalonia selects the entire edit buffer on every focus transfer. Filtering keeps the user's caret.
        if (!IsEffectiveFilterEnabled)
        {
            base.OnGotFocus(e);
        }
        if (e.NewFocusedElement is Visual focusedVisual &&
            _popup?.IsInsidePopup(focusedVisual) == true)
        {
            return;
        }

        FocusEditableTextBox(e.NavigationMethod);
    }

    /// <summary>
    /// Lets the open drop-down handle a key first while the control is enabled; the base handler is
    /// skipped when the key was consumed.
    /// </summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!e.Handled && IsEffectivelyEnabled && IsDropDownOpen)
        {
            if (_editableTextBox is ComboBoxTextBox { IsComposing: true } || HandleOpenDropDownKeyDown(e))
            {
                return;
            }
        }

        base.OnKeyDown(e);
    }
    
    /// <summary>
    /// Starts a primary press on the input frame. The base handler would close an open drop-down
    /// on press, before the user can cancel the click by dragging away.
    /// </summary>
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (!e.Handled && IsEffectivelyEnabled && _bodyPressPointerId is null && e.Pointer.IsPrimary &&
            e.Properties.PointerUpdateKind == PointerUpdateKind.LeftButtonPressed && IsBodyHit(e.Source as Visual))
        {
            _bodyPressPointerId = e.Pointer.Id;
            PseudoClasses.Set(StdPseudoClass.Pressed, true);
        }
    }

    /// <summary>
    /// Moves the candidate selection to the option item under the mouse pointer while the drop-down is
    /// open. The base method runs first.
    /// </summary>
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        if (IsDropDownOpen && e.Pointer.Type == PointerType.Mouse &&
            GetContainerFromEventSource(e.Source) is ComboBoxItem comboBoxItem)
        {
            UpdatePointerCandidate(comboBoxItem);
        }
    }
    
    /// <summary>
    /// Toggles the drop-down when the same pointer completes a click on the input frame.
    /// Right clicks on the control retain their context request.
    /// </summary>
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        if (e.Source == this
            && !e.Handled
            && e.InitialPressMouseButton == MouseButton.Right)
        {
            var args = new ContextRequestedEventArgs(e);
            RaiseEvent(args);
            e.Handled = args.Handled;
        }

        if (_bodyPressPointerId != e.Pointer.Id)
        {
            return;
        }

        CancelBodyPress();
        // Implicit capture keeps Source on the pressed element even after the pointer leaves it.
        if (!e.Handled && e.InitialPressMouseButton == MouseButton.Left &&
            TopLevel.GetTopLevel(this) is { } root && IsBodyHit(root.InputHitTest(e.GetPosition(root)) as Visual))
        {
            e.Handled = true;
            ToggleDropDownFromPointer();
        }
    }

    /// <summary>
    /// Lets the base handler clear the pressed state only when the active pointer loses capture.
    /// </summary>
    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        if (_bodyPressPointerId is null || _bodyPressPointerId == e.Pointer.Id)
        {
            _bodyPressPointerId = null;
            base.OnPointerCaptureLost(e);
        }
    }

    /// <summary>
    /// Commits the selection of a container through the base method and closes the drop-down when that
    /// succeeded, which is also when <see langword="true" /> is returned. The filtered view is not
    /// published during the commit; a refresh that became due is published afterwards.
    /// </summary>
    public override bool UpdateSelectionFromEvent(Control container, RoutedEventArgs eventArgs)
    {
        return CommitSelection(IndexFromContainer(container), container, eventArgs);
    }

    /// <summary>
    /// Keeps the minimum width of the drop-down popup equal to the new width of the control. The base
    /// method runs first.
    /// </summary>
    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        EffectivePopupWidth = e.NewSize.Width;
    }

    #region 内部协作 API

    internal IDataTemplate? ResolveDropDownTemplate(object? content)
    {
        if (DropDownItemTemplate is { } dropDown && dropDown.Match(content))
        {
            return dropDown;
        }
        if (ItemTemplate is { } shared && shared.Match(content))
        {
            return shared;
        }
        if (DisplayMemberBinding is { } binding)
        {
            // The native display template is private to ItemsControl. Build the same binding once
            // per owner so supplied and generated rows share it even after a row style is removed.
            return _displayMemberTemplate ??= new FuncDataTemplate<object?>((_, _) =>
                new Avalonia.Controls.TextBlock { [!Avalonia.Controls.TextBlock.TextProperty] = binding });
        }
        return null;
    }

    internal void NotifyPanelRowRetired(ComboBoxItem row)
    {
        // VirtualizingPanel.Detach also bypasses ordinary scroll anchor cleanup.
        Presenter?.FindAncestorOfType<IScrollAnchorProvider>()?.UnregisterAnchorCandidate(row);
        ClearContainerForItemOverride(row);
        LogicalChildren.Remove(row);
    }

    #endregion

    #region 实现 FormItem 接口
    
    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue(value);

    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);
    void IFormItemFeedbackAware.SetFeedbackControl(FormValidateFeedback? value) => NotifySetFeedBackControl(value);
    
    private void PublishFormValue()
    {
        var value = NotifyGetFormValue();
        if (!Equals(value, _lastFormValue))
        {
            _lastFormValue = value;
            NotifyFormValueChanged(value);
        }
    }

    /// <summary>
    /// Notifies the form once per change of its effective field value.
    /// </summary>
    /// <param name="value">
    /// The new value, already available through the form interface.
    /// </param>
    protected virtual void NotifyFormValueChanged(object? value)
    {
        _formValueChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Selects the supplied item or, when a selected value binding is present, the first item
    /// with the supplied key. A null value resets the selection.
    /// </summary>
    /// <param name="value">
    /// The field value to restore.
    /// </param>
    protected virtual void NotifySetFormValue(object? value)
    {
        if (value is null)
        {
            NotifyClearFormValue();
        }
        else if (SelectedValueBinding is { } mapping)
        {
            if (!Equals(value, SelectedValue))
            {
                SetCurrentValue(SelectedValueProperty, value);
                return;
            }

            // Reapplying the current key does not trigger Avalonia's lookup. It may now match an
            // earlier duplicate or a row that arrived after the original request.
            using var evaluator = BindingEvaluator<object?>.TryCreate(mapping);
            for (var i = 0; i < ItemCount; i++)
            {
                if (Equals(evaluator.Evaluate(Items[i]), value))
                {
                    SetCurrentValue(SelectedIndexProperty, i);
                    return;
                }
            }
            SetCurrentValue(SelectedIndexProperty, -1);
        }
        else
        {
            SetCurrentValue(SelectedItemProperty, value);
        }
    }

    /// <summary>
    /// Returns the selected item or its mapped value. An unmatched key is not a selection.
    /// </summary>
    protected virtual object? NotifyGetFormValue()
    {
        return SelectedIndex < 0 ? null : SelectedValueBinding is null ? SelectedItem : SelectedValue;
    }

    /// <summary>
    /// Clears the selection and any outstanding key, including a request that had no matching item.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(SelectedIndexProperty, -1);
        SetCurrentValue(SelectedValueProperty, null);
    }

    /// <summary>
    /// Stores a validation status handed over by a form in <c>FormStatus</c>, unless it is the current
    /// status.
    /// </summary>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
        if (FormStatus != status)
        {
            SetCurrentValue(FormStatusProperty, status);
        }
    }
    
    /// <summary>
    /// Stores the feedback control handed over by a form in <c>FormFeedback</c>.
    /// <see langword="null" /> removes it.
    /// </summary>
    protected virtual void NotifySetFeedBackControl(FormValidateFeedback? value)
    {
        FormFeedback = value;
    }
    #endregion

    private void HandleIndicatorClicked(object? sender, EventArgs e)
    {
        ToggleDropDownFromPointer();
    }

    private bool IsBodyHit(Visual? hit)
    {
        if (hit is null || _popup is not { } popup || popup.IsInsidePopup(hit))
        {
            return false;
        }

        for (var current = hit; current is not null; current = current.GetVisualParent())
        {
            if (current == this)
            {
                // A replacement template can supply its own body without the built-in input frame.
                return popup.OverlayInputPassThroughElement == this;
            }

            if (current is AddOnDecoratedBoxContentFrame { TemplatedParent: AddOnDecoratedBox owner })
            {
                return owner == popup.OverlayInputPassThroughElement;
            }

            if (current == _editableTextBox || current == _clearButton || current == _comboBoxHandle ||
                current is AddOnContentPresenter)
            {
                return false;
            }
        }

        return false;
    }

    private void CancelBodyPress()
    {
        if (_bodyPressPointerId is not null)
        {
            _bodyPressPointerId = null;
            PseudoClasses.Set(StdPseudoClass.Pressed, false);
        }
    }

    private void ToggleDropDownFromPointer()
    {
        if (!IsEffectivelyEnabled || IsPopupPinnedOpen)
        {
            return;
        }

        var shouldOpen = !IsDropDownOpen;
        SetCurrentValue(IsDropDownOpenProperty, shouldOpen);
        if (shouldOpen)
        {
            FocusEditableTextBox(NavigationMethod.Pointer);
        }
    }

    private void UpdateClearAvailability()
    {
        IsClearAvailable = SelectedIndex >= 0 || (IsEditable && !string.IsNullOrEmpty(Text));
    }

    // Keyboard stops inside the control that are not its input: the clear button and add-on content.
    private bool IsOwnKeyboardStop(IInputElement? element)
    {
        if (element is not Visual visual)
        {
            return false;
        }

        if (_clearButton is not null && ReferenceEquals(visual, _clearButton))
        {
            return true;
        }

        for (var current = visual.GetVisualParent(); current is not null && !ReferenceEquals(current, this);
             current = current.GetVisualParent())
        {
            if (current is ContentPresenter
                {
                    Name: AddOnDecoratedBoxThemeConstants.LeftAddOnPresenterPart or
                          AddOnDecoratedBoxThemeConstants.RightAddOnPresenterPart or
                          ContentLeftAddOnPresenterPart or
                          ContentRightAddOnPresenterPart
                })
            {
                return true;
            }
        }

        return false;
    }

    // The open dropdown's keys (Up / Down / Enter / Escape) are handled by the input. When it opens with focus on the
    // clear button or add-on content (Alt+Down / F4 bubble up from there), that button would take Enter and Space
    // first, so focus moves to the input; a keyboard opening keeps the focus visual.
    private void MoveFocusToInputForDropDown()
    {
        if (TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is not InputElement focused ||
            !IsOwnKeyboardStop(focused))
        {
            return;
        }

        var navigationMethod = focused.Classes.Contains(":focus-visible")
            ? NavigationMethod.Tab
            : NavigationMethod.Unspecified;
        if (IsEditable)
        {
            FocusEditableTextBox(navigationMethod);
        }
        else
        {
            Focus(navigationMethod);
        }
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action != NotifyCollectionChangedAction.Remove || _templateParts is null)
        {
            return;
        }

        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        _templateParts.Get<Popup>("PART_Popup").Closed -= HandlePopupClosedBeforeBase;
        _templateParts = null;
        _appliedTemplate = null;
    }

    private void ConnectTemplateParts(INameScope parts)
    {
        _popup = parts.Get<Popup>("PART_Popup");
        _popup.Opened += HandlePopupOpened;
        _popup.Closed += HandlePopupClosed;
        _popup.OverlayInputPassThroughElement = parts.Find<AddOnDecoratedBox>(AddOnDecoratedBox.AddOnDecoratedBoxPart) ?? (Control)this;
        _editableTextBox = parts.Find<AvaloniaTextBox>("PART_EditableTextBox");
        _comboBoxHandle = parts.Find<ComboBoxHandle>("PART_ComboBoxHandle");

        if (_comboBoxHandle != null)
        {
            _comboBoxHandle.HandleClick += HandleIndicatorClicked;
        }

        _clearButton = parts.Find<IconButton>("PART_ClearButton");
        if (_clearButton is not null)
        {
            _clearButton.Click += HandleClearButtonClicked;
        }

        UpdateClearAvailability();

        UpdatePseudoClasses();
        ConfigureMaxDropdownHeight();
        RefreshStaleFilteredItemVisibility();

        // The template must apply the pin before the first open creates the light-dismiss layer.
        if (IsDropDownOpen)
        {
            OpenPopup();
        }
    }

    private void ReleaseTemplateParts()
    {
        CancelBodyPress();
        ClearCandidateItemSelection();
        if (_popup is { } popup)
        {
            _popup = null;
            popup.Opened -= HandlePopupOpened;
            popup.Closed -= HandlePopupClosed;
            popup.OverlayInputPassThroughElement = null;
            popup.CloseForLifecycle();
            _suppressBasePopupClosedFocusSteal = false;
        }

        _editableTextBox = null;
        _editableTextBeforeUserEditKeyDown = null;
        if (_comboBoxHandle is not null)
        {
            _comboBoxHandle.HandleClick -= HandleIndicatorClicked;
            _comboBoxHandle = null;
        }

        if (_clearButton is not null)
        {
            _clearButton.Click -= HandleClearButtonClicked;
            _clearButton = null;
        }
    }

    private void HandleClearButtonClicked(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (!IsClearButtonEnabled || !IsEffectivelyEnabled || !IsClearAvailable)
        {
            return;
        }

        // Keyboard activation keeps focus visible on the restored target; the button hides once cleared.
        var navigationMethod = _clearButton?.Classes.Contains(":focus-visible") == true
            ? NavigationMethod.Tab
            : NavigationMethod.Pointer;

        // Null does not match an empty-string option in Avalonia's editable text matching.
        // Clear text first, then selection, while preserving application bindings.
        SetCurrentValue(TextProperty, null);
        SetCurrentValue(SelectedIndexProperty, -1);

        if (IsEditable)
        {
            FocusEditableTextBox(navigationMethod);
        }
        else
        {
            Focus(navigationMethod);
        }
    }

    private void HandleWindowDeactivated(object? sender, EventArgs e)
    {
        SetCurrentValue(IsDropDownOpenProperty, false);
    }

    private void ConfigureFormFeedbackSubscription()
    {
        _feedbackStatusSubscription?.Dispose();
        _feedbackStatusSubscription = null;
        if (!((ILogical)this).IsAttachedToLogicalTree)
        {
            IsFormFeedbackVisible = false;
            return;
        }

        if (FormFeedback is { } feedback)
        {
            _feedbackStatusSubscription = feedback.GetObservable(FormValidateFeedback.ValidateStatusProperty)
                                                  .Subscribe(status => IsFormFeedbackVisible = status != FormValidateStatus.Default);
        }
        else
        {
            IsFormFeedbackVisible = false;
        }
    }

    private void UpdatePseudoClasses()
    {
        EffectiveStatus = InputControlState.ResolveEffectiveStatus(this, Status, FormStatus);
        PseudoClasses.Set(StdPseudoClass.Warning, EffectiveStatus == InputControlStatus.Warning);
    }

    private void ConfigureMaxDropdownHeight()
    {
        DefaultMaxDropDownHeight = DropDownDisplayPageSize * ItemHeight + PopupContentPadding.Top + PopupContentPadding.Bottom;
    }

    private void UpdatePopupLayoutTokenSubscription()
    {
        _popupLayoutTokens?.Dispose();
        _popupLayoutTokens = IsPopupLayoutTokenEnabled ? s_popupLayoutTokenResourceKeys.Observe(this, RefreshPopupLayout) : null;
        RefreshPopupLayout();
    }

    private void RefreshPopupLayout()
    {
        var height = CandidatePopupLayoutTokenResourceKeys.ReadLength(_popupLayoutTokens?.GetValue(0), _themedRowHeight);
        var rawPadding = _popupLayoutTokens?.GetValue(1);
        Thickness? padding = rawPadding is null || ReferenceEquals(rawPadding, AvaloniaProperty.UnsetValue)
            ? null
            : CandidatePopupLayoutTokenResourceKeys.ReadPadding(rawPadding, _themedPopupPadding ?? default);
        var previous = (ItemHeight, PopupContentPadding);
        _updatingPopupLayout = true;
        try
        {
            // ItemHeight still feeds the realized item bindings. Both template values keep their theme priority.
            SetPopupLayoutValue(ItemHeightProperty, height, ref _themedRowHeight, ref _rowHeightStyleValue);
            SetPopupLayoutValue(PopupContentPaddingProperty, padding, ref _themedPopupPadding, ref _popupPaddingStyleValue);
        }
        finally
        {
            _updatingPopupLayout = false;
        }
        if (!previous.Equals((ItemHeight, PopupContentPadding)))
        {
            ConfigureMaxDropdownHeight();
        }
    }

    private void SetPopupLayoutValue<T>(
        StyledProperty<T> property, T? value, ref T? previous, ref IDisposable? styleValue)
        where T : struct
    {
        if (Nullable.Equals(previous, value))
        {
            return;
        }
        var oldStyleValue = styleValue;
        styleValue = value is { } resolved ? SetValue(property, resolved, BindingPriority.Style) : null;
        previous = value;
        oldStyleValue?.Dispose();
    }

    /// <summary>
    /// Opens the popup from code, following <c>IsDropDownOpen</c>. The template no longer binds <c>IsOpen</c>:
    /// a binding evaluated during template inflation opened the popup before the mask was suppressed, which
    /// left the mask in place for a pinned popup. The shared <c>AbstractSelect</c> follows the same
    /// convention.
    /// </summary>
    private void OpenPopup()
    {
        if (_popup is { IsOpen: false })
        {
            _popup.IsOpen = true;
        }
    }

    private void ClosePopup()
    {
        if (_popup is { IsOpen: true })
        {
            _popup.IsOpen = false;
        }
    }

    private void HandlePopupClosedBeforeBase(object? sender, EventArgs e)
    {
        _suppressBasePopupClosedFocusSteal = IsEditable;
    }

    /// <summary>
    /// Clears the open state of the control when the popup closed itself (a light-dismiss outside click or
    /// Escape). A TwoWay <c>IsOpen</c> binding in the template used to write this back; now that opening and
    /// closing are handled in code, it must be done explicitly, or the state stays open.
    /// </summary>
    private void HandlePopupClosed(object? sender, EventArgs e)
    {
        _suppressBasePopupClosedFocusSteal = false;
        // Business open is already false during exit motion. Publish the latest query after the physical
        // host has finished closing, but only when one is pending.
        RefreshStaleFilteredItemVisibility();
        if (!IsDropDownOpen)
        {
            return;
        }

        if (IsPopupPinnedOpen && _popupLifecycleCloseDepth == 0)
        {
            // Pinned semantics: an outside click or Escape does not change the effective open state. The
            // shared Popup suppresses the physical close and converges again while it is pinned, so this
            // branch is normally not reached. If it is reached because the anchor or the TopLevel became
            // invalid, the requested open state is kept by design and the business state is not written;
            // a reattach or a pin change opens the popup again.
            return;
        }

        SetCurrentValue(IsDropDownOpenProperty, false);
    }

    private void FocusEditableTextBox(NavigationMethod navigationMethod)
    {
        if (!IsEditable || _editableTextBox == null)
        {
            return;
        }

        var wasAlreadyFocused = _editableTextBox.IsFocused;
        if (!wasAlreadyFocused)
        {
            _editableTextBox.Focus(navigationMethod);
        }

        if (wasAlreadyFocused)
        {
            CollapseEditableFilterFullSelection();
        }
        else
        {
            NormalizeEditableFilterInitialFocusSelection();
        }
    }

    private void NormalizeEditableFilterInitialFocusSelection()
    {
        if (!CollapseEditableFilterFullSelection())
        {
            MoveEditableFilterInitialCaretToTextEnd();
        }
    }

    private bool CollapseEditableFilterFullSelection()
    {
        if (!IsEffectiveFilterEnabled || _editableTextBox == null)
        {
            return false;
        }

        var textLength = _editableTextBox.Text?.Length ?? 0;
        if (textLength == 0)
        {
            return false;
        }

        var selectionStart = _editableTextBox.SelectionStart;
        var selectionEnd   = _editableTextBox.SelectionEnd;
        var isFullSelection = (selectionStart == 0 && selectionEnd == textLength) ||
                              (selectionStart == textLength && selectionEnd == 0);
        if (!isFullSelection)
        {
            return false;
        }

        _editableTextBox.SelectionStart = textLength;
        _editableTextBox.SelectionEnd   = textLength;
        _editableTextBox.CaretIndex     = textLength;
        return true;
    }

    private void MoveEditableFilterInitialCaretToTextEnd()
    {
        if (!IsEffectiveFilterEnabled || _editableTextBox == null)
        {
            return;
        }

        var textLength = _editableTextBox.Text?.Length ?? 0;
        if (textLength == 0 ||
            _editableTextBox.CaretIndex != 0 ||
            _editableTextBox.SelectionStart != 0 ||
            _editableTextBox.SelectionEnd != 0)
        {
            return;
        }

        _editableTextBox.SelectionStart = textLength;
        _editableTextBox.SelectionEnd   = textLength;
        _editableTextBox.CaretIndex     = textLength;
    }

    private void HandleItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ++_itemsRevision;
        ClearCandidateItemSelection();
        RefreshFilteredItemVisibility();
    }

    private void HandlePopupOpened(object? sender, EventArgs e)
    {
        RefreshStaleFilteredItemVisibility();

        if (IsEditable)
        {
            FocusEditableTextBox(NavigationMethod.Unspecified);
        }
        else if (TopLevel.GetTopLevel(this)?.FocusManager.GetFocusedElement() is Visual focusedVisual &&
                 _popup?.IsInsidePopup(focusedVisual) == true)
        {
            Focus(NavigationMethod.Unspecified);
        }
    }

    private void HandleEditableTextBoxTextInput(TextInputEventArgs e)
    {
        if (!IsEffectiveFilterEnabled ||
            !ReferenceEquals(e.Source, _editableTextBox) ||
            _editableTextBox?.IsFocused != true ||
            IsDropDownOpen)
        {
            return;
        }

        SetCurrentValue(IsDropDownOpenProperty, true);
    }

    private void CaptureEditableTextBoxUserEditKeyDown(KeyEventArgs e)
    {
        _editableTextBeforeUserEditKeyDown = IsEditableTextBoxUserEditKey(e)
            ? _editableTextBox?.Text ?? string.Empty
            : null;
    }

    private void HandleEditableTextBoxUserEditKeyDown(KeyEventArgs e)
    {
        var textBefore = _editableTextBeforeUserEditKeyDown;
        _editableTextBeforeUserEditKeyDown = null;

        if (textBefore == null ||
            !IsEffectiveFilterEnabled ||
            !ReferenceEquals(e.Source, _editableTextBox) ||
            _editableTextBox?.IsFocused != true)
        {
            return;
        }

        var textAfter = _editableTextBox.Text ?? string.Empty;
        if (textAfter == textBefore)
        {
            return;
        }

        UpdateDropDownFromUserTextEdit(textAfter);
    }

    private bool IsEditableTextBoxUserEditKey(KeyEventArgs e)
    {
        if (!IsEffectiveFilterEnabled ||
            !ReferenceEquals(e.Source, _editableTextBox) ||
            _editableTextBox?.IsFocused != true)
        {
            return false;
        }

        var text            = _editableTextBox.Text ?? string.Empty;
        var selectionLength = Math.Abs(_editableTextBox.SelectionStart - _editableTextBox.SelectionEnd);
        var caretIndex      = _editableTextBox.CaretIndex;

        return e.Key switch
        {
            Key.Back   => selectionLength > 0 || caretIndex > 0,
            Key.Delete => selectionLength > 0 || caretIndex < text.Length,
            Key.X      => HasCommandModifier(e.KeyModifiers) && selectionLength > 0,
            Key.V      => HasCommandModifier(e.KeyModifiers),
            _          => false
        };
    }

    private void UpdateDropDownFromUserTextEdit(string text)
    {
        SetCurrentValue(IsDropDownOpenProperty, !string.IsNullOrEmpty(text));
    }

    private static bool HasCommandModifier(KeyModifiers modifiers)
    {
        return modifiers.HasFlag(KeyModifiers.Control) ||
               modifiers.HasFlag(KeyModifiers.Meta);
    }
}

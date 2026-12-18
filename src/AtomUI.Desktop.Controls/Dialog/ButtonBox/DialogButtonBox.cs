using System.Collections.Specialized;
using AtomUI.Controls;
using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Lays out the action buttons of a dialog: the standard buttons selected by <see cref="StandardButtons" />
/// and the buttons of <see cref="CustomButtons" />.
/// </summary>
/// <remarks>
/// Buttons are placed by <see cref="DialogButton.Role" />. Accept, yes, reject and no buttons go to the right
/// group, destructive buttons to the center group, and help, reset, apply and action buttons go to the left
/// group. Custom buttons with <see cref="DialogButtonRole.CustomRole" /> go to the right group, after the
/// others.
/// </remarks>
public class DialogButtonBox : TemplatedControl, IMotionAwareControl
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="StandardButtons" /> property.
    /// </summary>
    public static readonly StyledProperty<DialogStandardButton> StandardButtonsProperty =
        AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton>(nameof(StandardButtons), DialogStandardButton.None);

    /// <summary>
    /// Identifies the <see cref="DefaultStandardButton" /> property.
    /// </summary>
    public static readonly StyledProperty<DialogStandardButton?> DefaultStandardButtonProperty =
        AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton?>(nameof(DefaultStandardButton));

    /// <summary>
    /// Identifies the <see cref="EscapeStandardButton" /> property.
    /// </summary>
    public static readonly StyledProperty<DialogStandardButton?> EscapeStandardButtonProperty =
        AvaloniaProperty.Register<DialogButtonBox, DialogStandardButton?>(nameof(EscapeStandardButton));

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<DialogButtonBox>();

    /// <summary>
    /// Identifies the <see cref="OkButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> OkButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(OkButtonText));

    /// <summary>
    /// Identifies the <see cref="OpenButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> OpenButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(OpenButtonText));

    /// <summary>
    /// Identifies the <see cref="SaveButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SaveButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(SaveButtonText));

    /// <summary>
    /// Identifies the <see cref="CancelButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> CancelButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(CancelButtonText));

    /// <summary>
    /// Identifies the <see cref="CloseButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> CloseButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(CloseButtonText));

    /// <summary>
    /// Identifies the <see cref="DiscardButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> DiscardButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(DiscardButtonText));

    /// <summary>
    /// Identifies the <see cref="ApplyButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ApplyButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(ApplyButtonText));

    /// <summary>
    /// Identifies the <see cref="ResetButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ResetButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(ResetButtonText));

    /// <summary>
    /// Identifies the <see cref="ReloadButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> ReloadButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(ReloadButtonText));

    /// <summary>
    /// Identifies the <see cref="RestoreDefaultsButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> RestoreDefaultsButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(RestoreDefaultsButtonText));

    /// <summary>
    /// Identifies the <see cref="HelpButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> HelpButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(HelpButtonText));

    /// <summary>
    /// Identifies the <see cref="SaveAllButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> SaveAllButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(SaveAllButtonText));

    /// <summary>
    /// Identifies the <see cref="YesButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> YesButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(YesButtonText));

    /// <summary>
    /// Identifies the <see cref="YesToAllButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> YesToAllButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(YesToAllButtonText));

    /// <summary>
    /// Identifies the <see cref="NoButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> NoButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(NoButtonText));

    /// <summary>
    /// Identifies the <see cref="NoToAllButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> NoToAllButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(NoToAllButtonText));

    /// <summary>
    /// Identifies the <see cref="AbortButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> AbortButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(AbortButtonText));

    /// <summary>
    /// Identifies the <see cref="RetryButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> RetryButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(RetryButtonText));

    /// <summary>
    /// Identifies the <see cref="IgnoreButtonText" /> property.
    /// </summary>
    public static readonly StyledProperty<string?> IgnoreButtonTextProperty =
        AvaloniaProperty.Register<DialogButtonBox, string?>(nameof(IgnoreButtonText));

    /// <summary>
    /// Selects the standard buttons the box creates, in addition to <see cref="CustomButtons" />. The default is
    /// an empty set, which creates none.
    /// </summary>
    /// <remarks>
    /// Each standard button takes its text from the text property of its kind, such as
    /// <see cref="OkButtonText" /> for <see cref="DialogStandardButton.Ok" />.
    /// </remarks>
    public DialogStandardButton StandardButtons
    {
        get => GetValue(StandardButtonsProperty);
        set => SetValue(StandardButtonsProperty, value);
    }

    /// <summary>
    /// The standard button for Enter. The default, <see langword="null" />, infers the action from
    /// <see cref="StandardButtons" />. Set <see cref="DialogStandardButton.None" /> to disable the shortcut.
    /// </summary>
    public DialogStandardButton? DefaultStandardButton
    {
        get => GetValue(DefaultStandardButtonProperty);
        set => SetValue(DefaultStandardButtonProperty, value);
    }

    /// <summary>
    /// The standard button for Escape. The default, <see langword="null" />, infers the action from
    /// <see cref="StandardButtons" />. Set <see cref="DialogStandardButton.None" /> to disable the shortcut.
    /// </summary>
    public DialogStandardButton? EscapeStandardButton
    {
        get => GetValue(EscapeStandardButtonProperty);
        set => SetValue(EscapeStandardButtonProperty, value);
    }

    /// <summary>
    /// Whether the standard buttons the box creates animate their state changes. The value is relayed to each of
    /// them; the buttons in <see cref="CustomButtons" /> keep their own. The theme takes it from the
    /// <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Ok" />. While it is not set on the box,
    /// the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? OkButtonText
    {
        get => GetValue(OkButtonTextProperty);
        set => SetValue(OkButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Open" />. While it is not set on the box,
    /// the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? OpenButtonText
    {
        get => GetValue(OpenButtonTextProperty);
        set => SetValue(OpenButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Save" />. While it is not set on the box,
    /// the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? SaveButtonText
    {
        get => GetValue(SaveButtonTextProperty);
        set => SetValue(SaveButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Cancel" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? CancelButtonText
    {
        get => GetValue(CancelButtonTextProperty);
        set => SetValue(CancelButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Close" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? CloseButtonText
    {
        get => GetValue(CloseButtonTextProperty);
        set => SetValue(CloseButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Discard" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? DiscardButtonText
    {
        get => GetValue(DiscardButtonTextProperty);
        set => SetValue(DiscardButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Apply" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? ApplyButtonText
    {
        get => GetValue(ApplyButtonTextProperty);
        set => SetValue(ApplyButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Reset" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? ResetButtonText
    {
        get => GetValue(ResetButtonTextProperty);
        set => SetValue(ResetButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Reload" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? ReloadButtonText
    {
        get => GetValue(ReloadButtonTextProperty);
        set => SetValue(ReloadButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.RestoreDefaults" />. While it is not set
    /// on the box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? RestoreDefaultsButtonText
    {
        get => GetValue(RestoreDefaultsButtonTextProperty);
        set => SetValue(RestoreDefaultsButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Help" />. While it is not set on the box,
    /// the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? HelpButtonText
    {
        get => GetValue(HelpButtonTextProperty);
        set => SetValue(HelpButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.SaveAll" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? SaveAllButtonText
    {
        get => GetValue(SaveAllButtonTextProperty);
        set => SetValue(SaveAllButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Yes" />. While it is not set on the box,
    /// the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? YesButtonText
    {
        get => GetValue(YesButtonTextProperty);
        set => SetValue(YesButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.YesToAll" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? YesToAllButtonText
    {
        get => GetValue(YesToAllButtonTextProperty);
        set => SetValue(YesToAllButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.No" />. While it is not set on the box,
    /// the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? NoButtonText
    {
        get => GetValue(NoButtonTextProperty);
        set => SetValue(NoButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.NoToAll" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? NoToAllButtonText
    {
        get => GetValue(NoToAllButtonTextProperty);
        set => SetValue(NoToAllButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Abort" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? AbortButtonText
    {
        get => GetValue(AbortButtonTextProperty);
        set => SetValue(AbortButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Retry" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? RetryButtonText
    {
        get => GetValue(RetryButtonTextProperty);
        set => SetValue(RetryButtonTextProperty, value);
    }

    /// <summary>
    /// Text of the standard button for <see cref="DialogStandardButton.Ignore" />. While it is not set on the
    /// box, the theme supplies the localized text; a value set on the box replaces it.
    /// </summary>
    public string? IgnoreButtonText
    {
        get => GetValue(IgnoreButtonTextProperty);
        set => SetValue(IgnoreButtonTextProperty, value);
    }

    /// <summary>
    /// The buttons the caller supplies, shown in addition to the standard buttons. Each goes to the group of its
    /// <see cref="DialogButton.Role" /> and raises the same click events; a button listed more than once is
    /// shown once. The layout follows each change of the collection.
    /// </summary>
    /// <remarks>
    /// A hosted box displays the owning <see cref="Dialog.CustomButtons" /> collection directly.
    /// </remarks>
    public AvaloniaList<DialogButton> CustomButtons => _customButtons ??= new();

    #endregion

    #region 公共事件定义

    /// <summary>
    /// Raised when a button with the <see cref="DialogButtonRole.AcceptRole" /> role is clicked, after
    /// <see cref="Clicked" />. A button with the <see cref="DialogButtonRole.YesRole" /> role does not raise it.
    /// </summary>
    public event EventHandler? Accepted;
    /// <summary>
    /// Raised when any button in the box is clicked, before the event of the button's role. The argument carries
    /// the clicked button as <see cref="DialogButtonClickedEventArgs.SourceButton" />. Setting
    /// <see cref="DialogButtonClickedEventArgs.Handled" /> does not keep the role event from being raised.
    /// </summary>
    public event EventHandler<DialogButtonClickedEventArgs>? Clicked;
    /// <summary>
    /// Raised when a button with the <see cref="DialogButtonRole.HelpRole" /> role is clicked, after
    /// <see cref="Clicked" />.
    /// </summary>
    public event EventHandler? HelpRequested;
    /// <summary>
    /// Raised when a button with the <see cref="DialogButtonRole.RejectRole" /> role is clicked, after
    /// <see cref="Clicked" />. A button with the <see cref="DialogButtonRole.NoRole" /> role does not raise it.
    /// </summary>
    public event EventHandler? Rejected;

    #endregion

    #region 内部协作 API

    internal event EventHandler? EffectiveButtonsChanged;

    internal IReadOnlyList<DialogButton> EffectiveButtons => _effectiveButtons;

    internal static DialogStandardButton ResolveDefaultButton(DialogStandardButton buttons) => buttons switch
    {
        DialogStandardButton.Ok or DialogStandardButton.OkCancel => DialogStandardButton.Ok,
        DialogStandardButton.YesNo or DialogStandardButton.YesNoCancel => DialogStandardButton.Yes,
        DialogStandardButton.SaveCancel => DialogStandardButton.Save,
        DialogStandardButton.RetryCancel => DialogStandardButton.Retry,
        _ => DialogStandardButton.None
    };

    internal DialogStandardButton EffectiveDefaultButton => DefaultStandardButton ?? ResolveDefaultButton(StandardButtons);

    internal DialogStandardButton EffectiveEscapeButton => EscapeStandardButton ??
        (StandardButtons == DialogStandardButton.YesNo
            ? DialogStandardButton.No
            : StandardButtons & DialogStandardButton.Cancel);

    internal void UseCustomButtons(AvaloniaList<DialogButton> buttons)
    {
        if (ReferenceEquals(_customButtons, buttons))
        {
            return;
        }

        if (_customButtons is not null)
        {
            _customButtons.CollectionChanged -= HandleCustomButtonsChanged;
        }

        _customButtons = buttons;
        if (_rightGroup is not null)
        {
            _customButtons.CollectionChanged += HandleCustomButtonsChanged;
            SynchronizeButtons();
        }
    }

    internal void ReleaseButtons()
    {
        ReleaseTemplateParts();
        _customButtons = null;
    }

    #endregion

    private static readonly (
        DialogStandardButton Type,
        DialogButtonRole Role,
        StyledProperty<string?> ContentProperty)[] StandardButtonDefinitions =
    {
        (DialogStandardButton.Ok, DialogButtonRole.AcceptRole, OkButtonTextProperty),
        (DialogStandardButton.Open, DialogButtonRole.AcceptRole, OpenButtonTextProperty),
        (DialogStandardButton.Save, DialogButtonRole.AcceptRole, SaveButtonTextProperty),
        (DialogStandardButton.SaveAll, DialogButtonRole.AcceptRole, SaveAllButtonTextProperty),
        (DialogStandardButton.Retry, DialogButtonRole.AcceptRole, RetryButtonTextProperty),
        (DialogStandardButton.Ignore, DialogButtonRole.AcceptRole, IgnoreButtonTextProperty),
        (DialogStandardButton.Yes, DialogButtonRole.YesRole, YesButtonTextProperty),
        (DialogStandardButton.YesToAll, DialogButtonRole.YesRole, YesToAllButtonTextProperty),
        (DialogStandardButton.Cancel, DialogButtonRole.RejectRole, CancelButtonTextProperty),
        (DialogStandardButton.Close, DialogButtonRole.RejectRole, CloseButtonTextProperty),
        (DialogStandardButton.Abort, DialogButtonRole.RejectRole, AbortButtonTextProperty),
        (DialogStandardButton.No, DialogButtonRole.NoRole, NoButtonTextProperty),
        (DialogStandardButton.NoToAll, DialogButtonRole.NoRole, NoToAllButtonTextProperty),
        (DialogStandardButton.Discard, DialogButtonRole.DestructiveRole, DiscardButtonTextProperty),
        (DialogStandardButton.Help, DialogButtonRole.HelpRole, HelpButtonTextProperty),
        (DialogStandardButton.Reset, DialogButtonRole.ResetRole, ResetButtonTextProperty),
        (DialogStandardButton.Reload, DialogButtonRole.ActionRole, ReloadButtonTextProperty),
        (DialogStandardButton.RestoreDefaults, DialogButtonRole.ResetRole, RestoreDefaultsButtonTextProperty),
        (DialogStandardButton.Apply, DialogButtonRole.ApplyRole, ApplyButtonTextProperty)
    };

    private DockPanel? _leftGroup;
    private DockPanel? _centerGroup;
    private DockPanel? _rightGroup;
    private AvaloniaList<DialogButton>? _customButtons;
    private readonly List<(DialogStandardButton Type, DialogButton Button, IDisposable Text, IDisposable Motion)> _standardButtons = new();
    private readonly List<DialogButton> _effectiveButtons = new();

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == StandardButtonsProperty)
        {
            SynchronizeButtons();
        }
        else if (change.Property == DefaultStandardButtonProperty)
        {
            foreach (var entry in _standardButtons)
            {
                entry.Button.ButtonType = entry.Type == EffectiveDefaultButton ? ButtonType.Primary : ButtonType.Default;
            }
            if (_standardButtons.Count != 0)
            {
                EffectiveButtonsChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        VisualChildren.CollectionChanged += HandleTemplateRemoved;
        _leftGroup = e.NameScope.Find<DockPanel>("PART_LeftGroup");
        _centerGroup = e.NameScope.Find<DockPanel>("PART_CenterGroup");
        _rightGroup = e.NameScope.Find<DockPanel>("PART_RightGroup");
        if (_rightGroup is not null)
        {
            CustomButtons.CollectionChanged += HandleCustomButtonsChanged;
        }
        SynchronizeButtons();
    }

    /// <summary>
    /// Measures the action groups at their natural width. A finite first measure splits the available
    /// width between the two star columns before the grid knows how much space each group needs.
    /// </summary>
    protected override Size MeasureOverride(Size availableSize)
    {
        return base.MeasureOverride(availableSize.WithWidth(double.PositiveInfinity));
    }

    private void HandleCustomButtonsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        SynchronizeButtons();
    }

    private void HandleButtonPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == DialogButton.RoleProperty)
        {
            SynchronizeButtons();
        }
    }

    private void SynchronizeStandardButtons()
    {
        var index = 0;
        var flags = StandardButtons;
        foreach (var definition in StandardButtonDefinitions)
        {
            if ((flags & definition.Type) == 0)
            {
                if (index < _standardButtons.Count && _standardButtons[index].Type == definition.Type)
                {
                    ReleaseStandardButton(index);
                }
                continue;
            }

            if (index == _standardButtons.Count || _standardButtons[index].Type != definition.Type)
            {
                var button = new DialogButton
                {
                    Role = definition.Role,
                    StandardButtonType = definition.Type,
                    ButtonType = definition.Type == EffectiveDefaultButton ? ButtonType.Primary : ButtonType.Default
                };
                // Each flag selects a different localized property at runtime. These generated
                // children have no template binding source and live until their flag or template goes away.
                var text = button.Bind(Button.ContentProperty, this.GetObservable(definition.ContentProperty),
                    BindingPriority.Template);
                var motion = button.Bind(Button.IsMotionEnabledProperty, this.GetObservable(IsMotionEnabledProperty));
                _standardButtons.Insert(index, (definition.Type, button, text, motion));
            }
            else
            {
                _standardButtons[index].Button.ButtonType = definition.Type == EffectiveDefaultButton
                    ? ButtonType.Primary : ButtonType.Default;
            }
            index++;
        }
    }

    private void ReleaseStandardButton(int index)
    {
        var entry = _standardButtons[index];
        _standardButtons.RemoveAt(index);
        // Click and close callbacks may retain the source button after teardown.
        var content = entry.Button.Content;
        var motion = entry.Button.IsMotionEnabled;
        entry.Text.Dispose();
        entry.Motion.Dispose();
        entry.Button.SetCurrentValue(Button.ContentProperty, content);
        entry.Button.SetCurrentValue(Button.IsMotionEnabledProperty, motion);
    }

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs change)
    {
        // A style change can unset and restore Template before layout reuses the same visual tree.
        if (change.Action == NotifyCollectionChangedAction.Remove)
        {
            ReleaseTemplateParts();
            EffectiveButtonsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void ReleaseTemplateParts()
    {
        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        if (_customButtons is not null)
        {
            _customButtons.CollectionChanged -= HandleCustomButtonsChanged;
        }
        foreach (var button in _effectiveButtons)
        {
            button.Click -= HandleButtonClicked;
            button.PropertyChanged -= HandleButtonPropertyChanged;
        }
        _effectiveButtons.Clear();
        _leftGroup?.Children.Clear();
        _centerGroup?.Children.Clear();
        _rightGroup?.Children.Clear();
        _leftGroup = null;
        _centerGroup = null;
        _rightGroup = null;
        while (_standardButtons.Count != 0)
        {
            ReleaseStandardButton(_standardButtons.Count - 1);
        }
    }

    private void SynchronizeButtons()
    {
        if (_leftGroup is null || _centerGroup is null || _rightGroup is null)
        {
            return;
        }

        SynchronizeStandardButtons();
        var ordered = new List<DialogButton>(_standardButtons.Count + CustomButtons.Count);
        // Keep the first standard and custom affirmative actions ahead of rejection.
        AppendFirstPair(ordered, DialogButtonRole.AcceptRole);
        AppendFirstPair(ordered, DialogButtonRole.YesRole);
        AppendRole(ordered, DialogButtonRole.RejectRole);
        AppendRole(ordered, DialogButtonRole.NoRole);
        AppendRole(ordered, DialogButtonRole.AcceptRole);
        AppendRole(ordered, DialogButtonRole.YesRole);
        AppendRole(ordered, DialogButtonRole.CustomRole);
        var center = ordered.Count;
        AppendRole(ordered, DialogButtonRole.DestructiveRole);
        var left = ordered.Count;
        AppendRole(ordered, DialogButtonRole.HelpRole);
        AppendRole(ordered, DialogButtonRole.ResetRole);
        AppendRole(ordered, DialogButtonRole.ApplyRole);
        AppendRole(ordered, DialogButtonRole.ActionRole);

        foreach (var button in _effectiveButtons)
        {
            if (!ordered.Contains(button))
            {
                button.Click -= HandleButtonClicked;
                button.PropertyChanged -= HandleButtonPropertyChanged;
                RemoveFromGroup(button);
            }
        }

        for (var index = 0; index < ordered.Count; index++)
        {
            var button = ordered[index];
            if (!_effectiveButtons.Contains(button))
            {
                button.Click += HandleButtonClicked;
                button.PropertyChanged += HandleButtonPropertyChanged;
            }
            var panel = index < center ? _rightGroup : index < left ? _centerGroup : _leftGroup;
            var position = index < center ? index : index < left ? index - center : index - left;
            if (ReferenceEquals(button.Parent, panel))
            {
                var previous = panel.Children.IndexOf(button);
                if (previous != position)
                {
                    panel.Children.Move(previous, position);
                }
            }
            else
            {
                RemoveFromGroup(button);
                DockPanel.SetDock(button, panel == _rightGroup ? Dock.Right : Dock.Left);
                panel.Children.Insert(position, button);
            }
        }

        _effectiveButtons.Clear();
        _effectiveButtons.AddRange(ordered);
        EffectiveButtonsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void RemoveFromGroup(DialogButton button)
    {
        if (button.Parent is Panel parent && (parent == _leftGroup || parent == _centerGroup || parent == _rightGroup))
        {
            parent.Children.Remove(button);
        }
    }

    private void AppendFirstPair(List<DialogButton> target, DialogButtonRole role)
    {
        foreach (var entry in _standardButtons)
        {
            if (entry.Button.Role == role)
            {
                target.Add(entry.Button);
                break;
            }
        }
        foreach (var button in CustomButtons)
        {
            if (button.Role == role)
            {
                target.Add(button);
                break;
            }
        }
    }

    private void AppendRole(List<DialogButton> target, DialogButtonRole role)
    {
        foreach (var entry in _standardButtons)
        {
            if (entry.Button.Role == role && !target.Contains(entry.Button))
            {
                target.Add(entry.Button);
            }
        }
        foreach (var button in CustomButtons)
        {
            if (button.Role == role && !target.Contains(button))
            {
                target.Add(button);
            }
        }
    }

    private void HandleButtonClicked(object? sender, EventArgs args)
    {
        if (sender is DialogButton button)
        {
            Clicked?.Invoke(this, new DialogButtonClickedEventArgs(button));
            if (button.Role == DialogButtonRole.AcceptRole)
            {
                Accepted?.Invoke(this, EventArgs.Empty);
            }
            else if (button.Role == DialogButtonRole.RejectRole)
            {
                Rejected?.Invoke(this, EventArgs.Empty);
            }
            else if (button.Role == DialogButtonRole.HelpRole)
            {
                HelpRequested?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}

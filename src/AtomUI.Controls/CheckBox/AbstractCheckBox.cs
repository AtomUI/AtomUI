using System.Collections.Specialized;
using AtomUI.Animations;
using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;

namespace AtomUI.Controls.Commons;

using AvaloniaCheckBox = Avalonia.Controls.CheckBox;

/// <summary>
/// Base class of the AtomUI check boxes. It adds state change motion, interaction feedback and form item
/// integration to the Avalonia check box.
/// </summary>
public abstract class AbstractCheckBox : AvaloniaCheckBox,
                                         IInteractionEffectAwareControl,
                                         IFormItemAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<AbstractCheckBox>();

    /// <summary>
    /// Identifies the <see cref="IsVisualFeedbackEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsVisualFeedbackEnabledProperty =
        InteractionEffectAwareControlProperty.IsVisualFeedbackEnabledProperty.AddOwner<AbstractCheckBox>();

    /// <summary>
    /// Enables the animated transitions of the indicator when the checked state changes. When the value is not set,
    /// the theme supplies it from the <c>EnableMotion</c> token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Enables the interaction feedback supplied by the design language. It can play only while
    /// <see cref="IsMotionEnabled" /> is <see langword="true" /> and the check box is enabled. When the value is not
    /// set, the theme supplies it from the <c>EnableInteractionEffect</c> token.
    /// </summary>
    /// <remarks>
    /// Only extra visual effects are affected. Hover and focus cues remain available.
    /// </remarks>
    public bool IsVisualFeedbackEnabled
    {
        get => GetValue(IsVisualFeedbackEnabledProperty);
        set => SetValue(IsVisualFeedbackEnabledProperty, value);
    }

    #endregion

    #region 内部协作 API

    // A compiled ancestor binding allocates a subscription chain for every generated item on
    // each source replacement. The direct parent supplies one scoped style value instead.
    // Removing that value restores the current theme and keeps local overrides intact.
    internal void UpdateGroupMotion()
    {
        var previous = _groupMotion;
        _groupMotion = Parent is AbstractCheckBoxGroup group
            ? SetValue(IsMotionEnabledProperty, group.IsMotionEnabled, BindingPriority.StyleTrigger)
            : null;
        previous?.Dispose();
    }

    #endregion

    private IDisposable? _groupMotion;
    private Control? _feedbackSurface;
    private EventHandler? _formValueChanged;

    static AbstractCheckBox()
    {
        ToggleInteractionFeedback.Configure<AbstractCheckBox>(static owner => owner._feedbackSurface ?? owner,
            static owner => owner.IsChecked == true, quick: true);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _feedbackSurface = e.NameScope.Find<Control>("Indicator");
        if (_feedbackSurface is not null)
        {
            VisualChildren.CollectionChanged += HandleTemplateRemoved;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsCheckedProperty)
        {
            if (Parent is AbstractCheckBoxGroup group)
            {
                group.HandleCheckBoxChanged(this);
            }
            _formValueChanged?.Invoke(this, EventArgs.Empty);
        }
        else if (change.Property == ParentProperty)
        {
            UpdateGroupMotion();
        }
        else if ((change.Property == IsMotionEnabledProperty && !IsMotionEnabled) ||
                 (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled))
        {
            CancelFeedback();
        }
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        CancelFeedback();
        base.OnDetachedFromVisualTree(e);
    }

    #region 实现 FormItem 接口

    /// <summary>
    /// Raised after <see cref="Avalonia.Controls.Primitives.ToggleButton.IsChecked" /> changed.
    /// </summary>
    event EventHandler? IFormItemAware.ValueChanged
    {
        add => _formValueChanged += value;
        remove => _formValueChanged -= value;
    }

    /// <summary>
    /// Called by the form system to assign a value to the check box.
    /// </summary>
    /// <param name="value">
    /// The value to assign: a <see cref="bool" /> or <see langword="null" />.
    /// </param>
    void IFormItemAware.SetFormValue(object? value) => NotifySetFormValue((bool?)value);

    /// <summary>
    /// Called by the form system to read the current value of the check box.
    /// </summary>
    /// <returns>
    /// The current value of <see cref="Avalonia.Controls.Primitives.ToggleButton.IsChecked" />.
    /// </returns>
    object? IFormItemAware.GetFormValue() => NotifyGetFormValue();

    /// <summary>
    /// Called by the form system to reset the check box. The check box ends up unchecked.
    /// </summary>
    void IFormItemAware.ClearFormValue() => NotifyClearFormValue();

    /// <summary>
    /// Called by the form system when the validation status of the form item changes.
    /// </summary>
    /// <param name="status">
    /// The current validation status.
    /// </param>
    void IFormItemAware.NotifyValidateStatus(FormValidateStatus status) => NotifyValidateStatus(status);

    /// <summary>
    /// Applies a value assigned by the form system. The default sets
    /// <see cref="Avalonia.Controls.Primitives.ToggleButton.IsChecked" /> with <c>SetCurrentValue</c>, so a binding on
    /// the property is kept.
    /// </summary>
    /// <param name="value">
    /// The value to assign, or <see langword="null" />.
    /// </param>
    protected virtual void NotifySetFormValue(bool? value)
    {
        SetCurrentValue(IsCheckedProperty, value);
    }

    /// <summary>
    /// Returns the value reported to the form system.
    /// </summary>
    /// <returns>
    /// The current value of <see cref="Avalonia.Controls.Primitives.ToggleButton.IsChecked" />.
    /// </returns>
    protected virtual bool? NotifyGetFormValue()
    {
        return IsChecked;
    }

    /// <summary>
    /// Resets the check box on behalf of the form system. The default unchecks it with <c>SetCurrentValue</c>.
    /// </summary>
    protected virtual void NotifyClearFormValue()
    {
        SetCurrentValue(IsCheckedProperty, false);
    }

    /// <summary>
    /// Called when the form system reports a new validation status. The default ignores the status.
    /// </summary>
    /// <param name="status">
    /// The validation status reported by the form system.
    /// </param>
    protected virtual void NotifyValidateStatus(FormValidateStatus status)
    {
    }
    #endregion

    private void HandleTemplateRemoved(object? sender, NotifyCollectionChangedEventArgs change)
    {
        // A temporary detach can unset Template and then reuse the same visuals. Only actual
        // removal retires the indicator and its state selectors on this check box.
        if (change.Action != NotifyCollectionChangedAction.Remove || _feedbackSurface is null)
        {
            return;
        }

        VisualChildren.CollectionChanged -= HandleTemplateRemoved;
        CancelFeedback();
        _feedbackSurface.ReleaseTemplatedParentTheme();
        _feedbackSurface = null;
    }

    private void CancelFeedback()
    {
        ToggleInteractionFeedback.Cancel(this);
        InteractionEffectHost.CancelFor(_feedbackSurface ?? this);
    }
}

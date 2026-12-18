using AtomUI.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A form that stacks its items in one column, or in one row while <see cref="FormLayout" /> is
/// <see cref="FormLayout.Inline" />, and wraps every item that is not a <see cref="FormItem" /> in one.
/// Only form items take part in the values, validation and submit of the form. The layout and style settings of
/// the form are bound to each item.
/// A <see cref="SubmitButton" /> or <see cref="ResetButton" /> inside the form submits or resets it, and the delete
/// button of an item removes the item from the form.
/// </summary>
public class Form : AbstractForm,
                    ICustomizableSizeTypeAware,
                    IMotionAwareControl,
                    IInputControlStyleVariantAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="ItemSpacing" /> property.
    /// </summary>
    public static readonly StyledProperty<double?> ItemSpacingProperty =
        AvaloniaProperty.Register<Form, double?>(nameof(ItemSpacing),
            validate: value => value is null || value >= 0 && double.IsFinite(value.Value));

    /// <summary>
    /// Identifies the <see cref="IsColonVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsColonVisibleProperty =
        AvaloniaProperty.Register<Form, bool>(
            nameof(IsColonVisible), true);

    /// <summary>
    /// Identifies the <see cref="BoxShadow" /> property.
    /// </summary>
    public static readonly StyledProperty<BoxShadows?> BoxShadowProperty =
        AvaloniaProperty.Register<Form, BoxShadows?>(nameof(BoxShadow));

    /// <summary>
    /// Identifies the <see cref="StyleVariant" /> property.
    /// </summary>
    public static readonly StyledProperty<InputControlStyleVariant> StyleVariantProperty =
        InputControlStyleVariantProperty.StyleVariantProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="IsMotionEnabled" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="SuccessFeedback" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> SuccessFeedbackProperty =
        FormValidateFeedback.SuccessFeedbackProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="SuccessFeedbackTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> SuccessFeedbackTemplateProperty =
        FormValidateFeedback.SuccessFeedbackTemplateProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="WarningFeedback" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> WarningFeedbackProperty =
        FormValidateFeedback.WarningFeedbackProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="WarningFeedbackTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> WarningFeedbackTemplateProperty =
        FormValidateFeedback.WarningFeedbackTemplateProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="ErrorFeedback" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ErrorFeedbackProperty =
        FormValidateFeedback.ErrorFeedbackProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="ErrorFeedbackTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ErrorFeedbackTemplateProperty =
        FormValidateFeedback.ErrorFeedbackTemplateProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="ValidatingFeedback" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> ValidatingFeedbackProperty =
        FormValidateFeedback.ValidatingFeedbackProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="ValidatingFeedbackTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> ValidatingFeedbackTemplateProperty =
        FormValidateFeedback.ValidatingFeedbackTemplateProperty.AddOwner<Form>();

    /// <summary>
    /// Identifies the <see cref="FeedbackTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> FeedbackTemplateProperty =
        AvaloniaProperty.Register<Form, IDataTemplate?>(nameof(FeedbackTemplate));

    /// <summary>
    /// Identifies the <see cref="LabelAlign" /> property.
    /// </summary>
    public static readonly StyledProperty<FormLabelAlign> LabelAlignProperty =
        AvaloniaProperty.Register<Form, FormLabelAlign>(nameof(LabelAlign), FormLabelAlign.Right);

    /// <summary>
    /// Identifies the <see cref="LabelWrapping" /> property.
    /// </summary>
    public static readonly StyledProperty<TextWrapping> LabelWrappingProperty =
        AvaloniaProperty.Register<Form, TextWrapping>(nameof(LabelWrapping), TextWrapping.NoWrap);

    /// <summary>
    /// Identifies the <see cref="CustomRequireMark" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CustomRequireMarkProperty =
        AvaloniaProperty.Register<Form, object?>(nameof(CustomRequireMark));

    /// <summary>
    /// Identifies the <see cref="CustomRequireMarkTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CustomRequireMarkTemplateProperty =
        AvaloniaProperty.Register<Form, IDataTemplate?>(nameof(CustomRequireMarkTemplate));

    /// <summary>
    /// Identifies the <see cref="CustomOptionalMark" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> CustomOptionalMarkProperty =
        AvaloniaProperty.Register<Form, object?>(nameof(CustomOptionalMark));

    /// <summary>
    /// Identifies the <see cref="CustomOptionalMarkTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> CustomOptionalMarkTemplateProperty =
        AvaloniaProperty.Register<Form, IDataTemplate?>(nameof(CustomOptionalMarkTemplate));

    /// <summary>
    /// Identifies the <see cref="LabelColInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<MediaBreakGridLength?> LabelColInfoProperty =
        AvaloniaProperty.Register<Form, MediaBreakGridLength?>(nameof(LabelColInfo));

    /// <summary>
    /// Identifies the <see cref="WrapperColInfo" /> property.
    /// </summary>
    public static readonly StyledProperty<MediaBreakGridLength?> WrapperColInfoProperty =
        AvaloniaProperty.Register<Form, MediaBreakGridLength?>(nameof(WrapperColInfo));

    /// <summary>
    /// Identifies the <see cref="ErrorMessageForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> ErrorMessageForegroundProperty =
        AvaloniaProperty.Register<Form, IBrush?>(nameof(ErrorMessageForeground));

    /// <summary>
    /// Identifies the <see cref="WarningMessageForeground" /> property.
    /// </summary>
    public static readonly StyledProperty<IBrush?> WarningMessageForegroundProperty =
        AvaloniaProperty.Register<Form, IBrush?>(nameof(WarningMessageForeground));

    /// <summary>
    /// Identifies the <see cref="MinItemCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int> MinItemCountProperty =
        AvaloniaProperty.Register<Form, int>(nameof(MinItemCount), 1);

    /// <summary>
    /// Identifies the <see cref="ItemDeleteButtonIcon" /> property.
    /// </summary>
    public static readonly StyledProperty<IIconTemplate?> ItemDeleteButtonIconProperty =
        AvaloniaProperty.Register<Form, IIconTemplate?>(nameof(ItemDeleteButtonIcon));

    /// <summary>
    /// Identifies the <see cref="IsDeleteButtonVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsDeleteButtonVisibleProperty =
        AvaloniaProperty.Register<Form, bool>(nameof(IsDeleteButtonVisible));

    /// <summary>
    /// Identifies the <see cref="IsLabelVisible" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsLabelVisibleProperty =
        AvaloniaProperty.Register<Form, bool>(nameof(IsLabelVisible), true);

    /// <summary>
    /// Gets or sets the space between items. The default, <see langword="null" />, uses the theme spacing
    /// for the current layout. In stacked layouts help and validation messages occupy this space and can
    /// grow beyond it. Inline items use the spacing horizontally.
    /// </summary>
    public double? ItemSpacing
    {
        get => GetValue(ItemSpacingProperty);
        set => SetValue(ItemSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets whether a colon is shown after the label text of an item, which applies only in the horizontal
    /// item layout. The default is <see langword="true" />.
    /// The value is set on the form and bound to every item.
    /// </summary>
    public bool IsColonVisible
    {
        get => GetValue(IsColonVisibleProperty);
        set => SetValue(IsColonVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets the shadow drawn outside the frame that surrounds the items of the form.
    /// <see langword="null" />, the default, draws no shadow.
    /// </summary>
    public BoxShadows? BoxShadow
    {
        get => GetValue(BoxShadowProperty);
        set => SetValue(BoxShadowProperty, value);
    }

    /// <summary>
    /// Gets or sets the style variant that every item relays to its content while the content implements
    /// <see cref="IInputControlStyleVariantAware" />. The value is set on the form and bound to every item.
    /// </summary>
    public InputControlStyleVariant StyleVariant
    {
        get => GetValue(StyleVariantProperty);
        set => SetValue(StyleVariantProperty, value);
    }

    /// <summary>
    /// Gets or sets the size that every item uses for its label area and delete button area and relays to a content
    /// that is size aware. The value is set on the form and bound to every item.
    /// The theme sets no value, so a cleared value falls back to the default of the shared size type property.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether motion is enabled for the items of the form. The value is bound to every item, which
    /// relays it to a content that is motion aware.
    /// The default comes from the <c>EnableMotion</c> token of the form, so clearing a value restores the token.
    /// </summary>
    public bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the content the validate feedback shows while an item is in the
    /// <see cref="FormValidateStatus.Success" /> state and <see cref="IsValidateFeedbackEnabled" /> is set.
    /// It is presented with <see cref="SuccessFeedbackTemplate" />. The default is <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(SuccessFeedbackTemplate))]
    public object? SuccessFeedback
    {
        get => GetValue(SuccessFeedbackProperty);
        set => SetValue(SuccessFeedbackProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the validate feedback while an item is in the
    /// <see cref="FormValidateStatus.Success" /> state, with <see cref="SuccessFeedback" /> as its data.
    /// The default Form theme builds a success-colored check-circle icon.
    /// </summary>
    public IDataTemplate? SuccessFeedbackTemplate
    {
        get => GetValue(SuccessFeedbackTemplateProperty);
        set => SetValue(SuccessFeedbackTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content the validate feedback shows while an item is in the
    /// <see cref="FormValidateStatus.Warning" /> state and <see cref="IsValidateFeedbackEnabled" /> is set.
    /// It is presented with <see cref="WarningFeedbackTemplate" />. The default is <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(WarningFeedbackTemplate))]
    public object? WarningFeedback
    {
        get => GetValue(WarningFeedbackProperty);
        set => SetValue(WarningFeedbackProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the validate feedback while an item is in the
    /// <see cref="FormValidateStatus.Warning" /> state, with <see cref="WarningFeedback" /> as its data.
    /// The default Form theme builds a warning-colored exclamation-circle icon.
    /// </summary>
    public IDataTemplate? WarningFeedbackTemplate
    {
        get => GetValue(WarningFeedbackTemplateProperty);
        set => SetValue(WarningFeedbackTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content the validate feedback shows while an item is in the
    /// <see cref="FormValidateStatus.Error" /> state and <see cref="IsValidateFeedbackEnabled" /> is set.
    /// It is presented with <see cref="ErrorFeedbackTemplate" />. The default is <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(ErrorFeedbackTemplate))]
    public object? ErrorFeedback
    {
        get => GetValue(ErrorFeedbackProperty);
        set => SetValue(ErrorFeedbackProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the validate feedback while an item is in the
    /// <see cref="FormValidateStatus.Error" /> state, with <see cref="ErrorFeedback" /> as its data.
    /// The default Form theme builds an error-colored close-circle icon.
    /// </summary>
    public IDataTemplate? ErrorFeedbackTemplate
    {
        get => GetValue(ErrorFeedbackTemplateProperty);
        set => SetValue(ErrorFeedbackTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content the validate feedback shows while an item is in the
    /// <see cref="FormValidateStatus.Validating" /> state and <see cref="IsValidateFeedbackEnabled" /> is set.
    /// It is presented with <see cref="ValidatingFeedbackTemplate" />. The default is <see langword="null" />.
    /// </summary>
    [DependsOn(nameof(ValidatingFeedbackTemplate))]
    public object? ValidatingFeedback
    {
        get => GetValue(ValidatingFeedbackProperty);
        set => SetValue(ValidatingFeedbackProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the validate feedback while an item is in the
    /// <see cref="FormValidateStatus.Validating" /> state, with <see cref="ValidatingFeedback" /> as its data.
    /// The default Form theme builds a spinning loading icon.
    /// </summary>
    public IDataTemplate? ValidatingFeedbackTemplate
    {
        get => GetValue(ValidatingFeedbackTemplateProperty);
        set => SetValue(ValidatingFeedbackTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the validate feedback of the items, with the form as its data. An item
    /// uses the result only when it is a <see cref="FormValidateFeedback" />, and hands it to its content only while
    /// <see cref="IsValidateFeedbackEnabled" /> is set.
    /// The default Form theme creates one bound to the feedback content and template properties of the form;
    /// <see langword="null" /> gives the items no feedback.
    /// </summary>
    public IDataTemplate? FeedbackTemplate
    {
        get => GetValue(FeedbackTemplateProperty);
        set => SetValue(FeedbackTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the horizontal alignment of the label text of the items. The vertical item layout left-aligns
    /// the label whatever the value is. The default is <see cref="FormLabelAlign.Right" />.
    /// The value is set on the form and copied to every item; a value set directly on an item overrides it.
    /// </summary>
    public FormLabelAlign LabelAlign
    {
        get => GetValue(LabelAlignProperty);
        set => SetValue(LabelAlignProperty, value);
    }

    /// <summary>
    /// Gets or sets how the label text of the items wraps. The value is set on the form and bound to every item.
    /// The default is <see cref="TextWrapping.NoWrap" />.
    /// </summary>
    public TextWrapping LabelWrapping
    {
        get => GetValue(LabelWrappingProperty);
        set => SetValue(LabelWrappingProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown as the required mark of the required items while <see cref="RequiredMark" /> is
    /// <see cref="FormRequiredMark.Customize" />. It is presented with <see cref="CustomRequireMarkTemplate" />.
    /// The value is set on the form and bound to every item; <see langword="null" />, the default, shows no mark.
    /// </summary>
    [DependsOn(nameof(CustomRequireMarkTemplate))]
    public object? CustomRequireMark
    {
        get => GetValue(CustomRequireMarkProperty);
        set => SetValue(CustomRequireMarkProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the required mark of the required items while <see cref="RequiredMark" />
    /// is <see cref="FormRequiredMark.Customize" />, with <see cref="CustomRequireMark" /> as its data.
    /// The default is <see langword="null" />.
    /// </summary>
    public IDataTemplate? CustomRequireMarkTemplate
    {
        get => GetValue(CustomRequireMarkTemplateProperty);
        set => SetValue(CustomRequireMarkTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the content shown as the optional mark of the items that are not required while
    /// <see cref="RequiredMark" /> is <see cref="FormRequiredMark.Customize" />. It is presented with
    /// <see cref="CustomOptionalMarkTemplate" />.
    /// The value is set on the form and bound to every item; <see langword="null" />, the default, shows no mark.
    /// </summary>
    [DependsOn(nameof(CustomOptionalMarkTemplate))]
    public object? CustomOptionalMark
    {
        get => GetValue(CustomOptionalMarkProperty);
        set => SetValue(CustomOptionalMarkProperty, value);
    }

    /// <summary>
    /// Gets or sets the template that builds the optional mark of the items that are not required while
    /// <see cref="RequiredMark" /> is <see cref="FormRequiredMark.Customize" />, with
    /// <see cref="CustomOptionalMark" /> as its data. The default is <see langword="null" />.
    /// </summary>
    public IDataTemplate? CustomOptionalMarkTemplate
    {
        get => GetValue(CustomOptionalMarkTemplateProperty);
        set => SetValue(CustomOptionalMarkTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the label column in the grid of the items, as a <see cref="MediaBreakGridLength" />.
    /// It applies only in the horizontal item layout. The value is set on the form and bound to every item;
    /// <see langword="null" />, the default, gives the label column a width of <c>1*</c>.
    /// </summary>
    public MediaBreakGridLength? LabelColInfo
    {
        get => GetValue(LabelColInfoProperty);
        set => SetValue(LabelColInfoProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the column that holds the content of the items, as a
    /// <see cref="MediaBreakGridLength" />. It applies only in the horizontal item layout. The value is set on the
    /// form and bound to every item; <see langword="null" />, the default, gives the column a width of <c>3*</c>.
    /// </summary>
    public MediaBreakGridLength? WrapperColInfo
    {
        get => GetValue(WrapperColInfoProperty);
        set => SetValue(WrapperColInfoProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of the validation error messages of the items. The value is bound to every item.
    /// The default comes from the <c>ColorErrorText</c> token of the form.
    /// </summary>
    public IBrush? ErrorMessageForeground
    {
        get => GetValue(ErrorMessageForegroundProperty);
        set => SetValue(ErrorMessageForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the foreground of the validation warning messages of the items. The value is bound to every
    /// item. The default comes from the <c>ColorWarningText</c> token of the form.
    /// </summary>
    public IBrush? WarningMessageForeground
    {
        get => GetValue(WarningMessageForegroundProperty);
        set => SetValue(WarningMessageForegroundProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of value items the form must exceed for the delete button to be shown on an item
    /// while <see cref="IsDeleteButtonVisible" /> is set. The default is <c>1</c>.
    /// Changes take effect immediately. The action column remains reserved while deletion is enabled.
    /// </summary>
    public int MinItemCount
    {
        get => GetValue(MinItemCountProperty);
        set => SetValue(MinItemCountProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon of the delete button of the items. The value is set on the form and bound to every
    /// item. The default Form theme uses an outlined minus-circle icon.
    /// </summary>
    public IIconTemplate? ItemDeleteButtonIcon
    {
        get => GetValue(ItemDeleteButtonIconProperty);
        set => SetValue(ItemDeleteButtonIconProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the items of the form show a delete button that removes the item from the form. The
    /// default is <see langword="false" />.
    /// The button itself is shown only on items that are value items, and only while the form holds more than
    /// <see cref="MinItemCount" /> of them.
    /// </summary>
    public bool IsDeleteButtonVisible
    {
        get => GetValue(IsDeleteButtonVisibleProperty);
        set => SetValue(IsDeleteButtonVisibleProperty, value);
    }

    /// <summary>
    /// Gets or sets whether items show their labels. The default is <see langword="true" />.
    /// When the label is hidden, the content spans the available width. An item can override the form setting.
    /// </summary>
    public bool IsLabelVisible
    {
        get => GetValue(IsLabelVisibleProperty);
        set => SetValue(IsLabelVisibleProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<Form, Orientation> FormLayoutOrientationProperty =
        AvaloniaProperty.RegisterDirect<Form, Orientation>(
            nameof(FormLayoutOrientation),
            o => o.FormLayoutOrientation);

    internal static readonly DirectProperty<Form, bool> IsEffectiveDeleteButtonVisibleProperty =
        AvaloniaProperty.RegisterDirect<Form, bool>(
            nameof(IsEffectiveDeleteButtonVisible),
            o => o.IsEffectiveDeleteButtonVisible,
            (o, v) => o.IsEffectiveDeleteButtonVisible = v);

    internal static readonly StyledProperty<double> DefaultItemSpacingProperty =
        AvaloniaProperty.Register<Form, double>(nameof(DefaultItemSpacing));

    internal static readonly DirectProperty<Form, double> EffectiveItemSpacingProperty =
        AvaloniaProperty.RegisterDirect<Form, double>(nameof(EffectiveItemSpacing), form => form.EffectiveItemSpacing);

    internal static readonly StyledProperty<double> FormLayoutSpacingProperty =
        AvaloniaProperty.Register<Form, double>(nameof(FormLayoutSpacing));

    private Orientation _formLayoutOrientation;

    internal Orientation FormLayoutOrientation
    {
        get => _formLayoutOrientation;
        set => SetAndRaise(FormLayoutOrientationProperty, ref _formLayoutOrientation, value);
    }

    private bool _isEffectiveDeleteButtonVisible;

    internal bool IsEffectiveDeleteButtonVisible
    {
        get => _isEffectiveDeleteButtonVisible;
        set => SetAndRaise(IsEffectiveDeleteButtonVisibleProperty, ref _isEffectiveDeleteButtonVisible, value);
    }

    internal double DefaultItemSpacing
    {
        get => GetValue(DefaultItemSpacingProperty);
        set => SetValue(DefaultItemSpacingProperty, value);
    }

    private double _effectiveItemSpacing;

    internal double EffectiveItemSpacing
    {
        get => _effectiveItemSpacing;
        private set => SetAndRaise(EffectiveItemSpacingProperty, ref _effectiveItemSpacing, value);
    }

    internal double FormLayoutSpacing
    {
        get => GetValue(FormLayoutSpacingProperty);
        set => SetValue(FormLayoutSpacingProperty, value);
    }

    #endregion

    static Form()
    {
        AffectsMeasure<Form>(SizeTypeProperty);
        AffectsMeasure<Form>(FormLayoutOrientationProperty);
        SubmitButton.SubmitEvent.AddClassHandler<Form>((form, args) => form.HandleSubmitButtonClick(args));
        ResetButton.ResetEvent.AddClassHandler<Form>((form, args) => form.HandleResetButtonClick(args));
    }

    public Form()
    {
        ConfigureFormLayoutOrientation();
    }

    /// <inheritdoc />
    protected override AbstractFormItem CreateFormItem() => new FormItem();

    /// <summary>
    /// Returns whether the item needs a container: every item does, except one that is itself a
    /// <see cref="FormItem" />, which is its own container.
    /// </summary>
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey)
    {
        return NeedsContainer<FormItem>(item, out recycleKey);
    }

    /// <summary>
    /// After the base class registers the field, calls <see cref="PrepareFormItem" />. An attached item takes part in values, validation and submit.
    /// An override must call the base method, otherwise the item stays detached from the form.
    /// </summary>
    /// <param name="container">
    /// The container created for the item. It must be a <see cref="FormItem" />.
    /// </param>
    /// <param name="item">
    /// The item the container was created for.
    /// </param>
    /// <param name="index">
    /// The index of the item in the items of the form.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="container" /> is not a <see cref="FormItem" />.
    /// </exception>
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is FormItem formItem)
        {
            PrepareFormItem(formItem, item, index);
        }
        else
        {
            throw new ArgumentOutOfRangeException(nameof(container), "The container type is incorrect, it must be type FormItem.");
        }
    }

    /// <summary>
    /// Called at the end of <see cref="PrepareContainerForItemOverride" />, after field registration. The base method does nothing.
    /// </summary>
    /// <param name="formItem">
    /// The form item created for the item, already bound to the form.
    /// </param>
    /// <param name="item">
    /// The item the form item was created for.
    /// </param>
    /// <param name="index">
    /// The index of the item in the items of the form.
    /// </param>
    protected virtual void PrepareFormItem(FormItem formItem, object? item, int index)
    {
    }

    /// <summary>
    /// Updates layout orientation when the layout changes and the delete-button threshold when configured.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FormLayoutProperty)
        {
            ConfigureFormLayoutOrientation();
        }
        else if (change.Property == ItemSpacingProperty || change.Property == DefaultItemSpacingProperty)
        {
            EffectiveItemSpacing = ItemSpacing ?? DefaultItemSpacing;
        }
        else if (change.Property == IsDeleteButtonVisibleProperty || change.Property == MinItemCountProperty)
        {
            UpdateDeleteButtonVisibility();
        }
    }

    #region 内部协作 API

    internal override void OnFieldsChanged()
    {
        base.OnFieldsChanged();
        UpdateDeleteButtonVisibility();
    }

    #endregion

    private void ConfigureFormLayoutOrientation()
    {
        FormLayoutOrientation = (FormLayout == FormLayout.Horizontal || FormLayout == FormLayout.Vertical) ? Orientation.Vertical : Orientation.Horizontal;
    }

    private void HandleSubmitButtonClick(RoutedEventArgs args)
    {
        Submit();
        args.Handled = true;
    }

    private void HandleResetButtonClick(RoutedEventArgs args)
    {
        Reset();
        args.Handled = true;
    }

    private void UpdateDeleteButtonVisibility()
    {
        if (IsDeleteButtonVisible)
        {
            var count = 0;
            foreach (var item in GetFormItems())
            {
                if (item.IsValueItem && ++count > MinItemCount)
                {
                    IsEffectiveDeleteButtonVisible = true;
                    return;
                }
            }
        }
        IsEffectiveDeleteButtonVisible = false;
    }
}

using System.Collections;
using AtomUI.Controls;
using AtomUI.Theme;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;

namespace AtomUI.Desktop.Controls;

using ControlList = Avalonia.Controls.Controls;

// A Token-owner transparent part: CardTabsContent is the tabs body of a Card and has no Own Tokens, so its theme reads the
// Card TokenResource; Controls[Card] reaches the tab bar edge padding and the tab content padding. The hosted TabControl
// keeps its own identity.
/// <summary>
/// Tabs body for the content of a <see cref="Card" />: a tab bar with the tabs declared in <see cref="Items" /> or
/// supplied by <see cref="TabItemsSource" />, and below it the content of the selected tab. The tabs are shown by
/// a <see cref="TabControl" /> inside the template.
/// </summary>
[TokenOwnerTransparent]
public class CardTabsContent : TemplatedControl
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="TabBarExtraContent" /> property.
    /// </summary>
    public static readonly StyledProperty<object?> TabBarExtraContentProperty = 
        AvaloniaProperty.Register<CardTabsContent, object?>(nameof (TabBarExtraContent));
    
    /// <summary>
    /// Identifies the <see cref="TabBarExtraContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TabBarExtraContentTemplateProperty = 
        AvaloniaProperty.Register<CardTabsContent, IDataTemplate?>(nameof (TabBarExtraContentTemplate));
    
    /// <summary>
    /// Identifies the <see cref="TabItemsSource" /> property.
    /// </summary>
    public static readonly StyledProperty<IEnumerable?> TabItemsSourceProperty = 
        AvaloniaProperty.Register<CardTabsContent, IEnumerable?>(nameof (TabItemsSource));
    
    /// <summary>
    /// Identifies the <see cref="TabItemTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> TabItemTemplateProperty = 
        AvaloniaProperty.Register<CardTabsContent, IDataTemplate?>(nameof (TabItemTemplate));
    
    /// <summary>
    /// Extra content shown at the end of the tab bar, for example a link to more options, or
    /// <see langword="null" /> to show none.
    /// </summary>
    public object? TabBarExtraContent
    {
        get => GetValue(TabBarExtraContentProperty);
        set => SetValue(TabBarExtraContentProperty, value);
    }
    
    /// <summary>
    /// Template that presents <see cref="TabBarExtraContent" /> when it is data and not a control.
    /// </summary>
    public IDataTemplate? TabBarExtraContentTemplate
    {
        get => GetValue(TabBarExtraContentTemplateProperty);
        set => SetValue(TabBarExtraContentTemplateProperty,  value);
    }
    
    /// <summary>
    /// When non-null, this source takes precedence over the tabs declared in
    /// <see cref="Items" />. Each item is presented by <see cref="TabItemTemplate" />.
    /// </summary>
    public IEnumerable? TabItemsSource
    {
        get => GetValue(TabItemsSourceProperty);
        set => SetValue(TabItemsSourceProperty,  value);
    }
    
    /// <summary>
    /// Template that builds a tab from one item of <see cref="TabItemsSource" />. Its data type is taken from the type
    /// of the items, so its bindings can be compiled against that type.
    /// </summary>
    [InheritDataTypeFromItems(nameof(TabItemsSource))]
    public IDataTemplate? TabItemTemplate
    {
        get => GetValue(TabItemTemplateProperty);
        set => SetValue(TabItemTemplateProperty,  value);
    }

    /// <summary>
    /// Tabs used when <see cref="TabItemsSource" /> is null. Clearing the external source restores these items.
    /// </summary>
    [Content]
    public ControlList Items { get; } = new();

    /// <summary>
    /// Size step of the tabs body; selects the padding of the tab content and the padding at both ends of the tab bar.
    /// A <see cref="Card" /> that shows this content provides its <see cref="Card.SizeType" /> as the default. Unset, the value is <c>Middle</c>.
    /// </summary>
    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }
    
    #endregion

    #region 内部属性定义

    internal static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<CardTabsContent>();

    internal static readonly StyledProperty<bool> IsMotionEnabledProperty =
        MotionAwareControlProperty.IsMotionEnabledProperty.AddOwner<CardTabsContent>();

    internal static readonly DirectProperty<CardTabsContent, IEnumerable> EffectiveItemsProperty =
        AvaloniaProperty.RegisterDirect<CardTabsContent, IEnumerable>(
            nameof(EffectiveItems), content => content.EffectiveItems);

    internal bool IsMotionEnabled
    {
        get => GetValue(IsMotionEnabledProperty);
        set => SetValue(IsMotionEnabledProperty, value);
    }

    internal IEnumerable EffectiveItems => TabItemsSource ?? Items;

    #endregion

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == TabItemsSourceProperty)
        {
            RaisePropertyChanged(EffectiveItemsProperty, change.GetOldValue<IEnumerable?>() ?? Items, EffectiveItems);
        }
    }
}

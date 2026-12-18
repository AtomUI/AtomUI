using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Controls.Primitives;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Styling;
using AtomUI.Desktop.Controls.Primitives.Themes;

namespace AtomUI.Desktop.Controls;

internal class SearchEditDecoratedBox : AddOnDecoratedBox
{
    #region 公共属性定义

    public static readonly StyledProperty<SearchButtonType> SearchButtonStyleProperty =
        SearchEdit.SearchButtonStyleProperty.AddOwner<SearchEditDecoratedBox>();

    public static readonly StyledProperty<object?> SearchButtonContentProperty =
        SearchEdit.SearchButtonContentProperty.AddOwner<SearchEditDecoratedBox>();

    public static readonly StyledProperty<IDataTemplate?> SearchButtonContentTemplateProperty =
        SearchEdit.SearchButtonContentTemplateProperty.AddOwner<SearchEditDecoratedBox>();

    public static readonly StyledProperty<bool> IsSearchButtonLoadingProperty = AvaloniaProperty.Register<SearchEditDecoratedBox, bool>(
        nameof(IsSearchButtonLoading));

    public static readonly StyledProperty<ControlTheme?> SearchButtonThemeProperty =
        SearchEdit.SearchButtonThemeProperty.AddOwner<SearchEditDecoratedBox>();
    
    public SearchButtonType SearchButtonStyle
    {
        get => GetValue(SearchButtonStyleProperty);
        set => SetValue(SearchButtonStyleProperty, value);
    }

    public object? SearchButtonContent
    {
        get => GetValue(SearchButtonContentProperty);
        set => SetValue(SearchButtonContentProperty, value);
    }

    public IDataTemplate? SearchButtonContentTemplate
    {
        get => GetValue(SearchButtonContentTemplateProperty);
        set => SetValue(SearchButtonContentTemplateProperty, value);
    }
    
    public bool IsSearchButtonLoading
    {
        get => GetValue(IsSearchButtonLoadingProperty);
        set => SetValue(IsSearchButtonLoadingProperty, value);
    }

    public ControlTheme? SearchButtonTheme
    {
        get => GetValue(SearchButtonThemeProperty);
        set => SetValue(SearchButtonThemeProperty, value);
    }

    #endregion
    
    public static readonly IValueConverter ButtonContent =
        new FuncValueConverter<object?, object?>(static content =>
            content is string text && string.IsNullOrWhiteSpace(text) ? null : content);

    private Button? _searchButton;

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SearchButtonContentTemplateProperty)
        {
            PseudoClasses.Set(":search-content-template", SearchButtonContentTemplate is not null);
        }
    }

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_searchButton != null)
        {
            _searchButton.Click -= HandleSearchButtonClick;
        }
        
        _searchButton = e.NameScope.Find<Button>(AddOnDecoratedBoxThemeConstants.RightAddOnPart);

        if (_searchButton != null)
        {
            _searchButton.Click += HandleSearchButtonClick;
        }
    }

    private void HandleSearchButtonClick(object? sender, RoutedEventArgs e)
    {
        if (TemplatedParent is SearchEdit owner && ReferenceEquals(owner.DecoratedBox, this))
        {
            owner.RaiseSearchRequested(SearchTriggerSource.Button);
        }
    }
}

using AtomUI.GalleryKit.Desktop.Controls;
using AtomUI;
using AtomUI.Localization;
using AtomUIGallery.Localization;
using AtomUIGallery.Workspace.ViewModels;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AtomUIGallery.Workspace.Views;

/// <summary>
/// Changes the guide content locale without changing the shell or sample controls.
/// </summary>
public partial class GuideHeader : UserControl
{
    /// <summary>
    /// Identifies the localized heading.
    /// </summary>
    public static readonly StyledProperty<string?> HeadingProperty =
        AvaloniaProperty.Register<GuideHeader, string?>(nameof(Heading));

    /// <summary>
    /// Title of the current guide.
    /// </summary>
    public string? Heading
    {
        get => GetValue(HeadingProperty);
        set => SetValue(HeadingProperty, value);
    }

    private static readonly LanguageTag[] Tags = [LanguageTags.ZhCN, LanguageTags.ZhTW, LanguageTags.EnUS, LanguageTags.PtBR];
    private ILanguageManager? _manager;
    private WorkspaceWindowViewModel? _workspace;
    private ResourceDictionary? _dictionary;
    private Control? _guide;
    private bool _syncing;

    /// <summary>
    /// Creates the page language selector.
    /// </summary>
    public GuideHeader()
    {
        InitializeComponent();
        Languages.ItemsSource = new[] { "简体中文", "繁體中文", "English", "Português (Brasil)" };
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _guide = this.FindAncestorOfType<GalleryPageFrame>();
        _workspace = (DataContext as ReactiveUI.IRoutableViewModel)?.HostScreen as WorkspaceWindowViewModel;
        _manager = Application.Current?.GetLanguageManager();
        if (_manager is not null)
        {
            _manager.LanguageChanged += HandleLanguageChanged;
        }
        SyncLanguage();
        Languages.SelectionChanged += HandleSelectionChanged;
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        Languages.SelectionChanged -= HandleSelectionChanged;
        if (_manager is not null)
        {
            _manager.LanguageChanged -= HandleLanguageChanged;
        }
        ClearDictionary();
        _guide = null;
        _workspace = null;
        _manager = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void ClearDictionary()
    {
        if (_dictionary is not null)
        {
            _guide?.Resources.MergedDictionaries.Remove(_dictionary);
            _dictionary = null;
        }
    }

    private void HandleLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        SyncLanguage();
    }

    private void SyncLanguage()
    {
        _syncing = true;
        Languages.SelectedIndex = _workspace?.GuideLanguageIndex ??
            Array.FindIndex(Tags, tag => tag.Equals(_manager?.Current.CurrentLanguage));
        _syncing = false;
        ApplyLanguage();
    }

    private void HandleSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (_syncing || Languages.SelectedIndex < 0)
        {
            return;
        }
        if (_workspace is not null)
        {
            _workspace.GuideLanguageIndex = Languages.SelectedIndex;
        }
        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        if (_guide is null)
        {
            return;
        }
        var words = new ResourceDictionary();
        switch (Languages.SelectedIndex)
        {
            case 0:
                GuideLanguage.OverviewPagezh_CN(words);
                GuideLanguage.CommunityPagezh_CN(words);
                GuideLanguage.CaseNavigationzh_CN(words);
                break;
            case 1:
                GuideLanguage.OverviewPagezh_TW(words);
                GuideLanguage.CommunityPagezh_TW(words);
                GuideLanguage.CaseNavigationzh_TW(words);
                break;
            case 3:
                GuideLanguage.OverviewPagept_BR(words);
                GuideLanguage.CommunityPagept_BR(words);
                GuideLanguage.CaseNavigationpt_BR(words);
                break;
            default:
                GuideLanguage.OverviewPageen_US(words);
                GuideLanguage.CommunityPageen_US(words);
                GuideLanguage.CaseNavigationen_US(words);
                break;
        }
        var key = CaseNavigationLangResourceKind.ExploreComponents;
        var count = AtomUI.GalleryKit.Desktop.Configuration.GalleryKitConfigurationProvider.GetRequired().Catalog.Components.Count;
        words[key] = words[key]?.ToString()?.Replace("COUNT", count.ToString());
        ClearDictionary();
        _dictionary = words;
        _guide.Resources.MergedDictionaries.Add(words);
    }
}

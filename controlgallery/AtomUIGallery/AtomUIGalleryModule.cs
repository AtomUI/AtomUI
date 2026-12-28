using AtomUI.GalleryKit.Desktop.Configuration;
using AtomUI.GalleryKit.Desktop.Localization;
using AtomUI.GalleryKit.Desktop.Navigation;
using AtomUI.GalleryKit.Desktop.Routing;
using AtomUI.Icons.AntDesign;
using AtomUIGallery.SourceCode;
using AtomUIGallery.ShowCases.Alert;
using AtomUIGallery.ShowCases.AutoComplete;
using AtomUIGallery.ShowCases.Avatar;
using AtomUIGallery.ShowCases.Badge;
using AtomUIGallery.ShowCases.BorderBeam;
using AtomUIGallery.ShowCases.Breadcrumb;
using AtomUIGallery.ShowCases.Button;
using AtomUIGallery.ShowCases.ButtonSpinner;
using AtomUIGallery.ShowCases.Calendar;
using AtomUIGallery.ShowCases.Card;
using AtomUIGallery.ShowCases.Catalog;
using AtomUIGallery.ShowCases.Carousel;
using AtomUIGallery.ShowCases.Cascader;
using AtomUIGallery.ShowCases.CheckBox;
using AtomUIGallery.ShowCases.Collapse;
using AtomUIGallery.ShowCases.ColorPicker;
using AtomUIGallery.ShowCases.Community;
using AtomUIGallery.ShowCases.ComboBox;
using AtomUIGallery.ShowCases.CustomizeTheme;
using AtomUIGallery.ShowCases.DataGrid;
using AtomUIGallery.ShowCases.DatePicker;
using AtomUIGallery.ShowCases.DateViewer;
using AtomUIGallery.ShowCases.Descriptions;
using AtomUIGallery.ShowCases.Drawer;
using AtomUIGallery.ShowCases.DropdownButton;
using AtomUIGallery.ShowCases.Empty;
using AtomUIGallery.ShowCases.Expander;
using AtomUIGallery.ShowCases.AdaptiveLayout;
using AtomUIGallery.ShowCases.FlexPanel;
using AtomUIGallery.ShowCases.FloatButton;
using AtomUIGallery.ShowCases.Form;
using AtomUIGallery.ShowCases.Grid;
using AtomUIGallery.ShowCases.GroupBox;
using AtomUIGallery.ShowCases.Icon;
using AtomUIGallery.ShowCases.ImagePreviewer;
using AtomUIGallery.ShowCases.InfoFlyout;
using AtomUIGallery.ShowCases.LineEdit;
using AtomUIGallery.ShowCases.List;
using AtomUIGallery.ShowCases.Masonry;
using AtomUIGallery.ShowCases.Mentions;
using AtomUIGallery.ShowCases.Menu;
using AtomUIGallery.ShowCases.Message;
using AtomUIGallery.ShowCases.Modal;
using AtomUIGallery.ShowCases.Nav;
using AtomUIGallery.ShowCases.Notification;
using AtomUIGallery.ShowCases.NumberUpDown;
using AtomUIGallery.ShowCases.Overview;
using AtomUIGallery.ShowCases.Pagination;
using AtomUIGallery.ShowCases.Palette;
using AtomUIGallery.ShowCases.PopupConfirm;
using AtomUIGallery.ShowCases.ProgressBar;
using AtomUIGallery.ShowCases.QRCode;
using AtomUIGallery.ShowCases.RadioButton;
using AtomUIGallery.ShowCases.Rate;
using AtomUIGallery.ShowCases.Result;
using AtomUIGallery.ShowCases.Segmented;
using AtomUIGallery.ShowCases.Select;
using AtomUIGallery.ShowCases.Separator;
using AtomUIGallery.ShowCases.TextBlocks;
using AtomUIGallery.ShowCases.Skeleton;
using AtomUIGallery.ShowCases.TextEffects;
using AtomUIGallery.ShowCases.Slider;
using AtomUIGallery.ShowCases.Space;
using AtomUIGallery.ShowCases.Spin;
using AtomUIGallery.ShowCases.Splash;
using AtomUIGallery.ShowCases.SplitButton;
using AtomUIGallery.ShowCases.Splitter;
using AtomUIGallery.ShowCases.Statistic;
using AtomUIGallery.ShowCases.Steps;
using AtomUIGallery.ShowCases.TabControl;
using AtomUIGallery.ShowCases.TabStrip;
using AtomUIGallery.ShowCases.Tag;
using AtomUIGallery.ShowCases.TimePicker;
using AtomUIGallery.ShowCases.Timeline;
using AtomUIGallery.ShowCases.ToggleSwitch;
using AtomUIGallery.ShowCases.Tooltip;
using AtomUIGallery.ShowCases.Tour;
using AtomUIGallery.ShowCases.Transfer;
using AtomUIGallery.ShowCases.TreeSelect;
using AtomUIGallery.ShowCases.TreeView;
using AtomUIGallery.ShowCases.Upload;
using AtomUIGallery.ShowCases.Watermark;
using AtomUIGallery.ShowCases.Window;
using Avalonia.Controls;
using ReactiveUI;

namespace AtomUIGallery;

/// <summary>
/// Supplies the product content and view factories shared by the Desktop and Browser hosts.
/// </summary>
public static class AtomUIGalleryModule
{
    // Only fixed types and deferred factories are shared; application configuration stays application-owned.
    private static readonly Lazy<IReadOnlyList<GalleryRouteDescriptor>> RouteDescriptors = new(CreateRouteDescriptors);

    /// <summary>
    /// Configures the current application with AtomUI branding, navigation, routes and example sources.
    /// </summary>
    /// <param name="options">
    /// The options supplied by GalleryKit during application registration.
    /// </param>
    public static void Configure(GalleryKitOptions options)
    {
        ConfigureBranding(options.Branding);
        options.Shell.MinDesktopWindowSize = new Avalonia.Size(520, 420);
        ConfigureNavigation(options.Navigation);
        ConfigureCatalog(options.Catalog);
        foreach (var route in RouteDescriptors.Value)
        {
            options.Routes.Map(route);
        }
        ConfigureSourceCodeDisplay(options.SourceCodeDisplay);
    }

    /// <summary>
    /// Registers the same routes with ReactiveUI without creating pages before navigation.
    /// </summary>
    /// <param name="locator">
    /// The view locator supplied by the host during ReactiveUI setup.
    /// </param>
    public static void RegisterViews(DefaultViewLocator locator)
    {
        foreach (var route in RouteDescriptors.Value)
        {
            route.RegisterView(locator);
        }
    }

    private static IReadOnlyList<GalleryRouteDescriptor> CreateRouteDescriptors()
    {
        var routes = new GalleryRouteRegistry();
        ConfigureRoutes(routes);
        return routes.Routes;
    }

    private static void ConfigureBranding(GalleryBrandingOptions branding)
    {
        branding.AppName     = "AtomUI Gallery";
        branding.Logo        = "avares://AtomUIGallery/Assets/atomui-oss.svg";
        branding.CompactLogo = "avares://AtomUIGallery/Assets/ATOMUI-LOGO.svg";
        // The desktop footer renders its own version tag. The browser uses GalleryKit's text footer.
        branding.VersionText = OperatingSystem.IsBrowser() ? GalleryVersionInfo.ApplicationDisplayVersion : null;
        branding.Links.Add(new GalleryLink("Website", "https://www.atomui.net", Icon(AntDesignIconKind.GlobalOutlined)));
        branding.Links.Add(new GalleryLink("Gitee", "https://gitee.com/chinware/AtomUI", Icon(AntDesignIconKind.GiteeOutlined)));
        branding.Links.Add(new GalleryLink("GitHub", "https://github.com/AtomUI/AtomUI", Icon(AntDesignIconKind.GithubOutlined)));
    }

    private static void ConfigureSourceCodeDisplay(GallerySourceCodeDisplayOptions sourceCodeDisplay)
    {
        sourceCodeDisplay.IsEnabled       = true;
        sourceCodeDisplay.SnippetProvider = new AtomUIGalleryShowCaseCodeSnippetProvider();
    }

    private static void ConfigureNavigation(GalleryNavigationBuilder navigation)
    {
        navigation.DefaultRoute = OverviewViewModel.ID;

        navigation.AddPage(OverviewViewModel.ID, Nav(CaseNavigationLangResourceKind.Overview, "Overview"), Workspace.Views.GalleryGlyph.Create("house"));
        navigation.AddPage(CatalogViewModel.ID, Nav(CaseNavigationLangResourceKind.Components, "Components"), Workspace.Views.GalleryGlyph.Create("layout-grid"));
        navigation.AddPage(CommunityViewModel.ID, Nav(CaseNavigationLangResourceKind.Community, "Community"), Workspace.Views.GalleryGlyph.Create("users"));

        navigation.AddGroup("General", Nav(CaseNavigationLangResourceKind.General, "General"), Workspace.Views.GalleryGlyph.Create("box"))
                  .AddPage(PaletteViewModel.ID, Nav(CaseNavigationLangResourceKind.General_Palette, "Palette"))
                  .AddPage(IconViewModel.ID, Nav(CaseNavigationLangResourceKind.General_Icons, "Icons"))
                  .AddPage(ButtonViewModel.ID, Nav(CaseNavigationLangResourceKind.General_Button, "Button"))
                  .AddPage(FloatButtonViewModel.ID, Nav(CaseNavigationLangResourceKind.General_FloatButton, "FloatButton"))
                  .AddPage(SplitButtonViewModel.ID, Nav(CaseNavigationLangResourceKind.General_SplitButton, "SplitButton"))
                  .AddPage(SeparatorViewModel.ID, Nav(CaseNavigationLangResourceKind.General_Separator, "Separator"))
                  .AddPage(TextBlockViewModel.ID, Nav(CaseNavigationLangResourceKind.General_TextBlock, "TextBlock"))
                  .AddPage(CustomizeThemeViewModel.ID, Nav(CaseNavigationLangResourceKind.General_CustomizeTheme, "CustomizeTheme"))
                  .AddPage(WindowViewModel.ID, Nav(CaseNavigationLangResourceKind.General_Window, "Window"));

        navigation.AddGroup("Layout", Nav(CaseNavigationLangResourceKind.Layout, "Layout"), Workspace.Views.GalleryGlyph.Create("panels-top-left"))
                  .AddPage(AdaptiveLayoutViewModel.ID, Nav(CaseNavigationLangResourceKind.Layout_AdaptiveLayout, "AdaptiveLayout"))
                  .AddPage(FlexPanelViewModel.ID, Nav(CaseNavigationLangResourceKind.Layout_FlexPanel, "FlexPanel"))
                  .AddPage(GridViewModel.ID, Nav(CaseNavigationLangResourceKind.Layout_Grid, "Grid"))
                  .AddPage(SpaceViewModel.ID, Nav(CaseNavigationLangResourceKind.Layout_Space, "Space"))
                  .AddPage(SplitterViewModel.ID, Nav(CaseNavigationLangResourceKind.Layout_Splitter, "Splitter"))
                  .AddPage(MasonryViewModel.ID, Nav(CaseNavigationLangResourceKind.Layout_Masonry, "Masonry"));

        navigation.AddGroup("Navigation", Nav(CaseNavigationLangResourceKind.Navigation, "Navigation"), Workspace.Views.GalleryGlyph.Create("compass"))
                  .AddPage(BreadcrumbViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_Breadcrumb, "Breadcrumb"))
                  .AddPage(ButtonSpinnerViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_ButtonSpinner, "ButtonSpinner"))
                  .AddPage(ComboBoxViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_ComboBox, "ComboBox"))
                  .AddPage(DropdownButtonViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_DropdownButton, "DropdownButton"))
                  .AddPage(MenuViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_Menu, "Menu"))
                  .AddPage(PaginationViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_Pagination, "Pagination"))
                  .AddPage(NavViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_Nav, "SideNav / TopNav"))
                  .AddPage(StepsViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_Steps, "Steps"))
                  .AddPage(TabControlViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_TabControl, "TabControl"))
                  .AddPage(TabStripViewModel.ID, Nav(CaseNavigationLangResourceKind.Navigation_TabStrip, "TabStrip"));

        navigation.AddGroup("DataEntry", Nav(CaseNavigationLangResourceKind.DataEntry, "Data Entry"), Workspace.Views.GalleryGlyph.Create("text-cursor-input"))
                  .AddPage(AutoCompleteViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_AutoComplete, "AutoComplete"))
                  .AddPage(CascaderViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Cascader, "Cascader"))
                  .AddPage(CheckBoxViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_CheckBox, "CheckBox"))
                  .AddPage(ColorPickerViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_ColorPicker, "ColorPicker"))
                  .AddPage(DatePickerViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_DatePicker, "DatePicker"))
                  .AddPage(TimePickerViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_TimePicker, "TimePicker"))
                  .AddPage(FormViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Form, "Form"))
                  .AddPage(LineEditViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_LineEdit, "LineEdit"))
                  .AddPage(MentionsViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Mentions, "Mentions"))
                  .AddPage(NumberUpDownViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_NumberUpDown, "NumberUpDown"))
                  .AddPage(RadioButtonViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_RadioButton, "RadioButton"))
                  .AddPage(RateViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Rate, "Rate"))
                  .AddPage(SelectViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Select, "Select"))
                  .AddPage(SliderViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Slider, "Slider"))
                  .AddPage(ToggleSwitchViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_ToggleSwitch, "ToggleSwitch"))
                  .AddPage(TreeSelectViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_TreeSelect, "TreeSelect"))
                  .AddPage(TransferViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Transfer, "Transfer"))
                  .AddPage(UploadViewModel.ID, Nav(CaseNavigationLangResourceKind.DataEntry_Upload, "Upload"));

        navigation.AddGroup("DataDisplay", Nav(CaseNavigationLangResourceKind.DataDisplay, "Data Display"), Workspace.Views.GalleryGlyph.Create("chart-no-axes-combined"))
                  .AddPage(AvatarViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Avatar, "Avatar"))
                  .AddPage(BadgeViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Badge, "Badge"))
                  .AddPage(CalendarViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Calendar, "Calendar"))
                  .AddPage(CardViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Card, "Card"))
                  .AddPage(CarouselViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Carousel, "Carousel"))
                  .AddPage(CollapseViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Collapse, "Collapse"))
                  .AddPage(DescriptionsViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Descriptions, "Descriptions"))
                  .AddPage(DataGridViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_DataGrid, "DataGrid"))
                  .AddPage(DateViewerViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_DateViewer, "DateViewer"))
                  .AddPage(ExpanderViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Expander, "Expander"))
                  .AddPage(EmptyViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Empty, "Empty"))
                  .AddPage(ImagePreviewerViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_ImagePreviewer, "ImagePreviewer"))
                  .AddPage(GroupBoxViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_GroupBox, "GroupBox"))
                  .AddPage(InfoFlyoutViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_InfoFlyout, "InfoFlyout"))
                  .AddPage(ListViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_List, "List"))
                  .AddPage(QRCodeViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_QRCode, "QRCode"))
                  .AddPage(SegmentedViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Segmented, "Segmented"))
                  .AddPage(StatisticViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Statistic, "Statistic"))
                  .AddPage(TagViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Tag, "Tag"))
                  .AddPage(TimelineViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Timeline, "Timeline"))
                  .AddPage(TreeViewViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_TreeView, "TreeView"))
                  .AddPage(TooltipViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Tooltip, "Tooltip"))
                  .AddPage(TourViewModel.ID, Nav(CaseNavigationLangResourceKind.DataDisplay_Tour, "Tour"));

        navigation.AddGroup("Feedback", Nav(CaseNavigationLangResourceKind.Feedback, "Feedback"), Workspace.Views.GalleryGlyph.Create("message-square-text"))
                  .AddPage(AlertViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Alert, "Alert"))
                  .AddPage(DrawerViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Drawer, "Drawer"))
                  .AddPage(MessageViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Message, "Message"))
                  .AddPage(ModalViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Modal, "Modal"))
                  .AddPage(NotificationViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Notification, "Notification"))
                  .AddPage(PopupConfirmViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_PopupConfirm, "PopupConfirm"))
                  .AddPage(ProgressBarViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_ProgressBar, "ProgressBar"))
                  .AddPage(ResultViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Result, "Result"))
                  .AddPage(SkeletonViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Skeleton, "Skeleton"))
                  .AddPage(SpinViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Spin, "Spin"))
                  .AddPage(WatermarkViewModel.ID, Nav(CaseNavigationLangResourceKind.Feedback_Watermark, "Watermark"));

        navigation.AddGroup("Other", Nav(CaseNavigationLangResourceKind.Other, "Other"), Workspace.Views.GalleryGlyph.Create("shapes"))
                  .AddPage(BorderBeamViewModel.ID, Nav(CaseNavigationLangResourceKind.Other_BorderBeam, "BorderBeam"))
                  .AddPage(TextEffectsViewModel.ID, Nav(CaseNavigationLangResourceKind.Other_TextEffects, "Text Effects"))
                  .AddPage(SplashViewModel.ID, Nav(CaseNavigationLangResourceKind.Other_Splash, "Splash"));
    }

    private static void ConfigureCatalog(GalleryCatalogOptions catalog)
    {
        catalog.CategoryPageKey = CatalogViewModel.ID;
        catalog.Describe(PaletteViewModel.ID, "Palette", ["调色板", "調色板", "Paleta"],
                         CatalogPage.CreateImage);
        catalog.Describe(IconViewModel.ID, "Icons", ["图标", "圖標", "Ícones"],
                         CatalogPage.CreateImage);
        catalog.Describe(ButtonViewModel.ID, "Button", ["按钮", "按鈕", "Botão"],
                         CatalogPage.CreateImage, featuredOrder: 0);
        catalog.Describe(FloatButtonViewModel.ID, "FloatButton", ["悬浮按钮", "懸浮按鈕"],
                         CatalogPage.CreateImage);
        catalog.Describe(SplitButtonViewModel.ID, "SplitButton", ["分割按钮", "分割按鈕"],
                         CatalogPage.CreateImage);
        catalog.Describe(SeparatorViewModel.ID, "Separator", ["分割线", "分割線"],
                         CatalogPage.CreateImage);
        catalog.Describe(TextBlockViewModel.ID, "TextBlock", ["文本", "文字"],
                         CatalogPage.CreateImage);
        catalog.Describe(CustomizeThemeViewModel.ID, "CustomizeTheme", ["主题", "主題"]);
        catalog.Describe(WindowViewModel.ID, "Window", ["窗口", "視窗", "Janela"]);
        catalog.Describe(AdaptiveLayoutViewModel.ID, "AdaptiveLayout", ["自适应分栏", "自適應分欄"]);
        catalog.Describe(FlexPanelViewModel.ID, "FlexPanel", ["弹性布局", "彈性佈局"],
                         CatalogPage.CreateImage);
        catalog.Describe(GridViewModel.ID, "Grid", ["栅格布局", "柵格佈局"],
                         CatalogPage.CreateImage);
        catalog.Describe(SpaceViewModel.ID, "Space", ["间距", "間距"],
                         CatalogPage.CreateImage);
        catalog.Describe(SplitterViewModel.ID, "Splitter", ["分隔面板"],
                         CatalogPage.CreateImage);
        catalog.Describe(MasonryViewModel.ID, "Masonry", ["瀑布流"],
                         CatalogPage.CreateImage);
        catalog.Describe(BreadcrumbViewModel.ID, "Breadcrumb", ["面包屑", "麵包屑", "Trilha"],
                         CatalogPage.CreateImage);
        catalog.Describe(ButtonSpinnerViewModel.ID, "ButtonSpinner", ["选项按钮", "選項按鈕"],
                         CatalogPage.CreateImage);
        catalog.Describe(ComboBoxViewModel.ID, "ComboBox", ["组合框", "組合框"],
                         CatalogPage.CreateImage);
        catalog.Describe(DropdownButtonViewModel.ID, "DropdownButton", ["下拉菜单", "下拉菜單"],
                         CatalogPage.CreateImage);
        catalog.Describe(MenuViewModel.ID, "Menu", ["菜单", "菜單"],
                         CatalogPage.CreateImage);
        catalog.Describe(PaginationViewModel.ID, "Pagination", ["分页", "分頁", "Paginação"],
                         CatalogPage.CreateImage);
        catalog.Describe(NavViewModel.ID, "SideNav / TopNav", ["导航", "導航"]);
        catalog.Describe(StepsViewModel.ID, "Steps", ["步骤条", "步驟條", "Etapas"],
                         CatalogPage.CreateImage, featuredOrder: 8);
        catalog.Describe(TabControlViewModel.ID, "TabControl", ["标签页", "標籤頁"],
                         CatalogPage.CreateImage);
        catalog.Describe(TabStripViewModel.ID, "TabStrip", ["标签栏", "標籤欄", "Faixa de guias"],
                         CatalogPage.CreateImage);
        catalog.Describe(AutoCompleteViewModel.ID, "AutoComplete", ["自动完成", "自動完成"]);
        catalog.Describe(CascaderViewModel.ID, "Cascader", ["级联选择", "級聯選擇"]);
        catalog.Describe(CheckBoxViewModel.ID, "CheckBox", ["多选框", "多選框"],
                         CatalogPage.CreateImage);
        catalog.Describe(ColorPickerViewModel.ID, "ColorPicker", ["颜色选择器", "顏色選擇器"],
                         CatalogPage.CreateImage, featuredOrder: 3);
        catalog.Describe(DatePickerViewModel.ID, "DatePicker", ["日期选择器", "日期選擇器"],
                         CatalogPage.CreateImage, featuredOrder: 2);
        catalog.Describe(TimePickerViewModel.ID, "TimePicker", ["时间选择器", "時間選擇器"],
                         CatalogPage.CreateImage);
        catalog.Describe(FormViewModel.ID, "Form", ["表单", "表單", "Formulário"],
                         CatalogPage.CreateImage);
        catalog.Describe(LineEditViewModel.ID, "LineEdit", ["输入框", "輸入框"],
                         CatalogPage.CreateImage);
        catalog.Describe(MentionsViewModel.ID, "Mentions", ["提及"]);
        catalog.Describe(NumberUpDownViewModel.ID, "NumberUpDown", ["数字输入框", "數字輸入框"],
                         CatalogPage.CreateImage);
        catalog.Describe(RadioButtonViewModel.ID, "RadioButton", ["单选框", "單選框"],
                         CatalogPage.CreateImage);
        catalog.Describe(RateViewModel.ID, "Rate", ["评分", "評分", "Avaliação"],
                         CatalogPage.CreateImage);
        catalog.Describe(SelectViewModel.ID, "Select", ["选择器", "選擇器", "Selecionar"],
                         CatalogPage.CreateImage);
        catalog.Describe(SliderViewModel.ID, "Slider", ["滑动输入条", "滑動輸入條"],
                         CatalogPage.CreateImage, featuredOrder: 6);
        catalog.Describe(ToggleSwitchViewModel.ID, "ToggleSwitch", ["开关", "開關"],
                         CatalogPage.CreateImage, featuredOrder: 4);
        catalog.Describe(TreeSelectViewModel.ID, "TreeSelect", ["树选择", "樹選擇"]);
        catalog.Describe(TransferViewModel.ID, "Transfer", ["穿梭框"]);
        catalog.Describe(UploadViewModel.ID, "Upload", ["上传", "上傳", "Enviar arquivo"],
                         CatalogPage.CreateImage);
        catalog.Describe(AvatarViewModel.ID, "Avatar", ["头像", "頭像"],
                         CatalogPage.CreateImage, featuredOrder: 7);
        catalog.Describe(BadgeViewModel.ID, "Badge", ["徽标数", "徽標數"],
                         CatalogPage.CreateImage);
        catalog.Describe(CalendarViewModel.ID, "Calendar", ["日历", "日曆", "Calendário"]);
        catalog.Describe(CardViewModel.ID, "Card", ["卡片", "Cartão"],
                         CatalogPage.CreateImage);
        catalog.Describe(CarouselViewModel.ID, "Carousel", ["走马灯", "走馬燈"]);
        catalog.Describe(CollapseViewModel.ID, "Collapse", ["折叠面板", "折疊面板", "Recolhimento"],
                         CatalogPage.CreateImage);
        catalog.Describe(DescriptionsViewModel.ID, "Descriptions", ["描述列表"],
                         CatalogPage.CreateImage);
        catalog.Describe(DataGridViewModel.ID, "DataGrid", ["数据表格", "數據表格"],
                         CatalogPage.CreateImage, featuredOrder: 1);
        catalog.Describe(DateViewerViewModel.ID, "DateViewer", ["日期面板", "Painel de datas"]);
        catalog.Describe(ExpanderViewModel.ID, "Expander", ["展开面板", "展開面板"],
                         CatalogPage.CreateImage);
        catalog.Describe(EmptyViewModel.ID, "Empty", ["空状态", "空狀態", "Vazio"],
                         CatalogPage.CreateImage);
        catalog.Describe(ImagePreviewerViewModel.ID, "ImagePreviewer", ["图片预览", "圖片預覽"]);
        catalog.Describe(GroupBoxViewModel.ID, "GroupBox", ["分组盒", "分組盒"],
                         CatalogPage.CreateImage);
        catalog.Describe(InfoFlyoutViewModel.ID, "InfoFlyout", ["信息提示"]);
        catalog.Describe(ListViewModel.ID, "List", ["列表", "Lista"],
                         CatalogPage.CreateImage);
        catalog.Describe(QRCodeViewModel.ID, "QRCode", ["二维码", "二維碼"],
                         CatalogPage.CreateImage);
        catalog.Describe(SegmentedViewModel.ID, "Segmented", ["分段控制器"],
                         CatalogPage.CreateImage);
        catalog.Describe(StatisticViewModel.ID, "Statistic", ["统计数值", "統計數值"],
                         CatalogPage.CreateImage);
        catalog.Describe(TagViewModel.ID, "Tag", ["标签", "標籤"],
                         CatalogPage.CreateImage);
        catalog.Describe(TimelineViewModel.ID, "Timeline", ["时间轴", "時間軸"],
                         CatalogPage.CreateImage);
        catalog.Describe(TreeViewViewModel.ID, "TreeView", ["树形控件", "樹形控件"],
                         CatalogPage.CreateImage);
        catalog.Describe(TooltipViewModel.ID, "Tooltip", ["文字提示"]);
        catalog.Describe(TourViewModel.ID, "Tour", ["漫游式引导", "漫遊式引導"]);
        catalog.Describe(AlertViewModel.ID, "Alert", ["警告提示", "Alerta"],
                         CatalogPage.CreateImage);
        catalog.Describe(DrawerViewModel.ID, "Drawer", ["抽屉", "抽屜", "Gaveta"]);
        catalog.Describe(MessageViewModel.ID, "Message", ["全局提示", "Mensagem"]);
        catalog.Describe(ModalViewModel.ID, "Modal", ["对话框", "對話框"],
                         CatalogPage.CreateImage, featuredOrder: 5);
        catalog.Describe(NotificationViewModel.ID, "Notification", ["通知提醒框", "Notificação"]);
        catalog.Describe(PopupConfirmViewModel.ID, "PopupConfirm", ["气泡确认框", "氣泡確認框"]);
        catalog.Describe(ProgressBarViewModel.ID, "ProgressBar", ["进度条", "進度條"],
                         CatalogPage.CreateImage);
        catalog.Describe(ResultViewModel.ID, "Result", ["结果", "結果", "Resultado"],
                         CatalogPage.CreateImage);
        catalog.Describe(SkeletonViewModel.ID, "Skeleton", ["骨架屏"],
                         CatalogPage.CreateImage);
        catalog.Describe(SpinViewModel.ID, "Spin", ["加载提示", "加載提示"],
                         CatalogPage.CreateImage);
        catalog.Describe(WatermarkViewModel.ID, "Watermark", ["水印"]);
        catalog.Describe(BorderBeamViewModel.ID, "BorderBeam", ["流光边框", "流光邊框"],
                         CatalogPage.CreateImage);
        catalog.Describe(TextEffectsViewModel.ID, "Text Effects", ["文本效果", "文字效果", "Efeitos de texto"],
                         CatalogPage.CreateImage);
        catalog.Describe(SplashViewModel.ID, "Splash", ["启动页", "啟動頁"]);
    }

    private static GalleryLocalizedText<CaseNavigationLangResourceKind> Nav(CaseNavigationLangResourceKind kind,
                                                                            string fallback)
    {
        return new GalleryLocalizedText<CaseNavigationLangResourceKind>(kind, fallback);
    }

    private static Func<PathIcon> Icon(AntDesignIconKind kind)
    {
        return () => (PathIcon)new AntDesignIconProvider(kind).ProvideValue(null!);
    }

    private static void ConfigureRoutes(GalleryRouteRegistry routes)
    {
        routes.Map(OverviewViewModel.ID, screen => new OverviewViewModel(screen), () => new OverviewPage());
        routes.Map(CatalogViewModel.ID, screen => new CatalogViewModel(screen), () => new CatalogPage());
        routes.Map(CommunityViewModel.ID, screen => new CommunityViewModel(screen), () => new CommunityPage());
        routes.Map(PaletteViewModel.ID, screen => new PaletteViewModel(screen), () => new PaletteShowCase());
        routes.Map(IconViewModel.ID, screen => new IconViewModel(screen), () => new IconShowCase());
        routes.Map(CustomizeThemeViewModel.ID, screen => new CustomizeThemeViewModel(screen), () => new CustomizeThemeShowCase());
        routes.Map(ButtonViewModel.ID, screen => new ButtonViewModel(screen), () => new ButtonShowCase());
        routes.Map(FloatButtonViewModel.ID, screen => new FloatButtonViewModel(screen), () => new FloatButtonShowCase());
        routes.Map(SplitButtonViewModel.ID, screen => new SplitButtonViewModel(screen), () => new SplitButtonShowCase());
        routes.Map(SeparatorViewModel.ID, screen => new SeparatorViewModel(screen), () => new SeparatorShowCase());
        routes.Map(TextBlockViewModel.ID, screen => new TextBlockViewModel(screen), () => new TextBlockShowCase());
        routes.Map(SplitterViewModel.ID, screen => new SplitterViewModel(screen), () => new SplitterShowCase());
        routes.Map(GridViewModel.ID, screen => new GridViewModel(screen), () => new GridShowCase());
        routes.Map(BreadcrumbViewModel.ID, screen => new BreadcrumbViewModel(screen), () => new BreadcrumbShowCase());
        routes.Map(ButtonSpinnerViewModel.ID, screen => new ButtonSpinnerViewModel(screen), () => new ButtonSpinnerShowCase());
        routes.Map(ComboBoxViewModel.ID, screen => new ComboBoxViewModel(screen), () => new ComboBoxShowCase());
        routes.Map(DropdownButtonViewModel.ID, screen => new DropdownButtonViewModel(screen), () => new DropdownButtonShowCase());
        routes.Map(MessageViewModel.ID, screen => new MessageViewModel(screen), () => new MessageShowCase());
        routes.Map(ModalViewModel.ID, screen => new ModalViewModel(screen), () => new ModalShowCase());
        routes.Map(NotificationViewModel.ID, screen => new NotificationViewModel(screen), () => new NotificationShowCase());
        routes.Map(PopupConfirmViewModel.ID, screen => new PopupConfirmViewModel(screen), () => new PopupConfirmShowCase());
        routes.Map(DrawerViewModel.ID, screen => new DrawerViewModel(screen), () => new DrawerShowCase());
        routes.Map(AlertViewModel.ID, screen => new AlertViewModel(screen), () => new AlertShowCase());
        routes.Map(SpinViewModel.ID, screen => new SpinViewModel(screen), () => new SpinShowCase());
        routes.Map(AdaptiveLayoutViewModel.ID, screen => new AdaptiveLayoutViewModel(screen), () => new AdaptiveLayoutShowCase());
        routes.Map(FlexPanelViewModel.ID, screen => new FlexPanelViewModel(screen), () => new FlexPanelShowCase());
        routes.Map(CarouselViewModel.ID, screen => new CarouselViewModel(screen), () => new CarouselShowCase());
        routes.Map(AvatarViewModel.ID, screen => new AvatarViewModel(screen), () => new AvatarShowCase());
        routes.Map(CalendarViewModel.ID, screen => new CalendarViewModel(screen), () => new CalendarShowCase());
        routes.Map(SkeletonViewModel.ID, screen => new SkeletonViewModel(screen), () => new SkeletonShowCase());
        routes.Map(CardViewModel.ID, screen => new CardViewModel(screen), () => new CardShowCase());
        routes.Map(CollapseViewModel.ID, screen => new CollapseViewModel(screen), () => new CollapseShowCase());
        routes.Map(DescriptionsViewModel.ID, screen => new DescriptionsViewModel(screen), () => new DescriptionsShowCase());
        routes.Map(EmptyViewModel.ID, screen => new EmptyViewModel(screen), () => new EmptyShowCase());
        routes.Map(ExpanderViewModel.ID, screen => new ExpanderViewModel(screen), () => new ExpanderShowCase());
        routes.Map(ImagePreviewerViewModel.ID, screen => new ImagePreviewerViewModel(screen), () => new ImagePreviewerShowCase());
        routes.Map(CheckBoxViewModel.ID, screen => new CheckBoxViewModel(screen), () => new CheckBoxShowCase());
        routes.Map(ToggleSwitchViewModel.ID, screen => new ToggleSwitchViewModel(screen), () => new ToggleSwitchShowCase());
        routes.Map(RadioButtonViewModel.ID, screen => new RadioButtonViewModel(screen), () => new RadioButtonShowCase());
        routes.Map(RateViewModel.ID, screen => new RateViewModel(screen), () => new RateShowCase());
        routes.Map(SliderViewModel.ID, screen => new SliderViewModel(screen), () => new SliderShowCase());
        routes.Map(ColorPickerViewModel.ID, screen => new ColorPickerViewModel(screen), () => new ColorPickerShowCase());
        routes.Map(TagViewModel.ID, screen => new TagViewModel(screen), () => new TagShowCase());
        routes.Map(SegmentedViewModel.ID, screen => new SegmentedViewModel(screen), () => new SegmentedShowCase());
        routes.Map(GroupBoxViewModel.ID, screen => new GroupBoxViewModel(screen), () => new GroupBoxShowCase());
        routes.Map(ResultViewModel.ID, screen => new ResultViewModel(screen), () => new ResultShowCase());
        routes.Map(BadgeViewModel.ID, screen => new BadgeViewModel(screen), () => new BadgeShowCase());
        routes.Map(BorderBeamViewModel.ID, screen => new BorderBeamViewModel(screen), () => new BorderBeamShowCase());
        routes.Map(TextEffectsViewModel.ID, screen => new TextEffectsViewModel(screen), () => new TextEffectsShowCase());
        routes.Map(SplashViewModel.ID, screen => new SplashViewModel(screen), () => new SplashShowCase());
        routes.Map(WindowViewModel.ID, screen => new WindowViewModel(screen), () => new WindowShowCase());
        routes.Map(StatisticViewModel.ID, screen => new StatisticViewModel(screen), () => new StatisticShowCase());
        routes.Map(TimelineViewModel.ID, screen => new TimelineViewModel(screen), () => new TimelineShowCase());
        routes.Map(QRCodeViewModel.ID, screen => new QRCodeViewModel(screen), () => new QRCodeShowCase());
        routes.Map(LineEditViewModel.ID, screen => new LineEditViewModel(screen), () => new LineEditShowCase());
        routes.Map(AutoCompleteViewModel.ID, screen => new AutoCompleteViewModel(screen), () => new AutoCompleteShowCase());
        routes.Map(MentionsViewModel.ID, screen => new MentionsViewModel(screen), () => new MentionsShowCase());
        routes.Map(SelectViewModel.ID, screen => new SelectViewModel(screen), () => new SelectShowCase());
        routes.Map(CascaderViewModel.ID, screen => new CascaderViewModel(screen), () => new CascaderShowCase());
        routes.Map(TreeSelectViewModel.ID, screen => new TreeSelectViewModel(screen), () => new TreeSelectShowCase());
        routes.Map(TabControlViewModel.ID, screen => new TabControlViewModel(screen), () => new TabControlShowCase());
        routes.Map(TabStripViewModel.ID, screen => new TabStripViewModel(screen), () => new TabStripShowCase());
        routes.Map(StepsViewModel.ID, screen => new StepsViewModel(screen), () => new StepsShowCase());
        routes.Map(InfoFlyoutViewModel.ID, screen => new InfoFlyoutViewModel(screen), () => new InfoFlyoutShowCase());
        routes.Map(WatermarkViewModel.ID, screen => new WatermarkViewModel(screen), () => new WatermarkShowCase());
        routes.Map(ProgressBarViewModel.ID, screen => new ProgressBarViewModel(screen), () => new ProgressBarShowCase());
        routes.Map(PaginationViewModel.ID, screen => new PaginationViewModel(screen), () => new PaginationShowCase());
        routes.Map(MenuViewModel.ID, screen => new MenuViewModel(screen), () => new MenuShowCase());
        routes.Map(NavViewModel.ID, screen => new NavViewModel(screen), () => new NavShowCase());
        routes.Map(TimePickerViewModel.ID, screen => new TimePickerViewModel(screen), () => new TimePickerShowCase());
        routes.Map(DatePickerViewModel.ID, screen => new DatePickerViewModel(screen), () => new DatePickerShowCase());
        routes.Map(DateViewerViewModel.ID, screen => new DateViewerViewModel(screen), () => new DateViewerShowCase());
        routes.Map(UploadViewModel.ID, screen => new UploadViewModel(screen), () => new UploadShowCase());
        routes.Map(TransferViewModel.ID, screen => new TransferViewModel(screen), () => new TransferShowCase());
        routes.Map(FormViewModel.ID, screen => new FormViewModel(screen), () => new FormShowCase());
        routes.Map(SpaceViewModel.ID, screen => new SpaceViewModel(screen), () => new SpaceShowCase());
        routes.Map(NumberUpDownViewModel.ID, screen => new NumberUpDownViewModel(screen), () => new NumberUpDownShowCase());
        routes.Map(ListViewModel.ID, screen => new ListViewModel(screen), () => new ListShowCase());
        routes.Map(MasonryViewModel.ID, screen => new MasonryViewModel(screen), () => new MasonryShowCase());
        routes.Map(TreeViewViewModel.ID, screen => new TreeViewViewModel(screen), () => new TreeViewShowCase());
        routes.Map(TourViewModel.ID, screen => new TourViewModel(screen), () => new TourShowCase());
        routes.Map(DataGridViewModel.ID, screen => new DataGridViewModel(screen), () => new DataGridShowCase());
        routes.Map(TooltipViewModel.ID, screen => new TooltipViewModel(screen), () => new TooltipShowCase());
    }
}

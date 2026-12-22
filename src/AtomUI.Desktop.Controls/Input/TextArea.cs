using AtomUI.Controls;
using AtomUI.Desktop.Controls.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// Multi-line text input. Its height follows <see cref="PreferredLines" />, or the content while
/// <see cref="IsAutoSize" /> is set, and <see cref="IsResizable" /> adds a grip for dragging the height.
/// </summary>
public partial class TextArea : AbstractTextInput, IInputAffixes
{
    #region 公共属性定义
    /// <summary>
    /// Identifies the <see cref="PreferredLines" /> property.
    /// </summary>
    public static readonly StyledProperty<int> PreferredLinesProperty =
        AvaloniaProperty.Register<TextArea, int>(nameof(PreferredLines), 2, validate: static lines => lines > 0);

    /// <summary>
    /// Identifies the <see cref="IsAutoSize" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsAutoSizeProperty =
        AvaloniaProperty.Register<TextArea, bool>(nameof(IsAutoSize), false);

    /// <summary>
    /// Identifies the <see cref="IsResizable" /> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsResizableProperty =
        AvaloniaProperty.Register<TextArea, bool>(nameof(IsResizable));

    /// <summary>
    /// Identifies the <see cref="InnerLeftContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerLeftContentTemplateProperty =
        AddOnDecoratedBox.InnerLeftContentTemplateProperty.AddOwner<TextArea>();

    /// <summary>
    /// Identifies the <see cref="InnerRightContentTemplate" /> property.
    /// </summary>
    public static readonly StyledProperty<IDataTemplate?> InnerRightContentTemplateProperty =
        AddOnDecoratedBox.InnerRightContentTemplateProperty.AddOwner<TextArea>();

    /// <summary>
    /// Preferred number of visible lines, initially two. Only positive values are accepted.
    /// </summary>
    /// <remarks>
    /// Layout limits a positive request to the current MinLines and MaxLines without replacing the supplied
    /// value. An explicit Height or <see cref="IsAutoSize" /> takes precedence.
    /// </remarks>
    public int PreferredLines
    {
        get => GetValue(PreferredLinesProperty);
        set => SetValue(PreferredLinesProperty, value);
    }

    /// <summary>
    /// Lets the text area take its height from its content instead of <see cref="PreferredLines" />.
    /// </summary>
    public bool IsAutoSize
    {
        get => GetValue(IsAutoSizeProperty);
        set => SetValue(IsAutoSizeProperty, value);
    }

    /// <summary>
    /// When <see langword="true" />, shows a resize grip that changes <c>Height</c> while it is dragged.
    /// The default, <see langword="false" />, hides the grip.
    /// </summary>
    /// <remarks>
    /// The dragged height stays between the heights of <c>MinLines</c> and <c>MaxLines</c> lines.
    /// </remarks>
    public bool IsResizable
    {
        get => GetValue(IsResizableProperty);
        set => SetValue(IsResizableProperty, value);
    }

    /// <summary>
    /// Template of the add-on shown inside the text area frame, before the text.
    /// </summary>
    /// <remarks>
    /// A <see langword="null" /> template shows no add-on.
    /// </remarks>
    public IDataTemplate? InnerLeftContentTemplate
    {
        get => GetValue(InnerLeftContentTemplateProperty);
        set => SetValue(InnerLeftContentTemplateProperty, value);
    }

    /// <summary>
    /// Template of the add-on shown inside the text area frame, after the text.
    /// </summary>
    /// <remarks>
    /// A <see langword="null" /> template shows no add-on.
    /// </remarks>
    public IDataTemplate? InnerRightContentTemplate
    {
        get => GetValue(InnerRightContentTemplateProperty);
        set => SetValue(InnerRightContentTemplateProperty, value);
    }

    #endregion

    #region 内部协作 API

    internal override void ReleaseTemplateResources()
    {
        if (_textAreaDecoratedBox is not null)
        {
            _textAreaDecoratedBox.Owner = null;
            _textAreaDecoratedBox = null;
        }
        _scrollViewer = null;
        _originHeight = null;
        base.ReleaseTemplateResources();
    }

    internal void NotifyScrollViewerCreated(ScrollViewer scrollViewer)
    {
        _scrollViewer = scrollViewer;
        this.SetScrollViewer(scrollViewer);
        NotifyTextViewportCreated(scrollViewer);
    }

    internal void NotifyAboutToResize()
    {
        if (!IsResizable)
        {
            _originHeight = null;
            return;
        }

        _originHeight = Bounds.Height;
        SetCurrentValue(HeightProperty, Bounds.Height);
        if (_scrollViewer != null)
        {
            var overhead = Math.Max(0, Bounds.Height - _scrollViewer.Bounds.Height);
            var minScrollHeight = MinLines > 0 ? CalculateScrollViewerHeight(MinLines) : 0;
            _minResizeHeight = overhead + minScrollHeight;
            _maxResizeHeight = MaxLines > 0
                ? overhead + CalculateScrollViewerHeight(MaxLines)
                : double.PositiveInfinity;
        }
        else
        {
            _minResizeHeight = 0;
            _maxResizeHeight = double.PositiveInfinity;
        }
    }

    internal void NotifyResizing(Point delta)
    {
        if (IsResizable && _originHeight != null)
        {
            var height = _originHeight.Value + delta.Y;
            height = Math.Max(_minResizeHeight, Math.Min(height, _maxResizeHeight));
            SetCurrentValue(HeightProperty, height);
        }
    }

    internal void NotifyResizeCompleted()
    {
        _originHeight = null;
    }

    #endregion

    private ScrollViewer? _scrollViewer;
    private TextAreaDecoratedBox? _textAreaDecoratedBox;
    private double? _originHeight; // Height when the resize drag started; null while no drag is in progress
    private double _minResizeHeight; // Smallest Height allowed while the resize grip is dragged
    private double _maxResizeHeight; // Largest Height allowed while the resize grip is dragged

    static TextArea()
    {
        AffectsMeasure<TextArea>(IsAutoSizeProperty, PreferredLinesProperty);
    }

    /// <summary>
    /// Always <see langword="true" />, so the base class also offers the clear button for this multi-line input.
    /// </summary>
    /// <remarks>
    /// The button still appears only while <c>IsClearButtonEnabled</c> is set and the text can be cleared.
    /// </remarks>
    protected override bool AllowsClearForMultilineInput => true;

    /// <summary>
    /// Connects the decorated box so that its scroll viewer can serve the text editor.
    /// </summary>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        if (_textAreaDecoratedBox is not null)
        {
            _textAreaDecoratedBox.Owner = null;
        }

        _textAreaDecoratedBox = e.NameScope.Find<TextAreaDecoratedBox>(AddOnDecoratedBox.AddOnDecoratedBoxPart);
        if (_textAreaDecoratedBox is not null)
        {
            _textAreaDecoratedBox.Owner = this;
        }
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        // The nested frame creates the viewport on its first measure. Apply later changes before
        // measuring so a transition back to automatic height cannot use the previous minimum.
        var layout = _textAreaDecoratedBox?.ScrollViewerLayout;
        Size? size = null;
        if (layout is null)
        {
            size = base.MeasureOverride(availableSize);
            layout = _textAreaDecoratedBox?.ScrollViewerLayout;
            if (layout is null)
            {
                return size.Value;
            }
        }

        var lines = IsAutoSize || !double.IsNaN(Height) ? 0 : PreferredLines;
        if (lines > 0)
        {
            if (MaxLines > 0)
            {
                lines = Math.Min(lines, MaxLines);
            }
            lines = Math.Max(lines, MinLines);
        }

        var height = lines > 0 ? CalculateScrollViewerHeight(lines) : 0;
        if (height > 0 && SizeType == CustomizableSizeType.Custom && double.IsFinite(availableSize.Height))
        {
            // Preferred lines must not push a constrained viewport outside its frame.
            var viewport = availableSize.Deflate(Padding).Deflate(_textAreaDecoratedBox!.InnerBoxBorderThickness);
            height = Math.Min(height, viewport.Height);
        }
        if (layout.MinHeight != height)
        {
            layout.SetCurrentValue(MinHeightProperty, height);
            size = null;
        }
        var measured = size ?? base.MeasureOverride(availableSize);

        // Constrain the desired height, leaving a stretched viewport free to fill its arranged slot.
        if (lines > 0 && layout.DesiredSize.Height > height)
        {
            var naturalHeight = measured.Height - layout.DesiredSize.Height + height;
            return base.MeasureOverride(availableSize.WithHeight(Math.Clamp(naturalHeight, 0, availableSize.Height)));
        }
        return measured;
    }

    private double CalculateScrollViewerHeight(int lines)
    {
        var verticalSpace = this.GetVerticalSpaceBetweenScrollViewerAndPresenter();
        if (LineHeight > 0 && double.IsFinite(LineHeight))
        {
            return Math.Ceiling(LineHeight * lines + verticalSpace);
        }

        var typeface = new Typeface(FontFamily, FontStyle, FontWeight, FontStretch, FontVariations);
        var textRunProperties = new GenericTextRunProperties(typeface, FontSize, fontFeatures: FontFeatures);
        var paragraphProperties = new GenericTextParagraphProperties(
            default, default, true, false, textRunProperties, default, LineHeight, 0, 0);
        using var textLayout = new TextLayout(new LineTextSource(lines), paragraphProperties);
        return Math.Ceiling(textLayout.Height + verticalSpace);
    }

    private sealed class LineTextSource : ITextSource
    {
        private readonly int _lines;

        public LineTextSource(int lines)
        {
            _lines = lines;
        }

        public TextRun? GetTextRun(int textSourceIndex)
        {
            if (textSourceIndex >= _lines)
            {
                return null;
            }
            return new TextEndOfLine(1);
        }
    }
}

using System.Globalization;
using AtomUI.Icons.AntDesign;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Transformation;

namespace AtomUI.Controls.Commons;

internal sealed class RateItemsControl : ItemsControl
{
    #region 公共属性定义

    public static readonly StyledProperty<object?> CharacterProperty =
        AbstractRate.CharacterProperty.AddOwner<RateItemsControl>();

    public static readonly StyledProperty<IBrush?> StarColorProperty =
        AbstractRate.StarColorProperty.AddOwner<RateItemsControl>();

    public static readonly StyledProperty<IBrush?> StarBgColorProperty =
        AbstractRate.StarBgColorProperty.AddOwner<RateItemsControl>();

    public static readonly StyledProperty<SizeType> SizeTypeProperty =
        SizeTypeControlProperty.SizeTypeProperty.AddOwner<RateItemsControl>();

    public static readonly StyledProperty<double> StarSizeProperty =
        AvaloniaProperty.Register<RateItemsControl, double>(nameof(StarSize));

    public static readonly StyledProperty<double> HoverScaleProperty =
        AvaloniaProperty.Register<RateItemsControl, double>(nameof(HoverScale), 1);

    public static readonly DirectProperty<RateItemsControl, ITransform?> HoverRenderTransformProperty =
        AvaloniaProperty.RegisterDirect<RateItemsControl, ITransform?>(nameof(HoverRenderTransform), o => o.HoverRenderTransform);

    public static readonly DirectProperty<RateItemsControl, VisualBrush?> CharacterBrushProperty =
        AvaloniaProperty.RegisterDirect<RateItemsControl, VisualBrush?>(nameof(CharacterBrush), o => o.CharacterBrush);

    public static readonly DirectProperty<RateItemsControl, VisualBrush?> CharacterBgBrushProperty =
        AvaloniaProperty.RegisterDirect<RateItemsControl, VisualBrush?>(nameof(CharacterBgBrush), o => o.CharacterBgBrush);

    public object? Character
    {
        get => GetValue(CharacterProperty);
        set => SetValue(CharacterProperty, value);
    }

    public IBrush? StarColor
    {
        get => GetValue(StarColorProperty);
        set => SetValue(StarColorProperty, value);
    }

    public IBrush? StarBgColor
    {
        get => GetValue(StarBgColorProperty);
        set => SetValue(StarBgColorProperty, value);
    }

    public SizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    public double StarSize
    {
        get => GetValue(StarSizeProperty);
        set => SetValue(StarSizeProperty, value);
    }

    public double HoverScale
    {
        get => GetValue(HoverScaleProperty);
        set => SetValue(HoverScaleProperty, value);
    }

    private ITransform? _hoverRenderTransform;

    public ITransform? HoverRenderTransform
    {
        get => _hoverRenderTransform;
        private set => SetAndRaise(HoverRenderTransformProperty, ref _hoverRenderTransform, value);
    }

    private VisualBrush? _characterBrush;

    public VisualBrush? CharacterBrush
    {
        get => _characterBrush;
        private set => SetAndRaise(CharacterBrushProperty, ref _characterBrush, value);
    }

    private VisualBrush? _characterBgBrush;

    public VisualBrush? CharacterBgBrush
    {
        get => _characterBgBrush;
        private set => SetAndRaise(CharacterBgBrushProperty, ref _characterBgBrush, value);
    }

    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        var property = change.Property;
        if (property == HoverScaleProperty)
        {
            var builder = TransformOperations.CreateBuilder(1);
            builder.AppendScale(HoverScale, HoverScale);
            HoverRenderTransform = builder.Build();
        }
        else if (property == CharacterProperty || property == StarSizeProperty ||
                 Character is char or string && (property == FontFamilyProperty ||
                     property == FontStyleProperty || property == FontWeightProperty))
        {
            CharacterBrush = CreateBrush(StarColor);
            CharacterBgBrush = CreateBrush(StarBgColor);
        }
        else if (property == StarColorProperty)
        {
            CharacterBrush = CreateBrush(StarColor);
        }
        else if (property == StarBgColorProperty)
        {
            CharacterBgBrush = CreateBrush(StarBgColor);
        }
    }

    private VisualBrush? CreateBrush(IBrush? brush)
    {
        var size = StarSize;
        if (size <= 0 || brush is null)
        {
            return null;
        }

        // A VisualBrush owns an off-tree glyph. All stars in this row share its size and paint.
        Control glyph;
        if (Character is null or Icon)
        {
            var icon = Character is Icon prototype ? prototype.CreateInstance() : new StarFilled();
            icon.FillBrush = brush;
            icon.StrokeBrush = brush;
            glyph = icon;
        }
        else
        {
            var text = Character switch
            {
                char c => c.ToString(),
                string { Length: > 0 } s => StringInfo.GetNextTextElement(s),
                _ => null
            };
            if (text is null)
            {
                return null;
            }

            glyph = new RateCharacter(text, new Typeface(FontFamily, FontStyle, FontWeight), size, brush);
        }

        glyph.Width = size;
        glyph.Height = size;
        glyph.Measure(Size.Infinity);
        return new VisualBrush(glyph) { Stretch = Stretch.Fill };
    }
}

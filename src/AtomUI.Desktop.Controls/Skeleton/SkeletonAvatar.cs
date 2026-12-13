using AtomUI.Controls;
using AtomUI.Controls.Commons;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// A round or square block that stands in for an avatar. It is also the avatar block of a <see cref="Skeleton" />.
/// </summary>
public partial class SkeletonAvatar : AbstractSkeleton, ICustomizableSizeTypeAware
{
    #region 公共属性定义

    /// <summary>
    /// Identifies the <see cref="Shape" /> property.
    /// </summary>
    public static readonly StyledProperty<AvatarShape> ShapeProperty =
        AvaloniaProperty.Register<SkeletonAvatar, AvatarShape>(nameof(Shape), AvatarShape.Circle);

    /// <summary>
    /// Identifies the <see cref="SizeType" /> property.
    /// </summary>
    public static readonly StyledProperty<CustomizableSizeType> SizeTypeProperty =
        CustomizableSizeTypeControlProperty.SizeTypeProperty.AddOwner<SkeletonAvatar>();

    /// <summary>
    /// Identifies the <see cref="Size" /> property.
    /// </summary>
    public static readonly StyledProperty<double> SizeProperty =
        AvaloniaProperty.Register<SkeletonAvatar, double>(nameof(Size), double.NaN, validate: AbstractCompositeSkeleton.IsValidAvatarSize);

    /// <summary>
    /// Outline of the avatar. <c>Circle</c>, the default, is fully round. <c>Square</c> has the corner radius of its
    /// size: <c>BorderRadiusLG</c>, <c>BorderRadius</c> or <c>BorderRadiusSM</c> by <see cref="SizeType" />, or
    /// <c>BorderRadius</c> while <see cref="Size" /> is set.
    /// </summary>
    public AvatarShape Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    /// <summary>
    /// Size step of the avatar: <c>Large</c>, <c>Middle</c> (the default) or <c>Small</c>. The theme takes its width
    /// and height from the matching control height while <see cref="Size" /> is <see langword="NaN" />.
    /// </summary>
    public CustomizableSizeType SizeType
    {
        get => GetValue(SizeTypeProperty);
        set => SetValue(SizeTypeProperty, value);
    }

    /// <summary>
    /// Width and height of the avatar in DIPs. The default, <see langword="NaN" />, leaves the size to
    /// <see cref="SizeType" />. A finite, nonnegative value overrides the preset until cleared.
    /// </summary>
    public double Size
    {
        get => GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    #endregion

    #region 内部属性定义

    internal static readonly DirectProperty<SkeletonAvatar, bool> IsCustomSizeProperty =
        AvaloniaProperty.RegisterDirect<SkeletonAvatar, bool>(nameof(IsCustomSize), o => o.IsCustomSize);

    internal bool IsCustomSize => !double.IsNaN(Size);

    #endregion

    /// <summary>
    /// Switches between the theme preset and an explicit size. Overrides must call the base member.
    /// </summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == SizeProperty)
        {
            var wasCustom = !double.IsNaN(change.GetOldValue<double>());
            if (wasCustom != IsCustomSize)
            {
                RaisePropertyChanged(IsCustomSizeProperty, wasCustom, IsCustomSize);
            }
        }
    }
}

using AtomUI.Controls;
using Avalonia.Controls;

namespace AtomUI.Desktop.Controls;

// Host of the popup.root semantic part. It is the direct Child of the Popup and carries the outer edge of the
// popup, and it forwards the arrow and shadow mask contract to the ArrowDecoratedBox in the content layer.
// The custom placement of the Popup and ShadowsAwareContainer read IArrowAwareShadowMaskInfoProvider from
// the direct Child only.
internal sealed class ColorPickerPopupRootFrame : Border, IArrowAwareShadowMaskInfoProvider
{
    #region 实现 IArrowAwareShadowMaskInfoProvider 接口

    AbstractArrowDecoratedBox? IArrowAwareShadowMaskInfoProvider.GetArrowDecoratedBox() => Child as ArrowDecoratedBox;

    #endregion
}

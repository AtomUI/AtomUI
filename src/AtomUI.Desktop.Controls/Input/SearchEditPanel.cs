using AtomUI.Utils;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace AtomUI.Desktop.Controls;

internal class SearchEditPanel : Panel
{
    private Control? _contentFrame;
    private Button? _searchButton;
    private Control? _leftAddOn;

    static SearchEditPanel()
    {
        AffectsArrange<SearchEditPanel>(FlowDirectionProperty);
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        foreach (var child in Children)
        {
            if (child.Name == "PART_LeftAddOn")
            {
                _leftAddOn = child;
            }
            else if (child.Name == "PART_RightAddOn")
            {
                _searchButton = child as Button;
            }
            else if (child.Name == "PART_ContentFrame")
            {
                _contentFrame = child;
            }
        }
    }
    
    protected override Size ArrangeOverride(Size finalSize)
    {
        var availableWidth  = Math.Max(0, finalSize.Width);
        var rightAddOnWidth = Math.Min(_searchButton?.DesiredSize.Width ?? 0, availableWidth);
        var remainingWidth  = availableWidth - rightAddOnWidth;
        var leftAddOnWidth  = Math.Min(_leftAddOn?.DesiredSize.Width ?? 0, remainingWidth);
        var height          = finalSize.Height;
        var isRtl           = FlowDirection == FlowDirection.RightToLeft;

        if (_searchButton != null)
        {
            var offsetX = isRtl ? 0 : availableWidth - rightAddOnWidth;
            _searchButton.Arrange(new Rect(offsetX, 0, rightAddOnWidth, height));
        }

        if (_leftAddOn != null)
        {
            _leftAddOn.Arrange(new Rect(isRtl ? availableWidth - leftAddOnWidth : 0, 0, leftAddOnWidth, height));
        }

        if (_contentFrame != null)
        {
            var sharedBorderOverlap = 0.0d;
            if (_searchButton != null)
            {
                sharedBorderOverlap = Math.Min(
                    BorderUtils.BuildRenderScaleAwareThickness(_searchButton,
                        isRtl ? _searchButton.BorderThickness.Right : _searchButton.BorderThickness.Left),
                    rightAddOnWidth);
            }

            var contentWidth = Math.Max(0, remainingWidth - leftAddOnWidth + sharedBorderOverlap);
            var contentStart = isRtl ? rightAddOnWidth - sharedBorderOverlap : leftAddOnWidth;
            _contentFrame.Arrange(new Rect(contentStart, 0, contentWidth, height));
        }

        return finalSize;
    }
}

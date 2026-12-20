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
        AffectsMeasure<SearchEditPanel>(FlowDirectionProperty);
        AffectsParentMeasure<SearchEditPanel>(Button.BorderThicknessProperty);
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

    protected override Size MeasureOverride(Size availableSize)
    {
        _searchButton?.Measure(availableSize);
        var button = _searchButton?.DesiredSize ?? default;
        _leftAddOn?.Measure(availableSize.WithWidth(Math.Max(0, availableSize.Width - button.Width)));
        var left = _leftAddOn?.DesiredSize ?? default;

        // Measuring the editor at the full panel width lets its scroll viewport extend past the clip.
        var reservedWidth = left.Width + GetButtonReservedWidth(button.Width);
        _contentFrame?.Measure(availableSize.WithWidth(Math.Max(0, availableSize.Width - reservedWidth)));
        var content = _contentFrame?.DesiredSize ?? default;
        return new Size(reservedWidth + content.Width, Math.Max(content.Height, Math.Max(button.Height, left.Height)));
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
            var buttonWidth = GetButtonReservedWidth(rightAddOnWidth);
            var contentWidth = Math.Max(0, availableWidth - leftAddOnWidth - buttonWidth);
            var contentStart = isRtl ? buttonWidth : leftAddOnWidth;
            _contentFrame.Arrange(new Rect(contentStart, 0, contentWidth, height));
        }

        return finalSize;
    }

    private double GetButtonReservedWidth(double width)
    {
        if (_searchButton is null)
        {
            return 0;
        }

        var border = _searchButton.BorderThickness;
        var sharedEdge = FlowDirection == FlowDirection.RightToLeft ? border.Right : border.Left;
        return Math.Max(0, width - BorderUtils.BuildRenderScaleAwareThickness(_searchButton, sharedEdge));
    }
}

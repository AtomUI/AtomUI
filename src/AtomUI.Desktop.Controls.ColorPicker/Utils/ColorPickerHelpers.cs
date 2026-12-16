// This source file is adapted from the WinUI project.
// (https://github.com/microsoft/microsoft-ui-xaml)

using AtomUI.Collections.Pooled;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace AtomUI.Desktop.Controls.Primitives;

/// <summary>
/// Contains internal, special-purpose helpers used with the color picker.
/// </summary>
internal static class ColorPickerHelpers
{
    public static Hsv IncrementColorComponent(
        Hsv originalHsv,
        HsvComponent component,
        IncrementDirection direction,
        IncrementAmount amount,
        bool shouldWrap,
        double minBound,
        double maxBound)
    {
        Hsv newHsv = originalHsv;

        if (amount == IncrementAmount.Small || !ColorHelper.ToDisplayNameExists)
        {
            // In order to avoid working with small values that can incur rounding issues,
            // we'll multiple saturation and value by 100 to put them in the range of 0-100 instead of 0-1.
            newHsv.S *= 100;
            newHsv.V *= 100;

            // Note: *valueToIncrement replaced with ref local variable for C#, must be initialized
            ref double valueToIncrement = ref newHsv.H;
            double incrementAmount = 0.0;

            // If we're adding a small increment, then we'll just add or subtract 1.
            // If we're adding a large increment, then we want to snap to the next
            // or previous major value - for hue, this is every increment of 30;
            // for saturation and value, this is every increment of 10.
            switch (component)
            {
                case HsvComponent.Hue:
                    valueToIncrement = ref newHsv.H;
                    incrementAmount = amount == IncrementAmount.Small ? 1 : 30;
                    break;

                case HsvComponent.Saturation:
                    valueToIncrement = ref newHsv.S;
                    incrementAmount = amount == IncrementAmount.Small ? 1 : 10;
                    break;

                case HsvComponent.Value:
                    valueToIncrement = ref newHsv.V;
                    incrementAmount = amount == IncrementAmount.Small ? 1 : 10;
                    break;

                default:
                    throw new InvalidOperationException("Invalid HsvComponent.");
            }

            double previousValue = valueToIncrement;

            valueToIncrement += (direction == IncrementDirection.Lower ? -incrementAmount : incrementAmount);

            // If the value has reached outside the bounds, we were previous at the boundary, and we should wrap,
            // then we'll place the selection on the other side of the spectrum.
            // Otherwise, we'll place it on the boundary that was exceeded.
            if (valueToIncrement < minBound)
            {
                valueToIncrement = (shouldWrap && previousValue == minBound) ? maxBound : minBound;
            }

            if (valueToIncrement > maxBound)
            {
                valueToIncrement = (shouldWrap && previousValue == maxBound) ? minBound : maxBound;
            }

            // We multiplied saturation and value by 100 previously, so now we want to put them back in the 0-1 range.
            newHsv.S /= 100;
            newHsv.V /= 100;
        }
        else
        {
            // While working with named colors, we're going to need to be working in actual HSV units,
            // so we'll divide the min bound and max bound by 100 in the case of saturation or value,
            // since we'll have received units between 0-100 and we need them within 0-1.
            if (component == HsvComponent.Saturation ||
                component == HsvComponent.Value)
            {
                minBound /= 100;
                maxBound /= 100;
            }

            newHsv = FindNextNamedColor(originalHsv, component, direction, shouldWrap, minBound, maxBound);
        }

        return newHsv;
    }

    public static Hsv FindNextNamedColor(
        Hsv originalHsv,
        HsvComponent component,
        IncrementDirection direction,
        bool shouldWrap,
        double minBound,
        double maxBound)
    {
        // There's no easy way to directly get the next named color, so what we'll do
        // is just iterate in the direction that we want to find it until we find a color
        // in that direction that has a color name different than our current color name.
        // Once we find a new color name, then we'll iterate across that color name until
        // we find its bounds on the other side, and then select the color that is exactly
        // in the middle of that color's bounds.
        Hsv newHsv = originalHsv;

        string originalColorName = ColorHelper.ToDisplayName(originalHsv.ToRgb().ToColor());
        string newColorName = originalColorName;

        // Note: *newValue replaced with ref local variable for C#, must be initialized
        double originalValue = 0.0;
        ref double newValue = ref newHsv.H;
        double incrementAmount = 0.0;

        switch (component)
        {
            case HsvComponent.Hue:
                originalValue = originalHsv.H;
                newValue = ref newHsv.H;
                incrementAmount = 1;
                break;

            case HsvComponent.Saturation:
                originalValue = originalHsv.S;
                newValue = ref newHsv.S;
                incrementAmount = 0.01;
                break;

            case HsvComponent.Value:
                originalValue = originalHsv.V;
                newValue = ref newHsv.V;
                incrementAmount = 0.01;
                break;

            default:
                throw new InvalidOperationException("Invalid HsvComponent.");
        }

        bool shouldFindMidPoint = true;

        while (newColorName == originalColorName)
        {
            double previousValue = newValue;
            newValue += (direction == IncrementDirection.Lower ? -1 : 1) * incrementAmount;

            bool justWrapped = false;

            // If we've hit a boundary, then either we should wrap or we shouldn't.
            // If we should, then we'll perform that wrapping if we were previously up against
            // the boundary that we've now hit.  Otherwise, we'll stop at that boundary.
            if (newValue > maxBound)
            {
                if (shouldWrap)
                {
                    newValue = minBound;
                    justWrapped = true;
                }
                else
                {
                    newValue = maxBound;
                    shouldFindMidPoint = false;
                    newColorName = ColorHelper.ToDisplayName(newHsv.ToRgb().ToColor());
                    break;
                }
            }
            else if (newValue < minBound)
            {
                if (shouldWrap)
                {
                    newValue = maxBound;
                    justWrapped = true;
                }
                else
                {
                    newValue = minBound;
                    shouldFindMidPoint = false;
                    newColorName = ColorHelper.ToDisplayName(newHsv.ToRgb().ToColor());
                    break;
                }
            }

            if (!justWrapped &&
                previousValue != originalValue &&
                Math.Sign(newValue - originalValue) != Math.Sign(previousValue - originalValue))
            {
                // If we've wrapped all the way back to the start and have failed to find a new color name,
                // then we'll just quit - there isn't a new color name that we're going to find.
                shouldFindMidPoint = false;
                break;
            }

            newColorName = ColorHelper.ToDisplayName(newHsv.ToRgb().ToColor());
        }

        if (shouldFindMidPoint)
        {
            Hsv startHsv = newHsv;
            Hsv currentHsv = startHsv;
            double startEndOffset = 0;
            string currentColorName = newColorName;

            // Note: *startValue/*currentValue replaced with ref local variables for C#, must be initialized
            ref double startValue = ref startHsv.H;
            ref double currentValue = ref currentHsv.H;
            double wrapIncrement = 0;

            switch (component)
            {
                case HsvComponent.Hue:
                    startValue = ref startHsv.H;
                    currentValue = ref currentHsv.H;
                    wrapIncrement = 360.0;
                    break;

                case HsvComponent.Saturation:
                    startValue = ref startHsv.S;
                    currentValue = ref currentHsv.S;
                    wrapIncrement = 1.0;
                    break;

                case HsvComponent.Value:
                    startValue = ref startHsv.V;
                    currentValue = ref currentHsv.V;
                    wrapIncrement = 1.0;
                    break;

                default:
                    throw new InvalidOperationException("Invalid HsvComponent.");
            }

            while (newColorName == currentColorName)
            {
                currentValue += (direction == IncrementDirection.Lower ? -1 : 1) * incrementAmount;

                // If we've hit a boundary, then either we should wrap or we shouldn't.
                // If we should, then we'll perform that wrapping if we were previously up against
                // the boundary that we've now hit.  Otherwise, we'll stop at that boundary.
                if (currentValue > maxBound)
                {
                    if (shouldWrap)
                    {
                        currentValue = minBound;
                        startEndOffset = maxBound - minBound;
                    }
                    else
                    {
                        currentValue = maxBound;
                        break;
                    }
                }
                else if (currentValue < minBound)
                {
                    if (shouldWrap)
                    {
                        currentValue = maxBound;
                        startEndOffset = minBound - maxBound;
                    }
                    else
                    {
                        currentValue = minBound;
                        break;
                    }
                }

                currentColorName = ColorHelper.ToDisplayName(currentHsv.ToRgb().ToColor());
            }

            newValue = (startValue + currentValue + startEndOffset) / 2;

            // Dividing by 2 may have gotten us halfway through a single step, so we'll
            // remove that half-step if it exists.
            double leftoverValue = Math.Abs(newValue);

            while (leftoverValue > incrementAmount)
            {
                leftoverValue -= incrementAmount;
            }

            newValue -= leftoverValue;

            while (newValue < minBound)
            {
                newValue += wrapIncrement;
            }

            while (newValue > maxBound)
            {
                newValue -= wrapIncrement;
            }
        }

        return newHsv;
    }

    /// <summary>
    /// Converts the given raw BGRA pre-multiplied alpha pixel data into a bitmap.
    /// </summary>
    /// <param name="bgraPixelData">
    /// The bitmap (in raw BGRA pre-multiplied alpha pixels).
    /// </param>
    /// <param name="pixelWidth">
    /// The pixel width of the bitmap.
    /// </param>
    /// <param name="pixelHeight">
    /// The pixel height of the bitmap.
    /// </param>
    /// <returns>
    /// A new <see cref="Bitmap" />. The caller is responsible for disposing the returned bitmap.
    /// </returns>
    public static unsafe Bitmap CreateBitmapFromPixelData(
        PooledList<byte> bgraPixelData,
        int pixelWidth,
        int pixelHeight)
    {
        fixed (byte* array = bgraPixelData.Span)
        {
            return new Bitmap(PixelFormat.Bgra8888, AlphaFormat.Premul, new IntPtr(array),
                new PixelSize(pixelWidth, pixelHeight),
                new Vector(96, 96), pixelWidth * 4);
        }
    }
}

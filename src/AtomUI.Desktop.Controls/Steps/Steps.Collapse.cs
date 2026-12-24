using Avalonia;

namespace AtomUI.Desktop.Controls;

public partial class Steps
{
    /// <summary>
    /// Identifies the <see cref="MaxCount" /> property.
    /// </summary>
    public static readonly StyledProperty<int?> MaxCountProperty =
        AvaloniaProperty.Register<Steps, int?>(nameof(MaxCount),
            validate: static value => value is null or >= 3);

    /// <summary>
    /// Maximum number of real steps to display. Null shows all steps. Ellipses do not count toward this limit.
    /// </summary>
    public int? MaxCount
    {
        get => GetValue(MaxCountProperty);
        set => SetValue(MaxCountProperty, value);
    }

    private HashSet<int>? _displayedSteps;

    private void UpdateDisplayedSteps()
    {
        if (MaxCount is not { } limit || ItemCount <= limit)
        {
            if (_displayedSteps == null)
            {
                return;
            }
            _displayedSteps = null;
        }
        else
        {
            var last = ItemCount - 1;
            var active = (int)Math.Clamp((long)Current - Initial, 0, last);
            var displayed = new HashSet<int> { 0, last, active };
            for (var distance = 1; displayed.Count < limit; distance++)
            {
                Include(active - distance);
                Include(active + distance);
                Include(distance);
                Include(last - distance);
            }
            _displayedSteps = displayed;

            void Include(int index)
            {
                if (displayed.Count < limit && (uint)index <= (uint)last)
                {
                    displayed.Add(index);
                }
            }
        }

        foreach (var container in GetRealizedContainers())
        {
            if (container is StepsItem item && ReferenceEquals(item.Owner, this))
            {
                ApplyStepVisibility(item, item.ItemIndex);
            }
        }
    }

    private void ApplyStepVisibility(StepsItem item, int index)
    {
        // Reuse the first item in each gap as its marker so that source indexes and bindings stay intact.
        var hidden = _displayedSteps != null && !_displayedSteps.Contains(index);
        item.ApplyCollapsedState(hidden, hidden && _displayedSteps!.Contains(index - 1));
    }
}

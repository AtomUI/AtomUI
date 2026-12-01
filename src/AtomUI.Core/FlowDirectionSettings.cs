using System.ComponentModel;
using AtomUI.Localization;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace AtomUI;

/// <summary>
/// The UI-thread settings that supply the default flow direction to this application's windows.
/// A local flow direction on a window or descendant takes precedence.
/// </summary>
public sealed class FlowDirectionSettings : INotifyPropertyChanged
{
    private static readonly PropertyChangedEventArgs ModeChanged = new(nameof(Mode));
    private static readonly PropertyChangedEventArgs DirectionChanged = new(nameof(EffectiveDirection));
    private readonly OverrideProvider _provider;
    private LanguageManager? _languageManager;
    private FlowDirectionMode _mode;

    /// <summary>
    /// The requested policy. Changing it updates existing windows and applies to windows opened later.
    /// Store this value to restore the user's preference on the next launch.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The assigned mode is undefined.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// The owning application scope was released.
    /// </exception>
    public FlowDirectionMode Mode
    {
        get
        {
            VerifyAccess();
            return _mode;
        }
        set
        {
            var textDirection = VerifyAccess().Current.TextDirection;
            ValidateMode(value);
            if (_mode == value)
            {
                return;
            }

            var previous = Resolve(textDirection);
            _mode = value;
            var directionChanged = previous != Resolve(textDirection);
            if (directionChanged)
            {
                _provider.Publish();
            }
            PropertyChanged?.Invoke(this, ModeChanged);
            if (directionChanged)
            {
                PropertyChanged?.Invoke(this, DirectionChanged);
            }
        }
    }

    /// <summary>
    /// The application default resolved against the current language. A visual's effective value is available
    /// through its own <c>FlowDirection</c> property.
    /// </summary>
    public FlowDirection EffectiveDirection => Resolve(VerifyAccess().Current.TextDirection);

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    internal IResourceProvider ResourceProvider => _provider;

    internal FlowDirectionSettings(LanguageManager languageManager, FlowDirectionMode mode)
    {
        _languageManager = languageManager;
        _mode = mode;
        _provider = new OverrideProvider(this);
        languageManager.LanguageChanged += OnLanguageChanged;
    }

    internal static void ValidateMode(FlowDirectionMode mode)
    {
        if (mode is not (FlowDirectionMode.FollowLanguage or FlowDirectionMode.LeftToRight or FlowDirectionMode.RightToLeft))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown application flow direction mode.");
        }
    }

    internal void Detach()
    {
        if (_languageManager is { } manager)
        {
            manager.LanguageChanged -= OnLanguageChanged;
            _languageManager = null;
            PropertyChanged = null;
        }
    }

    private LanguageManager VerifyAccess()
    {
        _provider.VerifyAccess();
        return _languageManager ?? throw new ObjectDisposedException(nameof(FlowDirectionSettings));
    }

    private FlowDirection Resolve(LanguageTextDirection languageDirection) => _mode switch
    {
        FlowDirectionMode.LeftToRight => FlowDirection.LeftToRight,
        FlowDirectionMode.RightToLeft => FlowDirection.RightToLeft,
        _ => languageDirection == LanguageTextDirection.RightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight
    };

    private void OnLanguageChanged(object? sender, LanguageChangedEventArgs e)
    {
        // The language provider has already published the committed revision to windows.
        if (_mode == FlowDirectionMode.FollowLanguage && e.Result.OldState.TextDirection != e.Result.NewState.TextDirection)
        {
            PropertyChanged?.Invoke(this, DirectionChanged);
        }
    }

    private sealed class OverrideProvider(FlowDirectionSettings settings) : Avalonia.Controls.ResourceProvider
    {
        private static readonly object BoxedLeftToRight = FlowDirection.LeftToRight;
        private static readonly object BoxedRightToLeft = FlowDirection.RightToLeft;

        public override bool HasResources => settings._mode != FlowDirectionMode.FollowLanguage;

        public override bool TryGetResource(object key, ThemeVariant? theme, out object? value)
        {
            if (ReferenceEquals(key, LanguageResourceKeys.FlowDirection) && HasResources)
            {
                value = settings._mode == FlowDirectionMode.RightToLeft ? BoxedRightToLeft : BoxedLeftToRight;
                return true;
            }
            value = null;
            return false;
        }

        internal void Publish() => RaiseResourcesChanged();
    }
}

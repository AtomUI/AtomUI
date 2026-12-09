using System.Reactive.Disposables;
using AtomUI.Animations;
using AtomUI.Controls.Commons;
using AtomUI.Data;
using Avalonia;

namespace AtomUI.Desktop.Controls;

/// <summary>
/// The desktop host that shows a <see cref="BackTopFloatButton" /> in the scoped overlay layer of the nearest
/// layer host. The button is created when the host is attached to a visual tree, and the properties set on the
/// host are forwarded to it.
/// </summary>
public class BackTopFloatButtonHost : AbstractBackTopFloatButtonHost
{
    /// <summary>
    /// Identifies the <see cref="ShowMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> ShowMotionProperty =
        BackTopFloatButton.ShowMotionProperty.AddOwner<BackTopFloatButtonHost>();

    /// <summary>
    /// Identifies the <see cref="HideMotion" /> property.
    /// </summary>
    public static readonly StyledProperty<AbstractMotion?> HideMotionProperty =
        BackTopFloatButton.HideMotionProperty.AddOwner<BackTopFloatButtonHost>();

    /// <summary>
    /// Gets or sets the motion that shows the button, forwarded to <see cref="BackTopFloatButton.ShowMotion" />. The
    /// theme sets the <c>BackTopShow</c> motion of the design language.
    /// </summary>
    public AbstractMotion? ShowMotion
    {
        get => GetValue(ShowMotionProperty);
        set => SetValue(ShowMotionProperty, value);
    }

    /// <summary>
    /// Gets or sets the motion that hides the button, forwarded to <see cref="BackTopFloatButton.HideMotion" />. The
    /// theme sets the <c>BackTopHide</c> motion of the design language.
    /// </summary>
    public AbstractMotion? HideMotion
    {
        get => GetValue(HideMotionProperty);
        set => SetValue(HideMotionProperty, value);
    }

    /// <summary>
    /// Creates a <see cref="BackTopFloatButton" /> and binds the properties of the host to it: those that
    /// <c>BindFloatButtonProperties</c> forwards, plus <c>ToTopDuration</c>,
    /// <c>Target</c>, <c>VisibilityHeight</c>, <c>MotionDuration</c>, <see cref="ShowMotion" />,
    /// <see cref="HideMotion" /> and <c>IsShowProgress</c>. The bindings are added to <paramref name="disposables" />.
    /// </summary>
    protected override AbstractFloatButton CreateFloatButton(CompositeDisposable disposables)
    {
        var floatButton = new BackTopFloatButton();

        BindFloatButtonProperties(floatButton, disposables);
        disposables.Add(BindUtils.RelayBind(this, ToTopDurationProperty, floatButton, BackTopFloatButton.ToTopDurationProperty));
        disposables.Add(BindUtils.RelayBind(this, TargetProperty, floatButton, BackTopFloatButton.TargetProperty));
        disposables.Add(BindUtils.RelayBind(this, VisibilityHeightProperty, floatButton, BackTopFloatButton.VisibilityHeightProperty));
        disposables.Add(BindUtils.RelayBind(this, MotionDurationProperty, floatButton, BackTopFloatButton.MotionDurationProperty));
        disposables.Add(BindUtils.RelayBind(this, IsShowProgressProperty, floatButton, BackTopFloatButton.IsShowProgressProperty));
        disposables.Add(BindUtils.RelayBind(this, ShowMotionProperty, floatButton, BackTopFloatButton.ShowMotionProperty));
        disposables.Add(BindUtils.RelayBind(this, HideMotionProperty, floatButton, BackTopFloatButton.HideMotionProperty));
        
        return floatButton;
    }
}

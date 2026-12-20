using AtomUI.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.LogicalTree;

namespace AtomUI.Controls;

// Keep optional parts as direct children so the owner's semantic selectors also match after a toggle.
internal sealed class InputAccessoryPanel : StackPanel
{
    public IDataTemplate? ClearButtonTemplate { get; set; }
    public IDataTemplate? RevealButtonTemplate { get; set; }
    public IDataTemplate? FeedbackTemplate { get; set; }
    public IDataTemplate? CountTemplate { get; set; }

    private AbstractTextInput? _input;
    private Control? _clearButton;
    private Control? _revealButton;
    private Control? _feedback;
    private Control? _count;

    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        if ((TemplatedParent as AbstractTextInput ?? this.FindLogicalAncestorOfType<AbstractTextInput>()) is { } input)
        {
            _input = input;
            input.PropertyChanged += OnInputPropertyChanged;
            SyncAccessories(input);
        }
    }

    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        if (_input is { } input)
        {
            input.PropertyChanged -= OnInputPropertyChanged;
            _input = null;
            if (_clearButton is Button button)
            {
                input.UnsetClearButton(button);
            }

            // Parts built by a data template are outside Avalonia's template teardown walk.
            _clearButton?.SetTemplatedParent(null);
            _revealButton?.SetTemplatedParent(null);
            _feedback?.SetTemplatedParent(null);
            _count?.SetTemplatedParent(null);
        }
        base.OnDetachedFromLogicalTree(e);
    }

    private void OnInputPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (_input is { } input && (e.Property == AbstractTextInput.IsClearButtonEnabledProperty ||
                                     e.Property == AbstractTextInput.IsRevealButtonEnabledProperty ||
                                     e.Property == AbstractTextInput.FormFeedbackProperty ||
                                     e.Property == AbstractTextInput.IsShowCountProperty))
        {
            SyncAccessories(input);
        }
    }

    private void SyncAccessories(AbstractTextInput input)
    {
        if (!input.IsClearButtonEnabled && _clearButton is Button previous)
        {
            input.UnsetClearButton(previous);
        }

        var index = 0;
        UpdatePart(ref _clearButton, input.IsClearButtonEnabled, ClearButtonTemplate, input, ref index);
        if (_clearButton is Button button)
        {
            input.SetClearButton(button);
        }
        UpdatePart(ref _revealButton, input.IsRevealButtonEnabled, RevealButtonTemplate, input, ref index);
        UpdatePart(ref _feedback, input.FormFeedback is not null, FeedbackTemplate, input, ref index);
        index = Children.Count;
        UpdatePart(ref _count, input.IsShowCount, CountTemplate, input, ref index);
    }

    private void UpdatePart(ref Control? part, bool enabled, IDataTemplate? template, AbstractTextInput input, ref int index)
    {
        if (!enabled)
        {
            if (part is not null)
            {
                Children.Remove(part);
                part.SetTemplatedParent(null);
                part = null;
            }
            return;
        }

        if (part is null)
        {
            if (template?.Build(input) is not { } child)
            {
                return;
            }
            part = child;
            child.SetTemplatedParent(input);
            Children.Insert(index, child);
        }
        else if (!ReferenceEquals(part.TemplatedParent, input))
        {
            part.SetTemplatedParent(input);
        }
        index++;
    }
}
